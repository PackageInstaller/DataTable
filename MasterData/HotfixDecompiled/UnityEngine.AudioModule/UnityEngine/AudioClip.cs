namespace UnityEngine
{
	[StaticAccessor("AudioClipBindings", StaticAccessorType.DoubleColon)]
	[NativeHeader("Modules/Audio/Public/ScriptBindings/Audio.bindings.h")]
	public sealed class AudioClip : Object
	{
		public delegate void PCMReaderCallback(float[] data);

		public delegate void PCMSetPositionCallback(int position);

		[NativeProperty("LengthSec")]
		public extern float length
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		[NativeProperty("SampleCount")]
		public extern int samples
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		[NativeProperty("ChannelCount")]
		public extern int channels
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern int frequency
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		[Obsolete("Use AudioClip.loadState instead to get more detailed information about the loading process.")]
		public extern bool isReadyToPlay
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeName("ReadyToPlay")]
			get;
		}

		public extern AudioClipLoadType loadType
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern bool preloadAudioData
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern bool ambisonic
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern bool loadInBackground
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public extern AudioDataLoadState loadState
		{
			[MethodImpl((MethodImplOptions)4096)]
			[NativeMethod(Name = "AudioClipBindings::GetLoadState", HasExplicitThis = true)]
			get;
		}

		private event PCMReaderCallback m_PCMReaderCallback = null;

		private event PCMSetPositionCallback m_PCMSetPositionCallback = null;

		private AudioClip()
		{
		}

		[MethodImpl((MethodImplOptions)4096)]
		private static extern bool GetData([NotNull("NullExceptionObject")] AudioClip clip, [Out] float[] data, int numSamples, int samplesOffset);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern bool SetData([NotNull("NullExceptionObject")] AudioClip clip, float[] data, int numsamples, int samplesOffset);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern AudioClip Construct_Internal();

		[MethodImpl((MethodImplOptions)4096)]
		private extern string GetName();

		[MethodImpl((MethodImplOptions)4096)]
		private extern void CreateUserSound(string name, int lengthSamples, int channels, int frequency, bool stream);

		[MethodImpl((MethodImplOptions)4096)]
		public extern bool LoadAudioData();

		[MethodImpl((MethodImplOptions)4096)]
		public extern bool UnloadAudioData();

		public bool GetData(float[] data, int offsetSamples)
		{
			if (channels <= 0)
			{
				Debug.Log("AudioClip.GetData failed; AudioClip " + GetName() + " contains no data");
				return false;
			}
			int numSamples = ((data != null) ? (data.Length / channels) : 0);
			return GetData(this, data, numSamples, offsetSamples);
		}

		public bool SetData(float[] data, int offsetSamples)
		{
			if (channels <= 0)
			{
				Debug.Log("AudioClip.SetData failed; AudioClip " + GetName() + " contains no data");
				return false;
			}
			if (offsetSamples < 0 || offsetSamples >= samples)
			{
				throw new ArgumentException("AudioClip.SetData failed; invalid offsetSamples");
			}
			if (data == null || data.Length == 0)
			{
				throw new ArgumentException("AudioClip.SetData failed; invalid data");
			}
			return SetData(this, data, data.Length / channels, offsetSamples);
		}

		[Obsolete("The _3D argument of AudioClip is deprecated. Use the spatialBlend property of AudioSource instead to morph between 2D and 3D playback.")]
		public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream)
		{
			return Create(name, lengthSamples, channels, frequency, stream);
		}

		[Obsolete("The _3D argument of AudioClip is deprecated. Use the spatialBlend property of AudioSource instead to morph between 2D and 3D playback.")]
		public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream, PCMReaderCallback pcmreadercallback)
		{
			return Create(name, lengthSamples, channels, frequency, stream, pcmreadercallback, null);
		}

		[Obsolete("The _3D argument of AudioClip is deprecated. Use the spatialBlend property of AudioSource instead to morph between 2D and 3D playback.")]
		public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream, PCMReaderCallback pcmreadercallback, PCMSetPositionCallback pcmsetpositioncallback)
		{
			return Create(name, lengthSamples, channels, frequency, stream, pcmreadercallback, pcmsetpositioncallback);
		}

		public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream)
		{
			return Create(name, lengthSamples, channels, frequency, stream, null, null);
		}

		public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, PCMReaderCallback pcmreadercallback)
		{
			return Create(name, lengthSamples, channels, frequency, stream, pcmreadercallback, null);
		}

		public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, PCMReaderCallback pcmreadercallback, PCMSetPositionCallback pcmsetpositioncallback)
		{
			if (name == null)
			{
				throw new NullReferenceException();
			}
			if (lengthSamples <= 0)
			{
				throw new ArgumentException("Length of created clip must be larger than 0");
			}
			if (channels <= 0)
			{
				throw new ArgumentException("Number of channels in created clip must be greater than 0");
			}
			if (frequency <= 0)
			{
				throw new ArgumentException("Frequency in created clip must be greater than 0");
			}
			AudioClip audioClip = Construct_Internal();
			if (pcmreadercallback != null)
			{
				audioClip.m_PCMReaderCallback += pcmreadercallback;
			}
			if (pcmsetpositioncallback != null)
			{
				audioClip.m_PCMSetPositionCallback += pcmsetpositioncallback;
			}
			audioClip.CreateUserSound(name, lengthSamples, channels, frequency, stream);
			return audioClip;
		}

		[RequiredByNativeCode]
		private void InvokePCMReaderCallback_Internal(float[] data)
		{
			if (m_PCMReaderCallback != null)
			{
				m_PCMReaderCallback(data);
			}
		}

		[RequiredByNativeCode]
		private void InvokePCMSetPositionCallback_Internal(int position)
		{
			if (m_PCMSetPositionCallback != null)
			{
				m_PCMSetPositionCallback(position);
			}
		}
	}
}
