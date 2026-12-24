namespace StoryFlowSequencer
{
	public static class StoryFlowCurveUtility
	{
		public static AnimationCurve Copy(AnimationCurve curve)
		{
			if (curve == null)
			{
				return null;
			}
			switch (0)
			{
			default:
			{
				AnimationCurve animationCurve = new AnimationCurve(((AnimationCurve)(curve)).keys);
				((AnimationCurve)(animationCurve)).preWrapMode = (WrapMode)((int)((AnimationCurve)(curve)).preWrapMode);
				((AnimationCurve)(animationCurve)).postWrapMode = (WrapMode)((int)((AnimationCurve)(curve)).postWrapMode);
				return animationCurve;
			}
			}
		}

		public static bool AreEqual(AnimationCurve left, AnimationCurve right)
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (left != right)
					{
						num = ((left == null || right == null) ? 1 : 3);
					}
					else
					{
						num = 5;
					}
					break;
				case 1:
					return (byte)(0) != 0;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00db;
				case 8:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = (StoryFlowCurveUtility.AreEqual((((AnimationCurve)(left))[(num2)]), (((AnimationCurve)(right))[(num2)])) ? 9 : 0);
					break;
				case 6:
					num = ((num2 < ((AnimationCurve)(left)).length) ? 7 : 2);
					break;
				case 10:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00db;
				case 11:
					if (((AnimationCurve)(left)).postWrapMode == ((AnimationCurve)(right)).postWrapMode)
					{
						num = 10;
						break;
					}
					goto IL_0110;
				case 3:
					if (((AnimationCurve)(left)).length == ((AnimationCurve)(right)).length)
					{
						num = 12;
						break;
					}
					goto IL_0110;
				case 12:
					if (((AnimationCurve)(left)).preWrapMode == ((AnimationCurve)(right)).preWrapMode)
					{
						num = 11;
						break;
					}
					goto IL_0110;
				case 5:
					return (byte)(1) != 0;
				case 2:
					{
						return (byte)(1) != 0;
					}
					IL_0110:
					num = 8;
					break;
					IL_00db:
					num = 6;
					break;
				}
			}
		}

		public unsafe static bool AreEqual(Keyframe left, Keyframe right)
		{
						goto __obf_state_253_default;
			__obf_state_253_3:
				if (((Keyframe*)((nint)(&left)))->value == ((Keyframe*)((nint)(&right)))->value)
				{
					goto __obf_state_253_2;
				}
				goto IL_00a3;
			__obf_state_253_6:
				if (((Keyframe*)((nint)(&left)))->outTangent == ((Keyframe*)((nint)(&right)))->outTangent)
				{
					goto __obf_state_253_1;
				}
				goto IL_00a3;
			__obf_state_253_2:
				if (((Keyframe*)((nint)(&left)))->inTangent == ((Keyframe*)((nint)(&right)))->inTangent)
				{
					goto __obf_state_253_6;
				}
				goto IL_00a3;
			__obf_state_253_0:
				return ((Keyframe*)((nint)(&left)))->weightedMode == ((Keyframe*)((nint)(&right)))->weightedMode;
			__obf_state_253_4:
				if (((Keyframe*)((nint)(&left)))->outWeight == ((Keyframe*)((nint)(&right)))->outWeight)
				{
					goto __obf_state_253_0;
				}
				goto IL_00a3;
			__obf_state_253_1:
				if (((Keyframe*)((nint)(&left)))->inWeight == ((Keyframe*)((nint)(&right)))->inWeight)
				{
					goto __obf_state_253_4;
				}
				goto IL_00a3;
			__obf_state_253_default:
				if (((Keyframe*)((nint)(&left)))->time == ((Keyframe*)((nint)(&right)))->time)
				{
					goto __obf_state_253_3;
				}
				goto IL_00a3;
			__obf_state_253_5:
				{
					return (byte)(0) != 0;
				}
			IL_00a3:
				goto __obf_state_253_5;


		}
	}
}
