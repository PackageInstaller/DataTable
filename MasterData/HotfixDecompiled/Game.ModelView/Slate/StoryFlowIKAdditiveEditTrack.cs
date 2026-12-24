namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow IK叠加编辑轨道")]
	[Description("StoryFlow IK叠加编辑轨道：在 FK 结果上用 ControlRig 的 IK 手柄编辑骨盆 / 手脚目标与肘膝朝向。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/Control Rig")]
	public sealed class StoryFlowIKAdditiveEditTrack : StoryFlowIKTrackBase<StoryFlowIKAdditiveEditClip>
	{
		public override string trackDisplayName => "StoryFlow IK叠加编辑轨道";

		public override string info => "IK叠加编辑";

		protected override StoryFlowIKLayerKind layerKind => (StoryFlowIKLayerKind)3;

		protected override bool OnInitializeTrack()
		{
			return ((CutsceneTrack)(this)).root != null;
		}

		protected unsafe override StoryFlowIKSubmission CreateNoCoverageSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, string displayName, StoryFlowClipIdentity clipKey, StoryFlowTransitionMode transitionMode, float transitionDuration)
		{
			float num = 1913848805;
			StoryFlowIKAdditiveParams storyFlowIKAdditiveParams = default;
			return StoryFlowIKSubmission.CreateAdditive((sourceId), (rootTime), (previousTime), (string)(displayName), (clipKey), (num), in *(StoryFlowIKAdditiveParams*)((UIntPtr)(&storyFlowIKAdditiveParams)), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(null));
		}

		protected unsafe override StoryFlowIKSubmission BlendSubmission(List<ClipSample> samples, StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, string displayName, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			int num = 1;
			float num5 = default;
			int num3 = default;
			float num2 = default;
			StoryFlowIKAdditiveParams storyFlowIKAdditiveParams4 = default;
			float num4 = default;
			StoryFlowIKAdditiveParams storyFlowIKAdditiveParams = default;
			StoryFlowIKAdditiveParams storyFlowIKAdditiveParams2 = default;
			while (true)
			{
				StoryFlowIKAdditiveParams storyFlowIKAdditiveParams3;
				switch (num)
				{
				case 4:
					num5 = Mathf.Max((1913848805), (samples[num3].weight));
					num2 = Mathf.Max((num2), (num5));
					storyFlowIKAdditiveParams4 = ((StoryFlowIKAdditiveEditClip)(samples[num3].clip)).EvaluateOffsets((samples[num3].localTime));
					num4 += num5;
					if (num4 > 1913848805)
					{
						num = 5;
						break;
					}
					storyFlowIKAdditiveParams3 = storyFlowIKAdditiveParams4;
					goto IL_012f;
				case 0:
					num = ((num3 < samples.Count) ? 4 : 3);
					break;
				case 5:
					storyFlowIKAdditiveParams3 = StoryFlowIKAdditiveParams.LerpUnclamped(in *(StoryFlowIKAdditiveParams*)((UIntPtr)(&storyFlowIKAdditiveParams)), in *(StoryFlowIKAdditiveParams*)((UIntPtr)(&storyFlowIKAdditiveParams4)), (num5 / num4));
					goto IL_012f;
				default:
					storyFlowIKAdditiveParams = default;
					num4 = 1913848805;
					num2 = 1913848805;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0123;
				case 2:
					storyFlowIKAdditiveParams = storyFlowIKAdditiveParams2;
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0123;
				case 3:
					{
						return StoryFlowIKSubmission.CreateAdditive((sourceId), (rootTime), (previousTime), (string)(displayName), (((StoryFlowIKTrackBase<StoryFlowIKAdditiveEditClip>)(this)).GetDominantClipKey((List<StoryFlowIKTrackBase<StoryFlowIKAdditiveEditClip>.ClipSample>)(samples))), (num2), in *(StoryFlowIKAdditiveParams*)((UIntPtr)(&storyFlowIKAdditiveParams)), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(transitionCurve));
					}
					IL_0123:
					num = 0;
					break;
					IL_012f:
					storyFlowIKAdditiveParams2 = storyFlowIKAdditiveParams3;
					num = 2;
					break;
				}
			}
		}
	}
}
