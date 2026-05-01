using System;
using System.Collections.Generic;
using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;

namespace MeetingAlert;

public class MicActivityMonitor : IAudioSessionEventsHandler, IMMNotificationClient, IDisposable
{
    private readonly MMDeviceEnumerator deviceEnumerator;
    private readonly List<AudioSessionControl> sessionControls = new();
    private readonly List<AudioSessionManager> sessionManagers = new();
    private readonly List<MMDevice> captureDevices = new();
    private readonly object lockObject = new();
    private bool disposed;

    public event Action<bool>? MicActiveChanged;

    public bool IsMicActive { get; private set; }

    public MicActivityMonitor()
    {
        deviceEnumerator = new MMDeviceEnumerator();
        deviceEnumerator.RegisterEndpointNotificationCallback(this);
        Initialize();
    }

    private void Initialize()
    {
        lock (lockObject)
        {
            CleanupInternal();

            try
            {
                foreach (var device in deviceEnumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active))
                {
                    try
                    {
                        captureDevices.Add(device);
                        var sessionManager = device.AudioSessionManager;
                        if (sessionManager == null) continue;

                        sessionManagers.Add(sessionManager);

                        for (int i = 0; i < sessionManager.Sessions.Count; i++)
                        {
                            RegisterSession(sessionManager.Sessions[i]);
                        }

                        sessionManager.OnSessionCreated += OnSessionCreated;
                    }
                    catch (Exception)
                    {
                        // Some devices might not support session management
                    }
                }
            }
            catch (Exception)
            {
                // Enumeration might fail if audio service is stopping
            }
        }

        RecalculateMicState();
    }

    private void OnSessionCreated(object sender, IAudioSessionControl e)
    {
        lock (lockObject)
        {
            try
            {
                var session = new AudioSessionControl(e);
                RegisterSession(session);
            }
            catch { }
        }
        RecalculateMicState();
    }

    private void RegisterSession(AudioSessionControl session)
    {
        session.RegisterEventClient(this);
        sessionControls.Add(session);
    }

    private void RecalculateMicState()
    {
        if (disposed) return;

        bool active = false;
        var expiredSessions = new List<AudioSessionControl>();

        lock (lockObject)
        {
            foreach (var session in sessionControls)
            {
                try
                {
                    var state = session.State;
                    if (state == AudioSessionState.AudioSessionStateActive)
                    {
                        active = true;
                    }
                    else if (state == AudioSessionState.AudioSessionStateExpired)
                    {
                        expiredSessions.Add(session);
                    }
                }
                catch
                {
                    expiredSessions.Add(session);
                }
            }

            foreach (var session in expiredSessions)
            {
                try
                {
                    session.UnRegisterEventClient(this);
                    sessionControls.Remove(session);
                    session.Dispose();
                }
                catch { }
            }
        }

        if (active != IsMicActive)
        {
            IsMicActive = active;
            MicActiveChanged?.Invoke(IsMicActive);
        }
    }

    // IAudioSessionEventsHandler
    public void OnStateChanged(AudioSessionState state) => RecalculateMicState();
    public void OnSessionDisconnected(AudioSessionDisconnectReason disconnectReason) => RecalculateMicState();
    public void OnDisplayNameChanged(string displayName) { }
    public void OnIconPathChanged(string iconPath) { }
    public void OnVolumeChanged(float volume, bool isMuted) { }
    public void OnChannelVolumeChanged(uint channelCount, IntPtr newVolumes, uint channelIndex) { }
    public void OnGroupingParamChanged(ref Guid groupingId) { }

    // IMMNotificationClient
    public void OnDeviceStateChanged(string deviceId, DeviceState newState) => Initialize();
    public void OnDeviceAdded(string deviceId) => Initialize();
    public void OnDeviceRemoved(string deviceId) => Initialize();
    public void OnDefaultDeviceChanged(DataFlow flow, Role role, string defaultDeviceId)
    {
        if (flow == DataFlow.Capture) Initialize();
    }
    public void OnPropertyValueChanged(string deviceId, PropertyKey key) { }

    private void CleanupInternal()
    {
        foreach (var session in sessionControls)
        {
            try
            {
                session.UnRegisterEventClient(this);
                session.Dispose();
            }
            catch { }
        }
        sessionControls.Clear();

        foreach (var manager in sessionManagers)
        {
            try
            {
                manager.OnSessionCreated -= OnSessionCreated;
                manager.Dispose();
            }
            catch { }
        }
        sessionManagers.Clear();

        foreach (var device in captureDevices)
        {
            try { device.Dispose(); } catch { }
        }
        captureDevices.Clear();
    }

    public void Dispose()
    {
        if (disposed) return;
        disposed = true;

        lock (lockObject)
        {
            try { deviceEnumerator.UnregisterEndpointNotificationCallback(this); } catch { }
            CleanupInternal();
            deviceEnumerator.Dispose();
        }
        GC.SuppressFinalize(this);
    }
}
