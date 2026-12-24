namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 手部IK修正轨道")]
	[Description("StoryFlow 手部IK修正轨道：碰撞球防穿 / 偏移骨骼。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/旧版 IK")]
	public sealed class StoryFlowHandCorrectionTrack : StoryFlowIKTrackBase<StoryFlowHandCorrectionClip>
	{
		public override string trackDisplayName => "StoryFlow 手部IK修正轨道";

		public override string info => "手部IK修正";

		protected override StoryFlowIKLayerKind layerKind => (StoryFlowIKLayerKind)ExprUtility.Xor((-2097817526), (-2097817525));

		protected override bool OnInitializeTrack()
		{
			return ((CutsceneTrack)(this)).root != null;
		}

		protected unsafe override StoryFlowIKSubmission CreateNoCoverageSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, string displayName, StoryFlowClipIdentity clipKey, StoryFlowTransitionMode transitionMode, float transitionDuration)
		{
			float num = 1913848805;
			StoryFlowHandCorrectionParams storyFlowHandCorrectionParams = default;
			return StoryFlowIKSubmission.CreateHandCorrection((sourceId), (rootTime), (previousTime), (string)(displayName), (clipKey), (num), in *(StoryFlowHandCorrectionParams*)((UIntPtr)(&storyFlowHandCorrectionParams)), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(null));
		}

		protected unsafe override StoryFlowIKSubmission BlendSubmission(List<ClipSample> samples, StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, string displayName, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			int num = 5;
			int num15 = default;
			float num14 = default;
			int num16 = default;
			StoryFlowHandIKControlType storyFlowHandIKControlType = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId5 = default;
			float num25 = default;
			float num24 = default;
			object obj7 = default;
			StoryFlowClipIdentity storyFlowClipIdentity6 = default;
			float num23 = default;
			StoryFlowHandCorrectionClip storyFlowHandCorrectionClip3 = default;
			object obj6 = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId3 = default;
			float num19 = default;
			float num18 = default;
			object obj3 = default;
			StoryFlowClipIdentity storyFlowClipIdentity4 = default;
			float num17 = default;
			StoryFlowHandCorrectionClip storyFlowHandCorrectionClip = default;
			int index = default;
			Vector3 vector = default;
			float num9 = default;
			Vector3 vector2 = default;
			float num10 = default;
			Vector3 vector3 = default;
			float num11 = default;
			Vector3 vector4 = default;
			float num12 = default;
			Vector3 vector5 = default;
			float num13 = default;
			float num8 = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId7 = default;
			float num30 = default;
			float num29 = default;
			object obj9 = default;
			StoryFlowClipIdentity storyFlowClipIdentity9 = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId2 = default;
			float num3 = default;
			float num5 = default;
			object obj2 = default;
			StoryFlowClipIdentity storyFlowClipIdentity2 = default;
			float num7 = default;
			while (true)
			{
				StoryFlowHandCorrectionParams storyFlowHandCorrectionParams;
				StoryFlowFrameSourceId storyFlowFrameSourceId4;
				float num20;
				float num21;
				object obj4;
				StoryFlowClipIdentity storyFlowClipIdentity5;
				float num22;
				StoryFlowHandCorrectionClip storyFlowHandCorrectionClip2;
				object obj5;
				StoryFlowFrameSourceId storyFlowFrameSourceId8;
				float num31;
				float num32;
				object obj10;
				StoryFlowClipIdentity storyFlowClipIdentity10;
				float num33;
				switch (num)
				{
				case 14:
					if (samples[num15].weight > num14)
					{
						num = 6;
						break;
					}
					goto IL_010f;
				case 15:
					if (((StoryFlowHandCorrectionClip)(samples[num16].clip)).controlType == storyFlowHandIKControlType)
					{
						num = 2;
						break;
					}
					goto IL_01b2;
				case 18:
				{
					StoryFlowFrameSourceId storyFlowFrameSourceId6 = storyFlowFrameSourceId5;
					float num26 = num25;
					float num27 = num24;
					object obj8 = obj7;
					StoryFlowClipIdentity storyFlowClipIdentity7 = storyFlowClipIdentity6;
					float num28 = num23;
					storyFlowHandCorrectionParams = ((StoryFlowHandCorrectionClip)(storyFlowHandCorrectionClip3)).BuildHandCorrectionParams((GameObject)(obj6));
					return StoryFlowIKSubmission.CreateHandCorrection((storyFlowFrameSourceId6), (num26), (num27), (string)(obj8), (storyFlowClipIdentity7), (num28), in *(StoryFlowHandCorrectionParams*)((UIntPtr)(&storyFlowHandCorrectionParams)), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(transitionCurve));
				}
				case 19:
					num = ((num15 >= samples.Count) ? 13 : 14);
					break;
				case 11:
					storyFlowFrameSourceId4 = storyFlowFrameSourceId3;
					num20 = num19;
					num21 = num18;
					obj4 = obj3;
					storyFlowClipIdentity5 = storyFlowClipIdentity4;
					num22 = num17;
					storyFlowHandCorrectionClip2 = storyFlowHandCorrectionClip;
					obj5 = ((GameObject)(((CutsceneTrack)(this)).actor)).gameObject;
					goto IL_052b;
				case 17:
					storyFlowHandIKControlType = ((StoryFlowHandCorrectionClip)(samples[index].clip)).controlType;
					vector = Vector3.zero;
					num9 = 1913848805;
					vector2 = Vector3.zero;
					num10 = 1913848805;
					vector3 = Vector3.zero;
					num11 = 1913848805;
					vector4 = Vector3.zero;
					num12 = 1913848805;
					vector5 = Vector3.zero;
					num13 = 1913848805;
					num8 = 1913848805;
					num16 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03be;
				case 6:
					num14 = samples[num15].weight;
					index = num15;
					goto IL_010f;
				case 12:
					storyFlowFrameSourceId8 = storyFlowFrameSourceId7;
					num31 = num30;
					num32 = num29;
					obj10 = obj9;
					storyFlowClipIdentity10 = storyFlowClipIdentity9;
					num33 = 1913848805;
					goto IL_0573;
				case 10:
					storyFlowFrameSourceId8 = storyFlowFrameSourceId7;
					num31 = num30;
					num32 = num29;
					obj10 = obj9;
					storyFlowClipIdentity10 = storyFlowClipIdentity9;
					num33 = num14;
					goto IL_0573;
				case 9:
				{
					StoryFlowClipIdentity storyFlowClipIdentity8 = ((StoryFlowIKTrackBase<StoryFlowHandCorrectionClip>)(this)).GetDominantClipKey((List<StoryFlowIKTrackBase<StoryFlowHandCorrectionClip>.ClipSample>)(samples));
					if (!(num14 <= 1913848805))
					{
						storyFlowClipIdentity9 = storyFlowClipIdentity8;
						obj9 = displayName;
						num29 = previousTime;
						num30 = rootTime;
						storyFlowFrameSourceId7 = sourceId;
						num = 10;
					}
					else
					{
						storyFlowClipIdentity9 = storyFlowClipIdentity8;
						obj9 = displayName;
						num29 = previousTime;
						num30 = rootTime;
						storyFlowFrameSourceId7 = sourceId;
						num = 12;
					}
					break;
				}
				case 2:
				{
					float weight2 = samples[num16].weight;
					StoryFlowHandCorrectionClipParams storyFlowHandCorrectionClipParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowHandCorrectionClipParams>)(samples[num16].clip)).GetCfg();
					num8 += weight2;
					vector = (vector) + ((weight2) * (storyFlowHandCorrectionClipParams.breastCenterOffset));
					num9 = ExprUtility.Add((num9), (ExprUtility.Multiply((weight2), (storyFlowHandCorrectionClipParams.breastRadius))));
					vector2 = (vector2) + ((weight2) * (storyFlowHandCorrectionClipParams.waistCenterOffset));
					num10 = ExprUtility.Add((num10), (ExprUtility.Multiply((weight2), (storyFlowHandCorrectionClipParams.waistRadius))));
					vector3 = (vector3) + ((weight2) * (storyFlowHandCorrectionClipParams.skirtCenterOffset));
					num11 += ExprUtility.Multiply((weight2), (storyFlowHandCorrectionClipParams.skirtRadius));
					vector4 = (vector4) + ((weight2) * (storyFlowHandCorrectionClipParams.leftHandOffset));
					num12 += weight2 * storyFlowHandCorrectionClipParams.leftElbowTarget;
					vector5 = (vector5) + ((weight2) * (storyFlowHandCorrectionClipParams.rightHandOffset));
					num13 += ExprUtility.Multiply((weight2), (storyFlowHandCorrectionClipParams.rightElbowTarget));
					goto IL_01b2;
				}
				case 0:
					if (num8 <= 1913848805)
					{
						num8 = 1908845755;
					}
					num = 9;
					break;
				case 7:
					num16 += 1;
					goto IL_03be;
				case 4:
					storyFlowFrameSourceId4 = storyFlowFrameSourceId3;
					num20 = num19;
					num21 = num18;
					obj4 = obj3;
					storyFlowClipIdentity5 = storyFlowClipIdentity4;
					num22 = num17;
					storyFlowHandCorrectionClip2 = storyFlowHandCorrectionClip;
					obj5 = null;
					goto IL_052b;
				case 3:
					num15 += 1;
					goto IL_03dc;
				case 8:
					num = ((num16 < samples.Count) ? 15 : 0);
					break;
				case 16:
				{
					StoryFlowClipIdentity storyFlowClipIdentity3 = ((StoryFlowIKTrackBase<StoryFlowHandCorrectionClip>)(this)).GetDominantClipKey((List<StoryFlowIKTrackBase<StoryFlowHandCorrectionClip>.ClipSample>)(samples));
					float weight = samples[0].weight;
					StoryFlowHandCorrectionClip clip = samples[0].clip;
					if (!(UnityEngine.Object)(((CutsceneTrack)(this)).actor) != (UnityEngine.Object)(null))
					{
						storyFlowHandCorrectionClip = clip;
						num17 = weight;
						storyFlowClipIdentity4 = storyFlowClipIdentity3;
						obj3 = displayName;
						num18 = previousTime;
						num19 = rootTime;
						storyFlowFrameSourceId3 = sourceId;
						num = 4;
					}
					else
					{
						storyFlowHandCorrectionClip = clip;
						num17 = weight;
						storyFlowClipIdentity4 = storyFlowClipIdentity3;
						obj3 = displayName;
						num18 = previousTime;
						num19 = rootTime;
						storyFlowFrameSourceId3 = sourceId;
						num = 11;
					}
					break;
				}
				case 13:
					num = ((samples.Count != (1)) ? 17 : 16);
					break;
				default:
					index = 0;
					num14 = -1069793968;
					num15 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03dc;
				case 1:
					{
						StoryFlowFrameSourceId storyFlowFrameSourceId = storyFlowFrameSourceId2;
						float num2 = num3;
						float num4 = num5;
						object obj = obj2;
						StoryFlowClipIdentity storyFlowClipIdentity = storyFlowClipIdentity2;
						float num6 = num7;
						storyFlowHandCorrectionParams = new StoryFlowHandCorrectionParams(storyFlowHandIKControlType, (vector) / (num8), ExprUtility.Divide((num9), (num8)), (vector2) / (num8), num10 / num8, (vector3) / (num8), ExprUtility.Divide((num11), (num8)), (vector4) / (num8), ExprUtility.Divide((num12), (num8)), (vector5) / (num8), ExprUtility.Divide((num13), (num8)));
						return StoryFlowIKSubmission.CreateHandCorrection((storyFlowFrameSourceId), (num2), (num4), (string)(obj), (storyFlowClipIdentity), (num6), in *(StoryFlowHandCorrectionParams*)((UIntPtr)(&storyFlowHandCorrectionParams)), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(transitionCurve));
					}
					IL_03be:
					num = 8;
					break;
					IL_052b:
					obj6 = obj5;
					storyFlowHandCorrectionClip3 = storyFlowHandCorrectionClip2;
					num23 = num22;
					storyFlowClipIdentity6 = storyFlowClipIdentity5;
					obj7 = obj4;
					num24 = num21;
					num25 = num20;
					storyFlowFrameSourceId5 = storyFlowFrameSourceId4;
					num = 18;
					break;
					IL_01b2:
					num = 7;
					break;
					IL_03dc:
					num = 19;
					break;
					IL_010f:
					num = 3;
					break;
					IL_0573:
					num7 = num33;
					storyFlowClipIdentity2 = storyFlowClipIdentity10;
					obj2 = obj10;
					num5 = num32;
					num3 = num31;
					storyFlowFrameSourceId2 = storyFlowFrameSourceId8;
					num = 1;
					break;
				}
			}
		}
	}
}
