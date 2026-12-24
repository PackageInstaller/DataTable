namespace UnityEngine
{
	[NativeHeader("Modules/Audio/Public/ScriptBindings/Audio.bindings.h")]
	[StaticAccessor("GetAudioManager()", StaticAccessorType.Dot)]
	public sealed class AudioSettings
	{
		public delegate void AudioConfigurationChangeHandler(bool deviceWasChanged);

		public static class Mobile
		{
			private static bool _stopAudioOutputOnMute;

			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private static Action<bool> OnMuteStateChanged;

			public static bool muteState { get; private set; }

			public static bool stopAudioOutputOnMute => _stopAudioOutputOnMute;

			[RequiredByNativeCode]
			internal static void InvokeOnMuteStateChanged(bool mute)
			{
				if (mute == muteState)
				{
					return;
				}
				muteState = mute;
				if (stopAudioOutputOnMute)
				{
					if (muteState)
					{
						StopAudioOutput();
					}
					else
					{
						StartAudioOutput();
					}
				}
				if (OnMuteStateChanged != null)
				{
					OnMuteStateChanged(mute);
				}
			}

			[RequiredByNativeCode]
			internal static bool InvokeIsStopAudioOutputOnMuteEnabled()
			{
				return stopAudioOutputOnMute;
			}

			public static void StartAudioOutput()
			{
				AudioSettings.StartAudioOutput();
			}

			public static void StopAudioOutput()
			{
				AudioSettings.StopAudioOutput();
			}
		}

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static AudioConfigurationChangeHandler OnAudioConfigurationChanged;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action OnAudioSystemShuttingDown;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action OnAudioSystemStartedUp;

		public static int outputSampleRate => GetSampleRate();

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod(Name = "AudioSettings::GetSampleRate", IsFreeFunction = true)]
		private static extern int GetSampleRate();

		[RequiredByNativeCode]
		internal static void InvokeOnAudioConfigurationChanged(bool deviceWasChanged)
		{
			if (OnAudioConfigurationChanged != null)
			{
				OnAudioConfigurationChanged(deviceWasChanged);
			}
		}

		[RequiredByNativeCode]
		internal static void InvokeOnAudioSystemShuttingDown()
		{
			OnAudioSystemShuttingDown?.Invoke();
		}

		[RequiredByNativeCode]
		internal static void InvokeOnAudioSystemStartedUp()
		{
			OnAudioSystemStartedUp?.Invoke();
		}

		[MethodImpl((MethodImplOptions)4096)]
		internal static extern bool StartAudioOutput();

		[MethodImpl((MethodImplOptions)4096)]
		internal static extern bool StopAudioOutput();
	}
}
