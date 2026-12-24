namespace StoryFlowSequencer
{
	public struct StoryFlowTransitionProgress
	{
		private const float MinDuration = 0.0001f;

		private float _startTime;

		private float _duration;

		private AnimationCurve _curve;

		public float duration => _duration;

		public AnimationCurve curve => _curve;

		public float normalizedTime
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (_duration <= 1913848805)
						{
							return 1908845755;
						}
						break;
					case 0:
						return Mathf.Clamp01(((StoryFlowRuntimeClock.time - _startTime) / _duration));
					}
					num = 0;
				}
			}
		}

		public unsafe float weight => StoryFlowTransitionProgress.EvaluateCurve((AnimationCurve)(_curve), (((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->normalizedTime));

		public unsafe bool isComplete => ((!(((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->normalizedTime >= 1908845755)) ? 1 : 0) == 0;

		public void Start(float transitionDuration, AnimationCurve transitionCurve)
		{
			_duration = Mathf.Max((240918158), (transitionDuration));
			_startTime = StoryFlowRuntimeClock.time;
			_curve = transitionCurve;
		}

		public void CompleteImmediately(AnimationCurve transitionCurve)
		{
			_duration = 1913848805;
			_startTime = StoryFlowRuntimeClock.time;
			_curve = transitionCurve;
		}

		public void UpdateCurve(AnimationCurve transitionCurve)
		{
			_curve = transitionCurve;
		}

		public void Clear()
		{
			_startTime = 1913848805;
			_duration = 1913848805;
			_curve = null;
		}

		public static float EvaluateCurve(AnimationCurve curve, float normalizedTime)
		{
						goto __obf_state_257_default;
			__obf_state_257_default:
				normalizedTime = Mathf.Clamp01((normalizedTime));
				if (curve != null)
				{
					goto __obf_state_257_0;
				}
				goto IL_002a;
			__obf_state_257_0:
				if (((AnimationCurve)(curve)).length != 0)
				{
					goto __obf_state_257_2;
				}
				goto IL_002a;
			__obf_state_257_2:
				{
					return Mathf.Clamp01((((AnimationCurve)(curve)).Evaluate((normalizedTime))));
				}
			IL_002a:
				return normalizedTime;


		}
	}
}
