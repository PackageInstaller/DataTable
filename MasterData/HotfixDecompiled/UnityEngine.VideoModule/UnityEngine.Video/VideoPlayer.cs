namespace UnityEngine.Video
{
	[RequiredByNativeCode]
	[NativeHeader("Modules/Video/Public/VideoPlayer.h")]
	[RequireComponent(typeof(Transform))]
	public sealed class VideoPlayer : Behaviour
	{
		public delegate void EventHandler(VideoPlayer source);

		public delegate void ErrorEventHandler(VideoPlayer source, string message);

		public delegate void FrameReadyEventHandler(VideoPlayer source, long frameIdx);

		public delegate void TimeEventHandler(VideoPlayer source, double seconds);

		public extern VideoSource source
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern VideoTimeUpdateMode timeUpdateMode
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeName("VideoUrl")]
		public extern string url
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeName("VideoClip")]
		public extern VideoClip clip
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern VideoRenderMode renderMode
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern bool canSetTimeUpdateMode
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("CanSetTimeUpdateMode")]
			get;
		}

		[NativeHeader("Runtime/Camera/Camera.h")]
		public extern Camera targetCamera
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeHeader("Runtime/Graphics/RenderTexture.h")]
		public extern RenderTexture targetTexture
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeHeader("Runtime/Graphics/Renderer.h")]
		public extern Renderer targetMaterialRenderer
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern string targetMaterialProperty
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern VideoAspectRatio aspectRatio
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern float targetCameraAlpha
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern Video3DLayout targetCamera3DLayout
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeHeader("Runtime/Graphics/Texture.h")]
		public extern Texture texture
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern bool isPrepared
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("IsPrepared")]
			get;
		}

		public extern bool waitForFirstFrame
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern bool playOnAwake
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern bool isPlaying
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("IsPlaying")]
			get;
		}

		public extern bool isPaused
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("IsPaused")]
			get;
		}

		public extern bool canSetTime
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("CanSetTime")]
			get;
		}

		[NativeName("SecPosition")]
		public extern double time
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeName("FramePosition")]
		public extern long frame
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern double clockTime
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern bool canStep
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("CanStep")]
			get;
		}

		public extern bool canSetPlaybackSpeed
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("CanSetPlaybackSpeed")]
			get;
		}

		public extern float playbackSpeed
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[NativeName("Loop")]
		public extern bool isLooping
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		[Obsolete("VideoPlayer.canSetTimeSource is deprecated. Use canSetTimeUpdateMode instead. (UnityUpgradable) -> canSetTimeUpdateMode")]
		public extern bool canSetTimeSource
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("CanSetTimeSource")]
			get;
		}

		[Obsolete("VideoPlayer.timeSource is deprecated. Use timeUpdateMode instead. (UnityUpgradable) -> timeUpdateMode")]
		public extern VideoTimeSource timeSource
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern VideoTimeReference timeReference
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern double externalReferenceTime
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern bool canSetSkipOnDrop
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("CanSetSkipOnDrop")]
			get;
		}

		public extern bool skipOnDrop
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern ulong frameCount
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern float frameRate
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		[NativeName("Duration")]
		public extern double length
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern uint width
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern uint height
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern uint pixelAspectRatioNumerator
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern uint pixelAspectRatioDenominator
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern ushort audioTrackCount
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public static extern ushort controlledAudioTrackMaxCount
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public ushort controlledAudioTrackCount
		{
			get
			{
				return GetControlledAudioTrackCount();
			}
			set
			{
				int num = controlledAudioTrackMaxCount;
				if (value > num)
				{
					throw new ArgumentException($"Cannot control more than {num} tracks.", "value");
				}
				SetControlledAudioTrackCount(value);
			}
		}

		public extern VideoAudioOutputMode audioOutputMode
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern bool canSetDirectAudioVolume
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("CanSetDirectAudioVolume")]
			get;
		}

		public extern bool sendFrameReadyEvents
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("AreFrameReadyEventsEnabled")]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("EnableFrameReadyEvents")]
			set;
		}

		public event EventHandler prepareCompleted;

		public event EventHandler loopPointReached;

		public event EventHandler started;

		public event EventHandler frameDropped;

		public event ErrorEventHandler errorReceived;

		public event EventHandler seekCompleted;

		public event TimeEventHandler clockResyncOccurred;

		public event FrameReadyEventHandler frameReady;

		[MethodImpl((MethodImplOptions)4096)]
		public extern void Prepare();

		[MethodImpl((MethodImplOptions)4096)]
		public extern void Play();

		[MethodImpl((MethodImplOptions)4096)]
		public extern void Pause();

		[MethodImpl((MethodImplOptions)4096)]
		public extern void Stop();

		[MethodImpl((MethodImplOptions)4096)]
		public extern void StepForward();

		[MethodImpl((MethodImplOptions)4096)]
		public extern string GetAudioLanguageCode(ushort trackIndex);

		[MethodImpl((MethodImplOptions)4096)]
		public extern ushort GetAudioChannelCount(ushort trackIndex);

		[MethodImpl((MethodImplOptions)4096)]
		public extern uint GetAudioSampleRate(ushort trackIndex);

		[MethodImpl((MethodImplOptions)4096)]
		private extern ushort GetControlledAudioTrackCount();

		[MethodImpl((MethodImplOptions)4096)]
		private extern void SetControlledAudioTrackCount(ushort value);

		[MethodImpl((MethodImplOptions)4096)]
		public extern void EnableAudioTrack(ushort trackIndex, bool enabled);

		[MethodImpl((MethodImplOptions)4096)]
		public extern bool IsAudioTrackEnabled(ushort trackIndex);

		[MethodImpl((MethodImplOptions)4096)]
		public extern float GetDirectAudioVolume(ushort trackIndex);

		[MethodImpl((MethodImplOptions)4096)]
		public extern void SetDirectAudioVolume(ushort trackIndex, float volume);

		[MethodImpl((MethodImplOptions)4096)]
		public extern bool GetDirectAudioMute(ushort trackIndex);

		[MethodImpl((MethodImplOptions)4096)]
		public extern void SetDirectAudioMute(ushort trackIndex, bool mute);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeHeader("Modules/Audio/Public/AudioSource.h")]
		public extern AudioSource GetTargetAudioSource(ushort trackIndex);

		[MethodImpl((MethodImplOptions)4096)]
		public extern void SetTargetAudioSource(ushort trackIndex, AudioSource source);

		[RequiredByNativeCode]
		private static void InvokePrepareCompletedCallback_Internal(VideoPlayer source)
		{
			if (source.prepareCompleted != null)
			{
				source.prepareCompleted(source);
			}
		}

		[RequiredByNativeCode]
		private static void InvokeFrameReadyCallback_Internal(VideoPlayer source, long frameIdx)
		{
			if (source.frameReady != null)
			{
				source.frameReady(source, frameIdx);
			}
		}

		[RequiredByNativeCode]
		private static void InvokeLoopPointReachedCallback_Internal(VideoPlayer source)
		{
			if (source.loopPointReached != null)
			{
				source.loopPointReached(source);
			}
		}

		[RequiredByNativeCode]
		private static void InvokeStartedCallback_Internal(VideoPlayer source)
		{
			if (source.started != null)
			{
				source.started(source);
			}
		}

		[RequiredByNativeCode]
		private static void InvokeFrameDroppedCallback_Internal(VideoPlayer source)
		{
			if (source.frameDropped != null)
			{
				source.frameDropped(source);
			}
		}

		[RequiredByNativeCode]
		private static void InvokeErrorReceivedCallback_Internal(VideoPlayer source, string errorStr)
		{
			if (source.errorReceived != null)
			{
				source.errorReceived(source, errorStr);
			}
		}

		[RequiredByNativeCode]
		private static void InvokeSeekCompletedCallback_Internal(VideoPlayer source)
		{
			if (source.seekCompleted != null)
			{
				source.seekCompleted(source);
			}
		}

		[RequiredByNativeCode]
		private static void InvokeClockResyncOccurredCallback_Internal(VideoPlayer source, double seconds)
		{
			if (source.clockResyncOccurred != null)
			{
				source.clockResyncOccurred(source, seconds);
			}
		}
	}
}
