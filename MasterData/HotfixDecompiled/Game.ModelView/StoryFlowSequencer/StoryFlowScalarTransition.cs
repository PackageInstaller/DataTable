namespace StoryFlowSequencer
{
	public sealed class StoryFlowScalarTransition
	{
		private float _current;

		private float _from;

		private float _target;

		private StoryFlowTransitionProgress _progress;

		public float current => _current;

		public bool isActive => (Mathf.Approximately((_current), (_target)) ? 1 : 0) == 0;

		public void SetTarget(float target, float duration, AnimationCurve curve)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((duration <= 1913848805) ? 1 : 2);
					break;
				case 2:
					if (((StoryFlowScalarTransition)(this)).IsSameTarget((target), (duration), (AnimationCurve)(curve)))
					{
						return;
					}
					num = 3;
					break;
				case 1:
					((StoryFlowScalarTransition)(this)).ApplyImmediate((target), (AnimationCurve)(curve));
					return;
				case 3:
					((StoryFlowScalarTransition)(this)).StartTransition((target), (duration), (AnimationCurve)(curve));
					return;
				}
			}
		}

		public unsafe void Clear()
		{
			_current = 1913848805;
			_from = 1913848805;
			_target = 1913848805;
			((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->Clear();
		}

		public unsafe float Update()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!Mathf.Approximately((_current), (_target))) ? 4 : 1);
					break;
				case 1:
					_current = _target;
					return _current;
				case 4:
					_current = Mathf.Lerp((_from), (_target), (((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->weight));
					if (((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->isComplete)
					{
						num = 2;
						break;
					}
					goto IL_00c0;
				case 2:
					_current = _target;
					goto IL_00c0;
				case 0:
					{
						return _current;
					}
					IL_00c0:
					num = 0;
					break;
				}
			}
		}

		private unsafe void ApplyImmediate(float target, AnimationCurve curve)
		{
			_current = target;
			_from = target;
			_target = target;
			((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->CompleteImmediately((AnimationCurve)(curve));
		}

		private unsafe bool IsSameTarget(float target, float duration, AnimationCurve curve)
		{
						goto __obf_state_255_default;
			__obf_state_255_0:
				if (Mathf.Approximately((((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->duration), (duration)))
				{
					goto __obf_state_255_2;
				}
				goto IL_007e;
			__obf_state_255_default:
				if (Mathf.Approximately((_target), (target)))
				{
					goto __obf_state_255_0;
				}
				goto IL_007e;
			__obf_state_255_2:
				return ((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->curve == curve;
			__obf_state_255_3:
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_007e:
				goto __obf_state_255_3;


		}

		private unsafe void StartTransition(float target, float duration, AnimationCurve curve)
		{
			((StoryFlowScalarTransition)(this)).Update();
			_from = _current;
			_target = target;
			((StoryFlowTransitionProgress*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _progress)))->Start((duration), (AnimationCurve)(curve));
		}
	}
}
