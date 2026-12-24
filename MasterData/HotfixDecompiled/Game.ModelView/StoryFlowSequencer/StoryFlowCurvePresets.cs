namespace StoryFlowSequencer
{
	public static class StoryFlowCurvePresets
	{
		private const int PresetCount = 7;

		private static readonly AnimationCurve[] BlendInCache = new AnimationCurve[7];

		private static readonly AnimationCurve[] BlendOutCache = new AnimationCurve[7];

		public static AnimationCurve Resolve(StoryFlowCurveStyle style, AnimationCurve customCurve, bool isBlendOut)
		{
			int num = 7;
			StoryFlowCurveStyle storyFlowCurveStyle = default;
			int num8 = default;
			AnimationCurve[] array4 = default;
			AnimationCurve[] array3 = default;
			int num5 = default;
			AnimationCurve[] array6 = default;
			int num7 = default;
			AnimationCurve animationCurve2 = default;
			AnimationCurve[] array = default;
			int num2 = default;
			while (true)
			{
				AnimationCurve[] array2;
				int num4;
				AnimationCurve animationCurve;
				int num3;
				switch (num)
				{
				case 0:
					storyFlowCurveStyle = (StoryFlowCurveStyle)num8;
					array4 = (isBlendOut ? BlendOutCache : BlendInCache);
					num = 2;
					break;
				case 5:
					array2 = array3;
					num4 = num5;
					animationCurve = StoryFlowCurvePresets.CreateBlendIn((StoryFlowCurveStyle)((int)storyFlowCurveStyle));
					goto IL_0153;
				default:
					if (style == (StoryFlowCurveStyle)7 && customCurve != null)
					{
						num = 3;
						break;
					}
					goto IL_003a;
				case 8:
					if (style != (StoryFlowCurveStyle)7)
					{
						num3 = (int)style;
						goto IL_011b;
					}
					num = 1;
					break;
				case 3:
					if (((AnimationCurve)(customCurve)).length > 0)
					{
						return customCurve;
					}
					goto IL_003a;
				case 9:
					array6[num7] = animationCurve2;
					goto IL_0092;
				case 10:
				{
					AnimationCurve[] array5 = array;
					int num6 = num2;
					if (!isBlendOut)
					{
						num5 = num6;
						array3 = array5;
						num = 5;
					}
					else
					{
						num5 = num6;
						array3 = array5;
						num = 6;
					}
					break;
				}
				case 2:
					array = array4;
					num2 = (int)storyFlowCurveStyle;
					if (array[num2] == null)
					{
						num = 10;
						break;
					}
					goto IL_0092;
				case 6:
					array2 = array3;
					num4 = num5;
					animationCurve = StoryFlowCurvePresets.CreateBlendOut((StoryFlowCurveStyle)((int)storyFlowCurveStyle));
					goto IL_0153;
				case 1:
					num3 = 1;
					goto IL_011b;
				case 4:
					{
						return array[num2];
					}
					IL_0153:
					animationCurve2 = animationCurve;
					num7 = num4;
					array6 = array2;
					num = 9;
					break;
					IL_0092:
					num = 4;
					break;
					IL_003a:
					num = 8;
					break;
					IL_011b:
					num8 = num3;
					num = 0;
					break;
				}
			}
		}

		public static StoryFlowCurveStyle Match(AnimationCurve curve, bool isBlendOut)
		{
			int num2 = default;
						goto __obf_state_252_default;
			__obf_state_252_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_007f;
			__obf_state_252_1:
				num2 += 1;
				goto IL_007f;
			__obf_state_252_3:
				if (num2 < 7)
				{
					goto __obf_state_252_0;
				}
				return (StoryFlowCurveStyle)7;
			__obf_state_252_0:
				{
					StoryFlowCurveStyle storyFlowCurveStyle = (StoryFlowCurveStyle)num2;
					if (StoryFlowCurveUtility.AreEqual((AnimationCurve)(curve), (AnimationCurve)(StoryFlowCurvePresets.Resolve((StoryFlowCurveStyle)((int)storyFlowCurveStyle), (AnimationCurve)(null), ((isBlendOut ? ((byte)1) : ((byte)0))) != 0))))
					{
						return storyFlowCurveStyle;
					}
					goto __obf_state_252_1;
				}
			IL_007f:
				goto __obf_state_252_3;


		}

		public unsafe static AnimationCurve CreateBlendIn(StoryFlowCurveStyle style)
		{
			switch ((style == StoryFlowCurveStyle.Linear) ? 1 : 0)
			{
			default:
				return AnimationCurve.Linear((1913848805), (1913848805), (1908845755), (1908845755));
			case 0:
			{
				float outTangent = default;
				float inTangent = default;
				StoryFlowCurvePresets.GetEndTangents((StoryFlowCurveStyle)((int)style), out *(float*)((UIntPtr)(&outTangent)), out *(float*)((UIntPtr)(&inTangent)));
				Keyframe[] array = new Keyframe[2];
				array[ExprUtility.Multiply((-1691519837), (0))] = new Keyframe(1913848805, 1913848805, 1913848805, outTangent);
				array[1] = new Keyframe(1908845755, 1908845755, inTangent, 1913848805);
				return new AnimationCurve(array);
			}
			}
		}

		public unsafe static AnimationCurve CreateBlendOut(StoryFlowCurveStyle style)
		{
			int num = 0;
			Keyframe[] array2 = default;
			int num2 = default;
			Keyframe[] array = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Keyframe keyframe = array2[num2];
					array[num2] = new Keyframe(((Keyframe*)((nint)(&keyframe)))->time, 1908845755 - ((Keyframe*)((nint)(&keyframe)))->value, ExprUtility.Negate((((Keyframe*)((nint)(&keyframe)))->inTangent)), 0f - ((Keyframe*)((nint)(&keyframe)))->outTangent);
					num2 += 1;
					goto IL_00a3;
				}
				default:
					array2 = ((AnimationCurve)(StoryFlowCurvePresets.CreateBlendIn((StoryFlowCurveStyle)((int)style)))).keys;
					array = new Keyframe[array2.Length];
					num2 = 0;
					goto IL_00a3;
				case 3:
					num = ((num2 < array2.Length) ? 2 : 1);
					break;
				case 1:
					{
						return new AnimationCurve(array);
					}
					IL_00a3:
					num = 3;
					break;
				}
			}
		}

		private static void GetEndTangents(StoryFlowCurveStyle style, out float startTangent, out float endTangent)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 1:
					startTangent = -1492999995;
					endTangent = 1913848805;
					return;
				case 3:
					startTangent = 1913848805;
					endTangent = -1330891684;
					return;
				case 5:
					startTangent = -875652431;
					endTangent = 1913848805;
					return;
				case 4:
					startTangent = -1330891684;
					endTangent = 1913848805;
					return;
				case 2:
					startTangent = 1913848805;
					endTangent = -875652431;
					return;
				case 0:
					startTangent = 1913848805;
					endTangent = 1913848805;
					return;
				}
				num = (style - (1)) switch
				{
					StoryFlowCurveStyle.HardOut => 1, 
					StoryFlowCurveStyle.HardIn => 5, 
					StoryFlowCurveStyle.EaseIn => 3, 
					StoryFlowCurveStyle.EaseInOut => 4, 
					StoryFlowCurveStyle.EaseOut => 2, 
					_ => 0, 
				};
			}
		}
	}
}
