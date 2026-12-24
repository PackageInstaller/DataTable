namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 全身IK轨道")]
	[Description("StoryFlow 全身IK轨道：动画 / 自定义 / 目标骨骼三模式。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/旧版 IK")]
	public sealed class StoryFlowFullBodyIKTrack : StoryFlowIKTrackBase<StoryFlowFullBodyIKClip>
	{
		public override string trackDisplayName => "StoryFlow 全身IK轨道";

		public override string info => "全身IK";

		protected override StoryFlowIKLayerKind layerKind => (StoryFlowIKLayerKind)2;

		protected override bool OnInitializeTrack()
		{
			return ((CutsceneTrack)(this)).root != null;
		}

		protected unsafe override StoryFlowIKSubmission CreateNoCoverageSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, string displayName, StoryFlowClipIdentity clipKey, StoryFlowTransitionMode transitionMode, float transitionDuration)
		{
			float num = 1913848805;
			StoryFlowFullBodyIKParams storyFlowFullBodyIKParams = default;
			return StoryFlowIKSubmission.CreateFullBody((sourceId), (rootTime), (previousTime), (string)(displayName), (clipKey), (num), in *(StoryFlowFullBodyIKParams*)((UIntPtr)(&storyFlowFullBodyIKParams)), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(null));
		}

		protected unsafe override StoryFlowIKSubmission BlendSubmission(List<ClipSample> samples, StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, string displayName, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			int num = 6;
			int num12 = default;
			float num10 = default;
			int index = default;
			int num11 = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId3 = default;
			float num6 = default;
			float num8 = default;
			object obj3 = default;
			StoryFlowClipIdentity storyFlowClipIdentity4 = default;
			StoryFlowFullBodyIKClip clip = default;
			StoryFlowFullBodyIKParams storyFlowFullBodyIKParams = default;
			StoryFlowFullBodyIKParams storyFlowFullBodyIKParams4 = default;
			bool flag = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId = default;
			float num2 = default;
			float num3 = default;
			object obj = default;
			StoryFlowClipIdentity storyFlowClipIdentity = default;
			float num4 = default;
			while (true)
			{
				StoryFlowFrameSourceId storyFlowFrameSourceId2;
				float num5;
				float num7;
				object obj2;
				StoryFlowClipIdentity storyFlowClipIdentity3;
				float num9;
				StoryFlowFullBodyIKParams storyFlowFullBodyIKParams3;
				switch (num)
				{
				case 1:
					num = ((samples.Count == ExprUtility.Xor((-2097817526), (-2097817525))) ? 7 : 4);
					break;
				case 16:
					num = ((num12 >= samples.Count) ? 1 : 11);
					break;
				case 11:
					if (samples[num12].weight > num10)
					{
						num = 15;
						break;
					}
					goto IL_028d;
				case 15:
					num10 = samples[num12].weight;
					index = num12;
					goto IL_028d;
				case 14:
					if (num11 < samples.Count)
					{
						num = 8;
						break;
					}
					goto IL_0248;
				default:
					index = 0;
					num10 = -1069793968;
					num12 = 0;
					goto IL_0144;
				case 5:
					storyFlowFrameSourceId2 = storyFlowFrameSourceId3;
					num5 = num6;
					num7 = num8;
					obj2 = obj3;
					storyFlowClipIdentity3 = storyFlowClipIdentity4;
					num9 = 1913848805;
					goto IL_0330;
				case 2:
					storyFlowFullBodyIKParams3 = StoryFlowFullBodyIKTrack.BlendSameModeParams((List<StoryFlowIKTrackBase<StoryFlowFullBodyIKClip>.ClipSample>)(samples), (StoryFlowFullBodyIKClip)(clip));
					goto IL_02f6;
				case 3:
					num12 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0144;
				case 10:
				{
					storyFlowFullBodyIKParams = storyFlowFullBodyIKParams4;
					StoryFlowClipIdentity storyFlowClipIdentity5 = ((StoryFlowIKTrackBase<StoryFlowFullBodyIKClip>)(this)).GetDominantClipKey((List<StoryFlowIKTrackBase<StoryFlowFullBodyIKClip>.ClipSample>)(samples));
					if (!(num10 <= 1913848805))
					{
						storyFlowClipIdentity4 = storyFlowClipIdentity5;
						obj3 = displayName;
						num8 = previousTime;
						num6 = rootTime;
						storyFlowFrameSourceId3 = sourceId;
						num = 13;
					}
					else
					{
						storyFlowClipIdentity4 = storyFlowClipIdentity5;
						obj3 = displayName;
						num8 = previousTime;
						num6 = rootTime;
						storyFlowFrameSourceId3 = sourceId;
						num = 5;
					}
					break;
				}
				case 4:
					clip = samples[index].clip;
					flag = (byte)(1) != 0;
					num11 = 0;
					goto IL_0088;
				case 0:
					storyFlowFullBodyIKParams3 = ((StoryFlowFullBodyIKClip)(clip)).BuildFullBodyParams();
					goto IL_02f6;
				case 12:
					num11 += 1;
					goto IL_0088;
				case 8:
					num = ((((StoryFlowFullBodyIKClip)(samples[num11].clip)).mode == ((StoryFlowFullBodyIKClip)(clip)).mode) ? 12 : 17);
					break;
				case 17:
					flag = (byte)(0) != 0;
					goto IL_0248;
				case 13:
					storyFlowFrameSourceId2 = storyFlowFrameSourceId3;
					num5 = num6;
					num7 = num8;
					obj2 = obj3;
					storyFlowClipIdentity3 = storyFlowClipIdentity4;
					num9 = num10;
					goto IL_0330;
				case 7:
				{
					StoryFlowClipIdentity storyFlowClipIdentity2 = ((StoryFlowIKTrackBase<StoryFlowFullBodyIKClip>)(this)).GetDominantClipKey((List<StoryFlowIKTrackBase<StoryFlowFullBodyIKClip>.ClipSample>)(samples));
					float weight = samples[0].weight;
					StoryFlowFullBodyIKParams storyFlowFullBodyIKParams2 = ((StoryFlowFullBodyIKClip)(samples[0].clip)).BuildFullBodyParams();
					return StoryFlowIKSubmission.CreateFullBody((sourceId), (rootTime), (previousTime), (string)(displayName), (storyFlowClipIdentity2), (weight), in *(StoryFlowFullBodyIKParams*)((UIntPtr)(&storyFlowFullBodyIKParams2)), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(transitionCurve));
				}
				case 9:
					{
						return StoryFlowIKSubmission.CreateFullBody((storyFlowFrameSourceId), (num2), (num3), (string)(obj), (storyFlowClipIdentity), (num4), in *(StoryFlowFullBodyIKParams*)((UIntPtr)(&storyFlowFullBodyIKParams)), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(transitionCurve));
					}
					IL_0088:
					num = 14;
					break;
					IL_02f6:
					storyFlowFullBodyIKParams4 = storyFlowFullBodyIKParams3;
					num = 10;
					break;
					IL_0330:
					num4 = num9;
					storyFlowClipIdentity = storyFlowClipIdentity3;
					obj = obj2;
					num3 = num7;
					num2 = num5;
					storyFlowFrameSourceId = storyFlowFrameSourceId2;
					num = 9;
					break;
					IL_0144:
					num = 16;
					break;
					IL_0248:
					num = (flag ? 2 : 0);
					break;
					IL_028d:
					num = 3;
					break;
				}
			}
		}

		private static StoryFlowFullBodyIKParams BlendSameModeParams(List<ClipSample> samples, StoryFlowFullBodyIKClip dominant)
		{
			int num = 6;
			float num4 = default;
			int num5 = default;
			Vector3[] array = default;
			Vector3[] array2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num4 += samples[num5].weight;
					num5 += 1;
					goto IL_00ae;
				default:
					num4 = 1913848805;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ae;
				case 3:
					array = new Vector3[10];
					array2 = new Vector3[10];
					num2 = 0;
					goto IL_0096;
				case 0:
					num = ((num5 >= samples.Count) ? 1 : 4);
					break;
				case 1:
					if (num4 <= 1913848805)
					{
						num4 = 1908845755;
					}
					num = 3;
					break;
				case 7:
				{
					float num3 = samples[num2].weight / num4;
					StoryFlowFullBodyIKClipParams storyFlowFullBodyIKClipParams2 = ((IStoryFlowPolymorphicActorActionClip<StoryFlowFullBodyIKClipParams>)(samples[num2].clip)).GetCfg();
					ref Vector3 reference = ref array[0];
					reference = (reference) + ((num3) * (storyFlowFullBodyIKClipParams2.pelvisPos));
					ref Vector3 reference2 = ref array2[0];
					reference2 = (reference2) + ((num3) * (storyFlowFullBodyIKClipParams2.pelvisRot));
					ref Vector3 reference3 = ref array[1];
					reference3 = (reference3) + ((num3) * (storyFlowFullBodyIKClipParams2.leftHandPos));
					ref Vector3 reference4 = ref array2[1];
					reference4 = (reference4) + ((num3) * (storyFlowFullBodyIKClipParams2.leftHandRot));
					ref Vector3 reference5 = ref array[2];
					reference5 = (reference5) + ((num3) * (storyFlowFullBodyIKClipParams2.rightHandPos));
					ref Vector3 reference6 = ref array2[2];
					reference6 = (reference6) + ((num3) * (storyFlowFullBodyIKClipParams2.rightHandRot));
					ref Vector3 reference7 = ref array[3];
					reference7 = (reference7) + ((num3) * (storyFlowFullBodyIKClipParams2.leftFootPos));
					ref Vector3 reference8 = ref array2[3];
					reference8 = (reference8) + ((num3) * (storyFlowFullBodyIKClipParams2.leftFootRot));
					ref Vector3 reference9 = ref array[ExprUtility.Add((2018297415), (-2018297411))];
					reference9 = (reference9) + ((num3) * (storyFlowFullBodyIKClipParams2.rightFootPos));
					ref Vector3 reference10 = ref array2[4];
					reference10 = (reference10) + ((num3) * (storyFlowFullBodyIKClipParams2.rightFootRot));
					ref Vector3 reference11 = ref array[5];
					reference11 = (reference11) + ((num3) * (storyFlowFullBodyIKClipParams2.pelvisPosOffset));
					ref Vector3 reference12 = ref array2[5];
					reference12 = (reference12) + ((num3) * (storyFlowFullBodyIKClipParams2.pelvisRotOffset));
					ref Vector3 reference13 = ref array[6];
					reference13 = (reference13) + ((num3) * (storyFlowFullBodyIKClipParams2.leftHandPosOffset));
					ref Vector3 reference14 = ref array2[6];
					reference14 = (reference14) + ((num3) * (storyFlowFullBodyIKClipParams2.leftHandRotOffset));
					ref Vector3 reference15 = ref array[7];
					reference15 = (reference15) + ((num3) * (storyFlowFullBodyIKClipParams2.rightHandPosOffset));
					ref Vector3 reference16 = ref array2[7];
					reference16 = (reference16) + ((num3) * (storyFlowFullBodyIKClipParams2.rightHandRotOffset));
					ref Vector3 reference17 = ref array[8];
					reference17 = (reference17) + ((num3) * (storyFlowFullBodyIKClipParams2.leftFootPosOffset));
					ref Vector3 reference18 = ref array2[8];
					reference18 = (reference18) + ((num3) * (storyFlowFullBodyIKClipParams2.leftFootRotOffset));
					ref Vector3 reference19 = ref array[9];
					reference19 = (reference19) + ((num3) * (storyFlowFullBodyIKClipParams2.rightFootPosOffset));
					ref Vector3 reference20 = ref array2[9];
					reference20 = (reference20) + ((num3) * (storyFlowFullBodyIKClipParams2.rightFootRotOffset));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0096;
				}
				case 5:
					num = ((num2 < samples.Count) ? 7 : 2);
					break;
				case 2:
					{
						StoryFlowFullBodyIKClipParams storyFlowFullBodyIKClipParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowFullBodyIKClipParams>)(dominant)).GetCfg();
						return new StoryFlowFullBodyIKParams(((StoryFlowFullBodyIKClip)(dominant)).mode, storyFlowFullBodyIKClipParams.useFullBodyIK, storyFlowFullBodyIKClipParams.usePelvisTarget, storyFlowFullBodyIKClipParams.useHandTarget, storyFlowFullBodyIKClipParams.useFootTarget, new StoryFlowIKTargetPose(array[0], array2[0]), new StoryFlowIKTargetPose(array[1], array2[1]), new StoryFlowIKTargetPose(array[2], array2[2]), new StoryFlowIKTargetPose(array[3], array2[3]), new StoryFlowIKTargetPose(array[ExprUtility.Add((2018297415), (-2018297411))], array2[4]), storyFlowFullBodyIKClipParams.pelvisBonePath, storyFlowFullBodyIKClipParams.leftHandBonePath, storyFlowFullBodyIKClipParams.rightHandBonePath, storyFlowFullBodyIKClipParams.leftFootBonePath, storyFlowFullBodyIKClipParams.rightFootBonePath, new StoryFlowIKTargetPose(array[5], array2[5]), new StoryFlowIKTargetPose(array[6], array2[6]), new StoryFlowIKTargetPose(array[7], array2[7]), new StoryFlowIKTargetPose(array[8], array2[8]), new StoryFlowIKTargetPose(array[9], array2[9]));
					}
					IL_00ae:
					num = 0;
					break;
					IL_0096:
					num = 5;
					break;
				}
			}
		}
	}
}
