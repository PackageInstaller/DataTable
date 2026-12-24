namespace uLipSync
{
	public class uLipSync : MonoBehaviour
	{
		public Profile profile;

		public LipSyncUpdateEvent onLipSyncUpdate = new LipSyncUpdateEvent();

		[Range(0f, 1f)]
		public float outputSoundGain = 1f;

		private AudioSource _audioSource;

		public uLipSyncAudioSource audioSourceProxy;

		private uLipSyncAudioSource _currentAudioSourceProxy;

		private JobHandle _jobHandle;

		private object _lockObject = new object();

		private bool _allocated;

		private int _index;

		private bool _isDataReceived;

		private NativeArray<float> _rawInputData;

		private NativeArray<float> _inputData;

		private NativeArray<float> _mfcc;

		private NativeArray<float> _mfccForOther;

		private NativeArray<float> _means;

		private NativeArray<float> _standardDeviations;

		private NativeArray<float> _phonemes;

		private NativeArray<float> _scores;

		private NativeArray<LipSyncJob.Info> _info;

		private List<int> _requestedCalibrationVowels = new List<int>();

		private Dictionary<string, float> _ratios = new Dictionary<string, float>();

		public NativeArray<float> mfcc => _mfccForOther;

		public LipSyncInfo result { get; private set; }

		private int inputSampleCount
		{
			get
			{
				if (!profile)
				{
					return AudioSettings.outputSampleRate;
				}
				float num = (float)AudioSettings.outputSampleRate / (float)profile.targetSampleRate;
				return Mathf.CeilToInt((float)profile.sampleCount * num);
			}
		}

		private int mfccNum
		{
			get
			{
				if (!profile)
				{
					return 12;
				}
				return profile.mfccNum;
			}
		}

		private void Awake()
		{
			UpdateAudioSource();
			UpdateAudioSourceProxy();
		}

		private void OnEnable()
		{
			AllocateBuffers();
		}

		private void OnDisable()
		{
			_jobHandle.Complete();
			DisposeBuffers();
		}

		private void Update()
		{
			if ((bool)profile && _jobHandle.IsCompleted)
			{
				UpdateResult();
				InvokeCallback();
				UpdateCalibration();
				UpdatePhonemes();
				ScheduleJob();
				UpdateBuffers();
				UpdateAudioSource();
				UpdateAudioSourceProxy();
			}
		}

		private void AllocateBuffers()
		{
			if (_allocated)
			{
				DisposeBuffers();
			}
			_allocated = true;
			_jobHandle.Complete();
			lock (_lockObject)
			{
				int length = inputSampleCount;
				int num = ((!profile) ? 1 : profile.mfccs.Count);
				_rawInputData = new NativeArray<float>(length, Allocator.Persistent);
				_inputData = new NativeArray<float>(length, Allocator.Persistent);
				_mfcc = new NativeArray<float>(mfccNum, Allocator.Persistent);
				_mfccForOther = new NativeArray<float>(mfccNum, Allocator.Persistent);
				_means = new NativeArray<float>(mfccNum, Allocator.Persistent);
				_standardDeviations = new NativeArray<float>(mfccNum, Allocator.Persistent);
				_scores = new NativeArray<float>(num, Allocator.Persistent);
				_phonemes = new NativeArray<float>(mfccNum * num, Allocator.Persistent);
				_info = new NativeArray<LipSyncJob.Info>(1, Allocator.Persistent);
			}
		}

		private void DisposeBuffers()
		{
			if (!_allocated)
			{
				return;
			}
			_allocated = false;
			_jobHandle.Complete();
			lock (_lockObject)
			{
				_rawInputData.Dispose();
				_inputData.Dispose();
				_mfcc.Dispose();
				_mfccForOther.Dispose();
				_means.Dispose();
				_standardDeviations.Dispose();
				_scores.Dispose();
				_phonemes.Dispose();
				_info.Dispose();
			}
		}

		private void UpdateBuffers()
		{
			if (inputSampleCount != _rawInputData.Length || profile.mfccs.Count * mfccNum != _phonemes.Length)
			{
				lock (_lockObject)
				{
					DisposeBuffers();
					AllocateBuffers();
				}
			}
		}

		private void UpdateResult()
		{
			_jobHandle.Complete();
			_mfccForOther.CopyFrom(_mfcc);
			int mainPhonemeIndex = _info[0].mainPhonemeIndex;
			string phoneme = profile.GetPhoneme(mainPhonemeIndex);
			float num = 0f;
			for (int i = 0; i < _scores.Length; i++)
			{
				num += _scores[i];
			}
			_ratios.Clear();
			for (int j = 0; j < _scores.Length; j++)
			{
				string phoneme2 = profile.GetPhoneme(j);
				float num2 = ((num > 0f) ? (_scores[j] / num) : 0f);
				if (!_ratios.ContainsKey(phoneme2))
				{
					_ratios.Add(phoneme2, 0f);
				}
				_ratios[phoneme2] += num2;
			}
			float volume = _info[0].volume;
			float num3 = -2.5f;
			float num4 = -1.5f;
			float num5 = Mathf.Log10(volume);
			num5 = (num5 - num3) / (num4 - num3);
			num5 = Mathf.Clamp(num5, 0f, 1f);
			result = new LipSyncInfo
			{
				phoneme = phoneme,
				volume = num5,
				rawVolume = volume,
				phonemeRatios = _ratios
			};
		}

		private void InvokeCallback()
		{
			if (onLipSyncUpdate != null)
			{
				onLipSyncUpdate.Invoke(result);
			}
		}

		private void UpdatePhonemes()
		{
			int num = 0;
			foreach (MfccData mfcc in profile.mfccs)
			{
				foreach (float item in mfcc.mfccNativeArray)
				{
					if (num >= _phonemes.Length)
					{
						break;
					}
					_phonemes[num++] = item;
				}
			}
		}

		private void ScheduleJob()
		{
			if (_isDataReceived)
			{
				_isDataReceived = false;
				int startIndex = 0;
				lock (_lockObject)
				{
					_inputData.CopyFrom(_rawInputData);
					_means.CopyFrom(profile.means);
					_standardDeviations.CopyFrom(profile.standardDeviation);
					startIndex = _index;
				}
				LipSyncJob jobData = new LipSyncJob
				{
					input = _inputData,
					startIndex = startIndex,
					outputSampleRate = AudioSettings.outputSampleRate,
					targetSampleRate = profile.targetSampleRate,
					melFilterBankChannels = profile.melFilterBankChannels,
					means = _means,
					standardDeviations = _standardDeviations,
					mfcc = _mfcc,
					phonemes = _phonemes,
					compareMethod = profile.compareMethod,
					scores = _scores,
					info = _info
				};
				_jobHandle = IJobExtensions.Schedule(jobData);
			}
		}

		public void RequestCalibration(int index)
		{
			_requestedCalibrationVowels.Add(index);
		}

		private void UpdateCalibration()
		{
			if (!profile)
			{
				return;
			}
			foreach (int requestedCalibrationVowel in _requestedCalibrationVowels)
			{
				profile.UpdateMfcc(requestedCalibrationVowel, mfcc, calib: true);
			}
			_requestedCalibrationVowels.Clear();
		}

		private void UpdateAudioSource()
		{
			if (!_audioSource)
			{
				_audioSource = GetComponent<AudioSource>();
			}
		}

		private void UpdateAudioSourceProxy()
		{
			if (!(audioSourceProxy == _currentAudioSourceProxy))
			{
				if ((bool)_currentAudioSourceProxy)
				{
					_currentAudioSourceProxy.onAudioFilterRead.RemoveListener(OnDataReceived);
				}
				if ((bool)audioSourceProxy)
				{
					audioSourceProxy.onAudioFilterRead.AddListener(OnDataReceived);
				}
				_currentAudioSourceProxy = audioSourceProxy;
			}
		}

		public void OnDataReceived(float[] input, int channels)
		{
			if (_rawInputData.Length == 0)
			{
				return;
			}
			lock (_lockObject)
			{
				int length = _rawInputData.Length;
				_index %= length;
				for (int i = 0; i < input.Length; i += channels)
				{
					_rawInputData[_index++ % length] = input[i];
				}
			}
			if (math.abs(outputSoundGain - 1f) > 1.1920929E-07f)
			{
				int num = input.Length;
				for (int j = 0; j < num; j++)
				{
					input[j] *= outputSoundGain;
				}
			}
			_isDataReceived = true;
		}

		private void OnAudioFilterRead(float[] input, int channels)
		{
			if (!audioSourceProxy)
			{
				OnDataReceived(input, channels);
			}
		}
	}
}
