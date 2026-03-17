using System;
using System.Collections.Generic;
using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;

namespace MeetingAlert;

public class MicActivityMonitor : IAudioSessionEventsHandler, IDisposable
{
    private readonly MMDeviceEnumerator deviceEnumerator;
    private readonly List<AudioSessionControl> sessionControls = new();
    private readonly List<AudioSessionManager> sessionManagers = new();
    private readonly List<MMDevice> captureDevices = new();
    private readonly object lockObject = new();

    public event Action<bool>? MicActiveChanged;

    public bool IsMicActive { get; private set; }

    public MicActivityMonitor()
    {
        deviceEnumerator = new MMDeviceEnumerator();
        Initialize();
    }

    private void Initialize()
    {
        lock (lockObject)
        {
            foreach (var device in deviceEnumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active))
            {
                captureDevices.Add(device);
                AudioSessionManager sessionManager;
                try
                {
                    sessionManager = device.AudioSessionManager;
                    if (sessionManager == null) continue;
                    sessionManagers.Add(sessionManager);
                }
                catch (Exception)
                {
                    continue;
                }

                for (int i = 0; i < sessionManager.Sessions.Count; i++)
                {
                    RegisterSession(sessionManager.Sessions[i]);
                }

                sessionManager.OnSessionCreated += (s, e) =>
                {
                    lock (lockObject)
                    {
                        var session = new AudioSessionControl(e);
                        RegisterSession(session);
                    }
                    RecalculateMicState();
                };
            }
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
        bool active = false;

        lock (lockObject)
        {
            foreach (var session in sessionControls)
            {
                try
                {
                    if (session.State == AudioSessionState.AudioSessionStateActive)
                    {
                        active = true;
                        break;
                    }
                }
                catch (Exception) { }
            }
        }

        if (active != IsMicActive)
        {
            IsMicActive = active;
            MicActiveChanged?.Invoke(IsMicActive);
        }
    }

    public void OnStateChanged(AudioSessionState state)
    {
        RecalculateMicState();
    }

    public void OnSessionDisconnected(AudioSessionDisconnectReason disconnectReason)
    {
        RecalculateMicState();
    }

    public void OnDisplayNameChanged(string displayName) { }
    public void OnIconPathChanged(string iconPath) { }
    public void OnVolumeChanged(float volume, bool isMuted) { }
    public void OnChannelVolumeChanged(uint channelCount, IntPtr newVolumes, uint channelIndex) { }
    public void OnGroupingParamChanged(ref Guid groupingId) { }

    public void Dispose()
    {
        lock (lockObject)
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
                try { manager.Dispose(); } catch { }
            }
            sessionManagers.Clear();

            foreach (var device in captureDevices)
            {
                try { device.Dispose(); } catch { }
            }
            captureDevices.Clear();
        }

        deviceEnumerator.Dispose();
        GC.SuppressFinalize(this);
    }
}
