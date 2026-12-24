namespace uLipSync
{
	[RequireComponent(typeof(AudioSource))]
	public class uLipSyncCalibrationAudioPlayer : MonoBehaviour
	{
		public AudioClip clip;

		public float start;

		public float end = 1f;

		public float crossFadeDuration = 0.05f;

		private AudioClip _tmpClip;

		private float[] _data;

		private int _currentPos;

		private bool _audioReadCalled;

		private int _sampleRate;

		private int _sampleCount;

		private int _channels = 1;

		private int _crossFadeDataCount;

		private readonly object _lockObject = new object();

		private bool _isApplyRequested;

		private int playDataSampleCount => _sampleCount - _crossFadeDataCount;

		public bool isPlaying
		{
			get
			{
				AudioSource component = GetComponent<AudioSource>();
				if ((bool)component)
				{
					return component.isPlaying;
				}
				return false;
			}
		}

		private void OnEnable()
		{
			Apply();
		}

		private void OnDisable()
		{
			UnityEngine.Object.Destroy(_tmpClip);
		}

		public void RequestApply()
		{
			_isApplyRequested = true;
		}

		private void Update()
		{
			lock (_lockObject)
			{
				if (_audioReadCalled)
				{
					_sampleRate = AudioSettings.outputSampleRate;
					if (_isApplyRequested)
					{
						Apply();
					}
				}
			}
		}

		private void Apply()
		{
			if (!clip)
			{
				return;
			}
			AudioSource component = GetComponent<AudioSource>();
			if ((bool)component)
			{
				int num = (int)((float)clip.samples * start);
				int num2 = (int)((float)clip.samples * end);
				int frequency = clip.frequency;
				_sampleCount = num2 - num;
				_channels = clip.channels;
				_crossFadeDataCount = (int)((float)_sampleRate * crossFadeDuration);
				_crossFadeDataCount = Mathf.Min(_crossFadeDataCount, _sampleCount / 2 - 1);
				_data = new float[_sampleCount * _channels];
				clip.GetData(_data, num);
				AudioClip tmpClip = (component.clip = AudioClip.Create($"{clip.name}-{num}-{num2}", playDataSampleCount, _channels, frequency, stream: true, OnAudioRead, OnAudioSetPosition));
				component.loop = true;
				component.Play();
				if ((bool)_tmpClip)
				{
					UnityEngine.Object.DestroyImmediate(_tmpClip, allowDestroyingAssets: true);
				}
				_tmpClip = tmpClip;
				_isApplyRequested = false;
			}
		}

		private void OnAudioRead(float[] data)
		{
			lock (_lockObject)
			{
				_audioReadCalled = true;
				for (int i = 0; i < data.Length / _channels; i++)
				{
					for (int j = 0; j < _channels; j++)
					{
						int num = i * _channels + j;
						if (_currentPos < _crossFadeDataCount)
						{
							float num2 = (float)_currentPos / (float)_crossFadeDataCount;
							float num3 = Mathf.Sin(MathF.PI / 2f * num2);
							float num4 = Mathf.Cos(MathF.PI / 2f * num2);
							int currentPos = _currentPos;
							int num5 = _sampleCount - (_crossFadeDataCount - _currentPos);
							float num6 = _data[currentPos * _channels + j];
							float num7 = _data[num5 * _channels + j];
							data[num] = num6 * num3 + num7 * num4;
						}
						else
						{
							data[num] = _data[_currentPos * _channels + j];
						}
					}
					_currentPos = (_currentPos + 1) % playDataSampleCount;
				}
			}
		}

		private void OnAudioSetPosition(int newPosition)
		{
			lock (_lockObject)
			{
				_currentPos = newPosition;
			}
		}

		public void Pause()
		{
			AudioSource component = GetComponent<AudioSource>();
			if ((bool)component)
			{
				component.Pause();
			}
		}

		public void UnPause()
		{
			AudioSource component = GetComponent<AudioSource>();
			if ((bool)component)
			{
				component.UnPause();
			}
		}
	}
}
