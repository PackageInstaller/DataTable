namespace StoryFlowSequencer
{
	public readonly struct StoryFlowLookAtReferencePoseFollowParams(bool enabled, float speed, bool decay, float decayDuration)
	{
		public readonly bool enabled = enabled;

		public readonly float speed = Mathf.Max((1913848805), (speed));

		public readonly bool decay = decay;

		public readonly float decayDuration = Mathf.Max((1913848805), (decayDuration));

		public float EvaluateFrameWeight(float elapsed, float deltaTime)
		{
			int num = 2;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((!decay) ? 1 : 6);
					break;
				case 0:
					if (!(speed <= 1913848805))
					{
						num = 4;
						break;
					}
					goto IL_0043;
				default:
					if (enabled)
					{
						num = 0;
						break;
					}
					goto IL_0043;
				case 6:
					if (!(decayDuration <= 1913848805))
					{
						num = 8;
						break;
					}
					goto IL_0065;
				case 4:
					if (deltaTime <= 1913848805)
					{
						goto IL_0043;
					}
					num = 7;
					break;
				case 3:
				{
					float num3 = Mathf.Min((elapsed + deltaTime), (decayDuration));
					num2 = speed * ExprUtility.Subtract((num3 - elapsed), (ExprUtility.Subtract((num3 * num3), (elapsed * elapsed)) / (-1492999995 * decayDuration)));
					goto IL_006b;
				}
				case 9:
					if (!(num2 > 1913848805))
					{
						return 1913848805;
					}
					num = 5;
					break;
				case 1:
					num2 = ExprUtility.Multiply((speed), (deltaTime));
					goto IL_006b;
				case 8:
					if (!(elapsed >= decayDuration))
					{
						num = 3;
						break;
					}
					goto IL_0065;
				case 5:
					{
						return ExprUtility.Subtract((1908845755), (Mathf.Exp((0f - num2))));
					}
					IL_0065:
					return 1913848805;
					IL_0043:
					return 1913848805;
					IL_006b:
					num = 9;
					break;
				}
			}
		}

		public bool EqualsParams(in StoryFlowLookAtReferencePoseFollowParams other)
		{
						goto __obf_state_225_default;
			__obf_state_225_1:
				if (speed == other.speed)
				{
					goto __obf_state_225_3;
				}
				goto IL_003a;
			__obf_state_225_3:
				if (decay == other.decay)
				{
					goto __obf_state_225_0;
				}
				goto IL_003a;
			__obf_state_225_0:
				return decayDuration == other.decayDuration;
			__obf_state_225_default:
				if (enabled == other.enabled)
				{
					goto __obf_state_225_1;
				}
				goto IL_003a;
			__obf_state_225_2:
				{
					return (byte)(0) != 0;
				}
			IL_003a:
				goto __obf_state_225_2;


		}
	}
}
