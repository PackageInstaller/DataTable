namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 坐姿高度偏移轨道")]
	[Description("StoryFlow 坐姿高度偏移轨道：骨盆高度偏移 + 脚部钉扎。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/旧版 IK")]
	public sealed class StoryFlowSitHeightTrack : StoryFlowIKTrackBase<StoryFlowSitHeightClip>
	{
		public override string trackDisplayName => "StoryFlow 坐姿高度偏移轨道";

		public override string info => "坐姿高度偏移";

		protected override StoryFlowIKLayerKind layerKind => (StoryFlowIKLayerKind)(0);

		protected override bool OnInitializeTrack()
		{
			return ((CutsceneTrack)(this)).root != null;
		}

		protected unsafe override StoryFlowIKSubmission CreateNoCoverageSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, string displayName, StoryFlowClipIdentity clipKey, StoryFlowTransitionMode transitionMode, float transitionDuration)
		{
			float num = 1913848805;
			StoryFlowSitHeightParams storyFlowSitHeightParams = new StoryFlowSitHeightParams(1913848805, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)(0) != 0);
			return StoryFlowIKSubmission.CreateSitHeight((sourceId), (rootTime), (previousTime), (string)(displayName), (clipKey), (num), in *(StoryFlowSitHeightParams*)((UIntPtr)(&storyFlowSitHeightParams)), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(null));
		}

		protected unsafe override StoryFlowIKSubmission BlendSubmission(List<ClipSample> samples, StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, string displayName, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			int num = 7;
			StoryFlowFrameSourceId storyFlowFrameSourceId3 = default;
			float num12 = default;
			float num11 = default;
			object obj3 = default;
			StoryFlowClipIdentity storyFlowClipIdentity4 = default;
			float num9 = default;
			ClipSample clipSample = default;
			int num16 = default;
			float num8 = default;
			float num10 = default;
			bool useFootPin = default;
			bool useFootPinWhenBodyUp = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId2 = default;
			float num3 = default;
			float num5 = default;
			object obj2 = default;
			StoryFlowClipIdentity storyFlowClipIdentity2 = default;
			float num7 = default;
			while (true)
			{
				StoryFlowFrameSourceId storyFlowFrameSourceId4;
				float num13;
				float num14;
				object obj4;
				StoryFlowClipIdentity storyFlowClipIdentity5;
				float num15;
				switch (num)
				{
				case 6:
					storyFlowFrameSourceId4 = storyFlowFrameSourceId3;
					num13 = num12;
					num14 = num11;
					obj4 = obj3;
					storyFlowClipIdentity5 = storyFlowClipIdentity4;
					num15 = 1913848805;
					goto IL_01eb;
				case 0:
					if (num9 <= 1913848805)
					{
						num9 = 1908845755;
					}
					num = 2;
					break;
				case 5:
					clipSample = samples[num16];
					num9 += clipSample.weight;
					num8 += clipSample.weight * ((StoryFlowSitHeightClip)(clipSample.clip)).heightOffset;
					if (clipSample.weight > num10)
					{
						num = 3;
						break;
					}
					goto IL_0131;
				case 3:
					num10 = clipSample.weight;
					useFootPin = ((StoryFlowSitHeightClip)(clipSample.clip)).useFootPin;
					useFootPinWhenBodyUp = ((StoryFlowSitHeightClip)(clipSample.clip)).useFootPinWhenBodyUp;
					goto IL_0131;
				default:
					num9 = 1913848805;
					num8 = 1913848805;
					num10 = -1069793968;
					useFootPin = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					useFootPinWhenBodyUp = (byte)(0) != 0;
					num16 = 0;
					goto IL_0058;
				case 1:
					num = ((num16 < samples.Count) ? 5 : 0);
					break;
				case 4:
					num16 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0058;
				case 9:
					storyFlowFrameSourceId4 = storyFlowFrameSourceId3;
					num13 = num12;
					num14 = num11;
					obj4 = obj3;
					storyFlowClipIdentity5 = storyFlowClipIdentity4;
					num15 = num10;
					goto IL_01eb;
				case 2:
				{
					StoryFlowClipIdentity storyFlowClipIdentity3 = ((StoryFlowIKTrackBase<StoryFlowSitHeightClip>)(this)).GetDominantClipKey((List<StoryFlowIKTrackBase<StoryFlowSitHeightClip>.ClipSample>)(samples));
					if (!(num10 <= 1913848805))
					{
						storyFlowClipIdentity4 = storyFlowClipIdentity3;
						obj3 = displayName;
						num11 = previousTime;
						num12 = rootTime;
						storyFlowFrameSourceId3 = sourceId;
						num = 9;
					}
					else
					{
						storyFlowClipIdentity4 = storyFlowClipIdentity3;
						obj3 = displayName;
						num11 = previousTime;
						num12 = rootTime;
						storyFlowFrameSourceId3 = sourceId;
						num = 6;
					}
					break;
				}
				case 8:
					{
						StoryFlowFrameSourceId storyFlowFrameSourceId = storyFlowFrameSourceId2;
						float num2 = num3;
						float num4 = num5;
						object obj = obj2;
						StoryFlowClipIdentity storyFlowClipIdentity = storyFlowClipIdentity2;
						float num6 = num7;
						StoryFlowSitHeightParams storyFlowSitHeightParams = new StoryFlowSitHeightParams(num8 / num9, useFootPin, useFootPinWhenBodyUp);
						return StoryFlowIKSubmission.CreateSitHeight((storyFlowFrameSourceId), (num2), (num4), (string)(obj), (storyFlowClipIdentity), (num6), in *(StoryFlowSitHeightParams*)((UIntPtr)(&storyFlowSitHeightParams)), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(transitionCurve));
					}
					IL_0131:
					num = 4;
					break;
					IL_01eb:
					num7 = num15;
					storyFlowClipIdentity2 = storyFlowClipIdentity5;
					obj2 = obj4;
					num5 = num14;
					num3 = num13;
					storyFlowFrameSourceId2 = storyFlowFrameSourceId4;
					num = 8;
					break;
					IL_0058:
					num = 1;
					break;
				}
			}
		}
	}
}
