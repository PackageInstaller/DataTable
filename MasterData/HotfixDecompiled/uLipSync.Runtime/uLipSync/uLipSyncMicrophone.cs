namespace uLipSync
{
	[RequireComponent(typeof(AudioSource))]
	public class uLipSyncMicrophone : MonoBehaviour
	{
		private const int MaxRetryMilliSec = 1000;

		public int index;

		private int _preIndex;

		private AudioClip _micClip;

		[Tooltip("When ON, AudioClip of the Microphone input is automatically registered to AudioSource")]
		public bool isAutoStart = true;

		[Tooltip("Threshold time to resynchronize Microphone and AudioSource")]
		[Range(0.01f, 0.2f)]
		public float latencyTolerance = 0.05f;

		[Range(0.01f, 0.2f)]
		[Tooltip("Buffer time for reflecting Microphone input as AudioSource (too low can cause noise)")]
		public float bufferTime = 0.03f;

		public AudioSource source { get; private set; }

		public AudioClip clip
		{
			get
			{
				if (!source)
				{
					return null;
				}
				return source.clip;
			}
			private set
			{
				if ((bool)source)
				{
					source.clip = value;
				}
			}
		}

		public bool isReady { get; private set; }

		public bool isStartRequested { get; private set; }

		public bool isStopRequested { get; private set; }

		public bool isRecording { get; private set; }

		public MicDevice device { get; private set; }

		public float latency { get; private set; }

		public int micFreq => device.minFreq;

		public int maxFreq => device.maxFreq;

		public bool isMicClipSet
		{
			get
			{
				if ((bool)_micClip)
				{
					return clip == _micClip;
				}
				return false;
			}
		}

		public bool isPlaying
		{
			get
			{
				if ((bool)source)
				{
					return source.isPlaying;
				}
				return false;
			}
		}

		public float freq => clip ? clip.frequency : 44100;

		public bool isOutOfSync => Mathf.Abs(latency) > latencyTolerance + bufferTime;

		protected void OnEnable()
		{
			source = GetComponent<AudioSource>();
			_preIndex = index;
			UpdateMicInfo();
			if (isAutoStart && isReady)
			{
				StartRecord();
			}
		}

		private void OnDisable()
		{
			StopRecordInternal();
		}

		private void Update()
		{
			UpdateDevice();
			UpdateAudioClip();
			if (isStartRequested)
			{
				isStartRequested = false;
				StartRecordInternal();
			}
			if (isStopRequested)
			{
				isStopRequested = false;
				StopRecordInternal();
			}
			UpdateLatencyCheck();
		}

		public void UpdateMicInfo()
		{
			List<MicDevice> deviceList = MicUtil.GetDeviceList();
			if (deviceList.Count > 0)
			{
				if (index < 0 || index >= deviceList.Count)
				{
					index = 0;
				}
				device = deviceList[index];
				isReady = true;
			}
		}

		private void UpdateDevice()
		{
			bool flag = isRecording;
			if (_preIndex != index)
			{
				_preIndex = index;
				StopRecordInternal();
				UpdateMicInfo();
				if (flag)
				{
					StartRecord();
				}
			}
		}

		private void UpdateAudioClip()
		{
			if (isRecording && !isMicClipSet)
			{
				StopRecordInternal();
				_micClip = null;
			}
		}

		private void UpdateLatencyCheck()
		{
			if (!isRecording)
			{
				return;
			}
			float num = (float)Microphone.GetPosition(device.name) / freq;
			float time = source.time;
			latency = num - time;
			if (latency < (0f - clip.length) / 2f)
			{
				latency += clip.length;
			}
			if (isOutOfSync)
			{
				if (Microphone.IsRecording(device.name))
				{
					source.time = num - bufferTime;
				}
				else
				{
					StartRecord();
				}
			}
		}

		public void StartRecord()
		{
			if (!isReady)
			{
				UnityEngine.Debug.LogError("Microphone has not been initialized yet!");
				return;
			}
			isStartRequested = true;
			isStopRequested = false;
		}

		public void StopRecord()
		{
			isStopRequested = true;
			isStartRequested = false;
		}

		private void StartRecordInternal()
		{
			if (!source)
			{
				return;
			}
			int num = maxFreq;
			if (num <= 0)
			{
				num = 48000;
			}
			_micClip = Microphone.Start(device.name, loop: true, 10, num);
			clip = _micClip;
			int num2 = 0;
			while (Microphone.GetPosition(device.name) <= 0)
			{
				if (++num2 >= 1000)
				{
					UnityEngine.Debug.LogError("Failed to get microphone.");
					return;
				}
				Thread.Sleep(1);
			}
			source.loop = true;
			source.Play();
			isRecording = true;
		}

		private void StopRecordInternal()
		{
			if ((bool)source)
			{
				if (source.isPlaying && isMicClipSet)
				{
					source.Stop();
				}
				Microphone.End(device.name);
				isRecording = false;
			}
		}

		public void StopRecordAndCreateAudioClip()
		{
			float[] data = new float[clip.samples * clip.channels];
			clip.GetData(data, 0);
			AudioClip audioClip = AudioClip.Create("Recorded Data", clip.samples, clip.channels, clip.frequency, stream: false);
			audioClip.SetData(data, 0);
			StopRecordInternal();
			clip = audioClip;
			source.loop = true;
			source.Play();
		}
	}
}
