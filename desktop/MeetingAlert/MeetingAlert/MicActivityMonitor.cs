using System;
using System.Collections.Generic;
using NAudio.CoreAudioApi;
using NAudio.CoreAudioApi.Interfaces;

namespace MeetingAlert;

public class MicActivityMonitor : IAudioSessionEventsHandler, IDisposable
{
    private readonly MMDeviceEnumerator deviceEnumerator;
    private readonly List<AudioSessionControl> sessionControls = new();

    public event Action<bool>? MicActiveChanged;

    private bool isMicActive;

    public MicActivityMonitor()
    {
        deviceEnumerator = new MMDeviceEnumerator();
        Initialize();
    }

    private void Initialize()
    {
        foreach (var device in deviceEnumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active))
        {
            AudioSessionManager sessionManager;
            try
            {
                sessionManager = device.AudioSessionManager;
                if (sessionManager == null) continue;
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
                var session = new AudioSessionControl(e);
                RegisterSession(session);
                RecalculateMicState();
            };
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

        if (active != isMicActive)
        {
            isMicActive = active;
            MicActiveChanged?.Invoke(isMicActive);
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
        foreach (var session in sessionControls)
        {
            try
            {
                session.UnRegisterEventClient(this);
                session.Dispose();
            }
            catch { }
        }

        deviceEnumerator.Dispose();
        GC.SuppressFinalize(this);
    }
}
