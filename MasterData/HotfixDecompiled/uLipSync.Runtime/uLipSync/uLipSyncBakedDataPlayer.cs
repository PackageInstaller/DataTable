namespace uLipSync
{
	[ExecuteAlways]
	public class uLipSyncBakedDataPlayer : MonoBehaviour
	{
		public AudioSource audioSource;

		public BakedData bakedData;

		public bool playOnAwake = true;

		public bool playAudioSource = true;

		[Range(0f, 1f)]
		public float volume = 1f;

		[Range(-0.3f, 0.3f)]
		public float timeOffset = -0.1f;

		public LipSyncUpdateEvent onLipSyncUpdate = new LipSyncUpdateEvent();

		private bool _isFirstPlay = true;

		private bool _isPlaying;

		private double _startTime;

		private bool _suspended;

		private double _suspendTime;

		public bool isPlaying => _isPlaying;

		public event Action OnLipSyncFinished;

		public void Suspend()
		{
			if (!_suspended)
			{
				_suspended = true;
				_suspendTime = Time.time;
			}
		}

		public void Resume()
		{
			if (_suspended)
			{
				_startTime += (double)Time.time - _suspendTime;
				_suspended = false;
			}
		}

		public void ResetSession()
		{
			Stop();
			bakedData = null;
			OnLipSyncFinished = null;
			_startTime = 0.0;
			_isFirstPlay = false;
			volume = 1f;
			timeOffset = -0.1f;
		}

		private void OnEnable()
		{
			_isFirstPlay = true;
		}

		private void OnDisable()
		{
			_isFirstPlay = false;
		}

		private void Update()
		{
			if (_suspended)
			{
				return;
			}
			if (!_isPlaying)
			{
				if (!_isFirstPlay || !playOnAwake)
				{
					return;
				}
				_isFirstPlay = false;
				Play();
			}
			if (!bakedData)
			{
				Stop();
			}
			else if ((double)Time.time - _startTime > (double)bakedData.duration)
			{
				Stop();
				OnLipSyncFinished?.Invoke();
				OnLipSyncFinished = null;
			}
			else
			{
				UpdateCallback();
			}
		}

		private void UpdateCallback()
		{
			if ((bool)bakedData)
			{
				double num = (double)Time.time - _startTime;
				BakedFrame frame = bakedData.GetFrame((float)num + timeOffset);
				frame.volume *= volume;
				LipSyncInfo lipSyncInfo = BakedData.GetLipSyncInfo(frame);
				onLipSyncUpdate.Invoke(lipSyncInfo);
			}
		}

		public void Play()
		{
			if ((bool)bakedData)
			{
				_isPlaying = true;
				_startTime = Time.time;
				if (_suspended)
				{
					_suspendTime = _startTime;
				}
				if (playAudioSource)
				{
					PlayAudioSource();
				}
			}
		}

		public void Play(BakedData data)
		{
			bakedData = data;
			Play();
		}

		public void StopWithFinishEvent()
		{
			Stop();
			OnLipSyncFinished?.Invoke();
			OnLipSyncFinished = null;
		}

		public void Stop()
		{
			if (_isPlaying)
			{
				_isPlaying = false;
				if (playAudioSource)
				{
					StopAudioSource();
				}
			}
		}

		private void PlayAudioSource()
		{
			if (!audioSource)
			{
				audioSource = GetComponent<AudioSource>() ?? gameObject.AddComponent<AudioSource>();
			}
			audioSource.clip = bakedData.audioClip;
			audioSource.volume = volume;
			audioSource.loop = false;
			audioSource.PlayDelayed(0.01f);
		}

		private void StopAudioSource()
		{
			if ((bool)audioSource)
			{
				audioSource.Stop();
			}
		}
	}
}
