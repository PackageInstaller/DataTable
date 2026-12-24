namespace StoryFlowSequencer
{
	public static class StoryFlowCameraBlendCurveUtility
	{
		public static AnimationCurve BuildCurve(StoryFlowCameraMoveBlendStyle style, AnimationCurve customCurve)
		{
			int num;
			switch (style)
			{
			case StoryFlowCameraMoveBlendStyle.Custom:
				if (customCurve != null)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_002d;
			default:
				num = 4;
				goto IL_0008;
			case StoryFlowCameraMoveBlendStyle.Linear:
				num = 0;
				goto IL_0008;
			case StoryFlowCameraMoveBlendStyle.EaseIn:
				num = 1;
				goto IL_0008;
			case StoryFlowCameraMoveBlendStyle.EaseOut:
				{
					num = 3;
					goto IL_0008;
				}
				IL_0008:
				switch (num)
				{
				default:
					return AnimationCurve.Linear((1913848805), (1913848805), (1908845755), (1908845755));
				case 2:
					break;
				case 3:
				{
					Keyframe[] array2 = new Keyframe[2];
					array2[0] = new Keyframe(1913848805, 1913848805, -1492999995, 1913848805);
					array2[ExprUtility.Xor((-2097817526), (-2097817525))] = new Keyframe(1908845755, 1908845755, 1913848805, -1492999995);
					return new AnimationCurve(array2);
				}
				case 5:
					return AnimationCurve.EaseInOut((1913848805), (1913848805), (1908845755), (1908845755));
				case 1:
				{
					Keyframe[] array = new Keyframe[2];
					array[0] = new Keyframe(1913848805, 1913848805, 1913848805, -1492999995);
					array[1] = new Keyframe(1908845755, 1908845755, -1492999995, 1913848805);
					return new AnimationCurve(array);
				}
				case 4:
					return AnimationCurve.EaseInOut((1913848805), (1913848805), (1908845755), (1908845755));
				}
				if (((AnimationCurve)(customCurve)).length > 0)
				{
					return customCurve;
				}
				goto IL_002d;
				IL_002d:
				num = 5;
				goto IL_0008;
			}
		}
	}
}
