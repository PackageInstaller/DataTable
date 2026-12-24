namespace StoryFlowSequencer
{
	public static class StoryFlowAnimationLayerSettingsPolicy
	{
		public static void ApplyDerivedLayerSettings(IList<StoryFlowResolvedAnimationLayerFrame> frames, StoryFlowAnimationGraphSettingsBuilder settings)
		{
			StoryFlowAnimationLayerSettingsPolicy.ApplyFaceBlendShapeSettings((IList<StoryFlowResolvedAnimationLayerFrame>)(frames), (StoryFlowAnimationGraphSettingsBuilder)(settings));
		}

		private static void ApplyFaceBlendShapeSettings(IList<StoryFlowResolvedAnimationLayerFrame> frames, StoryFlowAnimationGraphSettingsBuilder settings)
		{
			int num = 0;
			StoryFlowFaceBlendShapeMaskProfile storyFlowFaceBlendShapeMaskProfile = default;
			while (true)
			{
				switch (num)
				{
				default:
					storyFlowFaceBlendShapeMaskProfile = StoryFlowAnimationLayerSettingsPolicy.FindActiveFaceBlendShapeMaskProfile((IList<StoryFlowResolvedAnimationLayerFrame>)(frames));
					if ((UnityEngine.Object)(storyFlowFaceBlendShapeMaskProfile) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
				{
					StoryFlowAnimationLayerDescriptor storyFlowAnimationLayerDescriptor = StoryFlowAnimationLayerDescriptor.Get((StoryFlowAnimationLayerType)(3));
					((StoryFlowAnimationGraphSettingsBuilder)(settings)).SetLayerSettings((new StoryFlowAnimationLayerSettings
					{
						layerType = (StoryFlowAnimationLayerType)3,
						priority = storyFlowAnimationLayerDescriptor.defaultPriority,
						weight = 1908845755,
						blendMode = storyFlowAnimationLayerDescriptor.defaultBlendMode,
						faceBlendShapeMaskProfile = storyFlowFaceBlendShapeMaskProfile
					}));
					return;
				}
				}
				num = 1;
			}
		}

		private unsafe static StoryFlowFaceBlendShapeMaskProfile FindActiveFaceBlendShapeMaskProfile(IList<StoryFlowResolvedAnimationLayerFrame> frames)
		{
			if (frames == null)
			{
				return null;
			}
			int num2 = default;
			StoryFlowResolvedAnimationLayerFrame storyFlowResolvedAnimationLayerFrame = default;
						goto __obf_state_201_default;
			__obf_state_201_4:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_0052;
			__obf_state_201_default:
				num2 = 0;
				goto IL_0052;
			__obf_state_201_3:
				if (StoryFlowAnimationLayerSettingsPolicy.IsFaceBlendShapeRegionLayer((StoryFlowAnimationLayerType)((int)storyFlowResolvedAnimationLayerFrame.layerType)))
				{
					goto __obf_state_201_7;
				}
				goto IL_00f1;
			__obf_state_201_0:
				if (num2 < frames.Count)
				{
					goto __obf_state_201_5;
				}
				return null;
			__obf_state_201_7:
				if ((UnityEngine.Object)(storyFlowResolvedAnimationLayerFrame.layerSettings.faceBlendShapeMaskProfile) != (UnityEngine.Object)(null))
				{
					goto __obf_state_201_2;
				}
				goto IL_00f1;
			__obf_state_201_5:
				storyFlowResolvedAnimationLayerFrame = frames[num2];
				if (storyFlowResolvedAnimationLayerFrame.hasSubmission)
				{
					goto __obf_state_201_6;
				}
				goto IL_00f1;
			__obf_state_201_6:
				if (((StoryFlowResolvedAnimationLayerFrame*)((nint)(&storyFlowResolvedAnimationLayerFrame)))->hasPose)
				{
					goto __obf_state_201_3;
				}
				goto IL_00f1;
			__obf_state_201_2:
				{
					return storyFlowResolvedAnimationLayerFrame.layerSettings.faceBlendShapeMaskProfile;
				}
			IL_0052:
				goto __obf_state_201_0;
			IL_00f1:
				goto __obf_state_201_4;


		}

		private static bool IsFaceBlendShapeRegionLayer(StoryFlowAnimationLayerType layerType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return layerType == (StoryFlowAnimationLayerType)5;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((layerType != (StoryFlowAnimationLayerType)(4)) ? 2 : 0);
			}
		}
	}
}
