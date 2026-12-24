namespace uLipSync
{
	public class uLipSyncAnimator : MonoBehaviour
	{
		[Serializable]
		public class AnimatorInfo
		{
			public string phoneme;

			public string name;

			public int nameHash;

			public int index;

			public float maxWeight = 1f;

			public float weight { get; set; }

			public float weightVelocity { get; set; }
		}

		public UpdateMethod updateMethod;

		public Animator animator;

		public List<AnimatorInfo> parameters = new List<AnimatorInfo>();

		public float minVolume = -2.5f;

		public float maxVolume = -1.5f;

		[Range(0f, 0.3f)]
		public float smoothness = 0.05f;

		[Range(0.0001f, 0.01f)]
		public float minimalValueThreshold = 0.001f;

		private LipSyncInfo _info;

		private bool _lipSyncUpdated;

		private float _volume;

		private float _openCloseVelocity;

		protected float volume => _volume;

		private void UpdateLipSync()
		{
			UpdateVolume();
			UpdateVowels();
			_lipSyncUpdated = false;
		}

		public void OnLipSyncUpdate(LipSyncInfo info)
		{
			_info = info;
			_lipSyncUpdated = true;
			if (updateMethod == UpdateMethod.LipSyncUpdateEvent)
			{
				UpdateLipSync();
				OnApplyAnimator();
			}
		}

		private void Awake()
		{
			foreach (AnimatorInfo parameter in parameters)
			{
				parameter.nameHash = Animator.StringToHash(parameter.name);
			}
		}

		private void Update()
		{
			if (updateMethod != UpdateMethod.LipSyncUpdateEvent)
			{
				UpdateLipSync();
			}
			if (updateMethod == UpdateMethod.Update)
			{
				OnApplyAnimator();
			}
		}

		private void LateUpdate()
		{
			if (updateMethod == UpdateMethod.LateUpdate)
			{
				OnApplyAnimator();
			}
		}

		private void FixedUpdate()
		{
			if (updateMethod == UpdateMethod.FixedUpdate)
			{
				OnApplyAnimator();
			}
		}

		private float SmoothDamp(float value, float target, float threshold, ref float velocity)
		{
			float num = Mathf.SmoothDamp(value, target, ref velocity, smoothness);
			if (Mathf.Abs(num) < threshold)
			{
				num = 0f;
			}
			return num;
		}

		private void UpdateVolume()
		{
			float target = 0f;
			if (_lipSyncUpdated && _info.rawVolume > 0f)
			{
				target = Mathf.Log10(_info.rawVolume);
				target = (target - minVolume) / Mathf.Max(maxVolume - minVolume, 0.0001f);
				target = Mathf.Clamp(target, 0f, 1f);
			}
			_volume = SmoothDamp(_volume, target, minimalValueThreshold, ref _openCloseVelocity);
		}

		private void UpdateVowels()
		{
			float num = 0f;
			Dictionary<string, float> phonemeRatios = _info.phonemeRatios;
			foreach (AnimatorInfo parameter in parameters)
			{
				float value = 0f;
				if (phonemeRatios != null && !string.IsNullOrEmpty(parameter.phoneme))
				{
					phonemeRatios.TryGetValue(parameter.phoneme, out value);
				}
				float velocity = parameter.weightVelocity;
				parameter.weight = SmoothDamp(parameter.weight, value, minimalValueThreshold, ref velocity);
				parameter.weightVelocity = velocity;
				num += parameter.weight;
			}
			foreach (AnimatorInfo parameter2 in parameters)
			{
				parameter2.weight = ((num > 0f) ? (parameter2.weight / num) : 0f);
			}
		}

		public void ApplyAnimator()
		{
			if (updateMethod == UpdateMethod.External)
			{
				OnApplyAnimator();
			}
		}

		private void OnApplyAnimator()
		{
			if (!animator)
			{
				return;
			}
			foreach (AnimatorInfo parameter in parameters)
			{
				if (parameter.index >= 0)
				{
					animator.SetFloat(parameter.nameHash, 0f);
				}
			}
			foreach (AnimatorInfo parameter2 in parameters)
			{
				if (parameter2.index >= 0)
				{
					float num = animator.GetFloat(parameter2.nameHash);
					num += parameter2.weight * parameter2.maxWeight * volume;
					animator.SetFloat(parameter2.nameHash, num);
				}
			}
		}
	}
}
