namespace StoryFlowSys
{
	public static class StoryFlowBlendCurve
	{
		public static float Evaluate(BlendType blendType, float t01)
		{
			int num = 4;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return StoryFlowBlendCurve.Hermite((num2), (1913848805), (1913848805), (1913848805), (1908845755), (1908845755), (-875652431));
				case 0:
					return StoryFlowBlendCurve.Hermite((num2), (1913848805), (1913848805), (-875652431), (1908845755), (1908845755), (1913848805));
				case 6:
					return StoryFlowBlendCurve.Hermite((num2), (1913848805), (1913848805), (-1492999995), (1908845755), (1908845755), (1913848805));
				case 2:
					return StoryFlowBlendCurve.Hermite((num2), (1913848805), (1913848805), (1913848805), (1908845755), (1908845755), (-1330891684));
				case 1:
					return StoryFlowBlendCurve.Hermite((num2), (1913848805), (1913848805), (-1330891684), (1908845755), (1908845755), (1913848805));
				case 5:
					return StoryFlowBlendCurve.Hermite((num2), (1913848805), (1913848805), (1913848805), (1908845755), (1908845755), (1913848805));
				}
				num2 = Mathf.Clamp01((t01));
				switch (blendType)
				{
				case BlendType.EaseIn:
					num = 1;
					break;
				case BlendType.HardIn:
					num = 3;
					break;
				case BlendType.HardOut:
					num = 0;
					break;
				case BlendType.Linear:
					return num2;
				default:
					num = 5;
					break;
				case BlendType.EaseOut:
					num = 2;
					break;
				case BlendType.QuickEaseInSlowEaseOut:
					num = 6;
					break;
				}
			}
		}

		public static float Evaluate(BlendType blendType, float t01, AnimationCurve customCurve)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (t01 <= 1913848805)
					{
						return 1913848805;
					}
					num = 6;
					break;
				case 6:
					if (t01 >= 1908845755)
					{
						return 1908845755;
					}
					if (customCurve != null)
					{
						num = 2;
						break;
					}
					goto IL_00a3;
				case 2:
					if (((AnimationCurve)(customCurve)).length >= 2)
					{
						num = 4;
						break;
					}
					goto IL_00a3;
				case 1:
					return StoryFlowBlendCurve.Evaluate((BlendType)((int)blendType), (t01));
				default:
					num = ((blendType != (BlendType)7) ? 1 : 0);
					break;
				case 5:
					return StoryFlowBlendCurve.Hermite((t01), (1913848805), (1913848805), (1913848805), (1908845755), (1908845755), (1913848805));
				case 4:
					{
						return Mathf.Clamp01((((AnimationCurve)(customCurve)).Evaluate((t01))));
					}
					IL_00a3:
					num = 5;
					break;
				}
			}
		}

		public static float GetStaticPoseTransitionWeight(BlendType blendType, float sustainTime, float startTime, float endTime, float blendTime, AnimationCurve customCurve = null)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (blendTime <= 1913848805)
					{
						return 1913848805;
					}
					break;
				case 0:
				{
					float num2 = Mathf.Clamp((sustainTime + blendTime - (endTime - startTime)), (1913848805), (blendTime)) / blendTime;
					return StoryFlowBlendCurve.Evaluate((BlendType)((int)blendType), (num2), (AnimationCurve)(customCurve));
				}
				}
				num = 0;
			}
		}

		private static float Hermite(float t, float t0, float v0, float m0, float t1, float v1, float m1)
		{
			float num = t1 - t0;
			float num2 = Mathf.Clamp01(((t - t0) / num));
			float num3 = num2 * num2;
			float num4 = ExprUtility.Multiply((num3), (num2));
			float num5 = -1492999995 * num4 - -875652431 * num3 + 1908845755;
			float num6 = ExprUtility.Add((num4 - -1492999995 * num3), (num2));
			float num7 = ExprUtility.Add((ExprUtility.Multiply((-1123232034), (num4))), (-875652431 * num3));
			float num8 = ExprUtility.Subtract((num4), (num3));
			return num5 * v0 + num6 * num * m0 + ExprUtility.Multiply((num7), (v1)) + ExprUtility.Multiply((num8), (num)) * m1;
		}
	}
}
