namespace Slate.ActionClips
{
	[Name("StoryFlow 看向Clip")]
	[Description("配置角色看向目标（相机/角色身体/场景物体）和看向参数。")]
	[Category("StoryFlow 序列器")]
	[Attachable(new System.Type[] { typeof(StoryFlowLookAtTrack) })]
	public class StoryFlowLookAtClip : StoryFlowActorActionClipBase, IStoryFlowPolymorphicActorActionClip<StoryFlowLookAtClipParams>
	{
		[SerializeField]
		private List<float> correctionPoints = new List<float>();

		public StoryFlowActorPolymorphicConfig<StoryFlowLookAtClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowLookAtClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowLookAtClipParams> polymorphicConfig
		{
			get
			{
				return config;
			}
			set
			{
				config = value;
			}
		}

		public override bool isValid => (UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null);

		internal void SubmitLookAtState(StoryFlowCharacterRuntimeComponent runtime, object owner, StoryFlowFrameSourceId sourceId, float rootTime, float previousTime)
		{
			int num = 4;
			ref StoryFlowLookAtSubmission reference2 = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId = default;
			float num3 = default;
			float num2 = default;
			StoryFlowLookAtClipParams storyFlowLookAtClipParams = default;
			StoryFlowLookAtParams lookAtParams = default;
			StoryFlowClipIdentity clipKey = default;
			StoryFlowLookAtSubmission storyFlowLookAtSubmission = default;
			ref StoryFlowLookAtSubmission reference = default;
			StoryFlowFrameSourceId sourceId2 = default;
			float rootTime2 = default;
			float previousRootTime = default;
			object displayName = default;
			while (true)
			{
				ref StoryFlowLookAtSubmission reference3;
				StoryFlowFrameSourceId storyFlowFrameSourceId2;
				float num5;
				float num4;
				string text;
				switch (num)
				{
				case 2:
					reference3 = ref reference2;
					storyFlowFrameSourceId2 = storyFlowFrameSourceId;
					num5 = num3;
					num4 = num2;
					text = "LookAt";
					goto IL_0141;
				default:
					if ((UnityEngine.Object)(runtime) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 1:
					reference3 = ref reference2;
					storyFlowFrameSourceId2 = storyFlowFrameSourceId;
					num5 = num3;
					num4 = num2;
					text = ((Slate.IDirectable)(((Slate.ActionClip)(this)).parent)).name;
					goto IL_0141;
				case 3:
					storyFlowLookAtClipParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowLookAtClipParams>)(this)).GetCfg();
					lookAtParams = new StoryFlowLookAtParams(storyFlowLookAtClipParams.bodyLookAtStrength, storyFlowLookAtClipParams.bodyStopLookingAbove, storyFlowLookAtClipParams.eyesLookAtStrength, storyFlowLookAtClipParams.eyesRotationSpeed, storyFlowLookAtClipParams.eyesStopLookingAbove, storyFlowLookAtClipParams.eyesRandomMoveAmount, storyFlowLookAtClipParams.eyesRandomMoveSpeed, storyFlowLookAtClipParams.eyesRandomMoveType, storyFlowLookAtClipParams.compensationWeight, storyFlowLookAtClipParams.compensationWeightBlendTime, storyFlowLookAtClipParams.bodyRotateDuration, ((StoryFlowLookAtClipParams)(storyFlowLookAtClipParams)).BuildReferencePoseFollowParams());
					clipKey = StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((Slate.ActionClip)(this)).root), (Slate.IDirectable)(((Slate.ActionClip)(this)).parent), (Slate.IDirectable)(this));
					if (((Slate.ActionClip)(this)).parent == null)
					{
						num2 = previousTime;
						num3 = rootTime;
						storyFlowFrameSourceId = sourceId;
						reference2 = ref storyFlowLookAtSubmission;
						num = 2;
					}
					else
					{
						num2 = previousTime;
						num3 = rootTime;
						storyFlowFrameSourceId = sourceId;
						reference2 = ref storyFlowLookAtSubmission;
						num = 1;
					}
					break;
				case 0:
					{
						reference = new StoryFlowLookAtSubmission(sourceId2, rootTime2, previousRootTime, (string)displayName, clipKey, storyFlowLookAtClipParams.targetKind, storyFlowLookAtClipParams.bodyTarget, storyFlowLookAtClipParams.targetSlotId, storyFlowLookAtClipParams.targetTag, null, (byte)(0) != 0, lookAtParams, (byte)(0) != 0, ((StoryFlowLookAtClip)(this)).CrossedCorrectionPoint((rootTime), (previousTime)));
						((StoryFlowCharacterRuntimeComponent)(runtime)).SubmitLookAt((storyFlowLookAtSubmission), (owner));
						return;
					}
					IL_0141:
					displayName = text;
					previousRootTime = num4;
					rootTime2 = num5;
					sourceId2 = storyFlowFrameSourceId2;
					reference = ref reference3;
					num = 0;
					break;
				}
			}
		}

		private bool CrossedCorrectionPoint(float rootTime, float previousTime)
		{
			int num = 4;
			float num7 = default;
			float num6 = default;
			int num2 = default;
			float num3 = default;
			float num4 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (correctionPoints.Count == 0)
					{
						goto IL_00af;
					}
					num = 1;
					break;
				case 0:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					return (byte)(0) != 0;
				default:
					if (correctionPoints != null)
					{
						num = 7;
						break;
					}
					goto IL_00af;
				case 10:
					if (num7 <= num6)
					{
						num = 6;
						break;
					}
					goto IL_017a;
				case 3:
					num7 = correctionPoints[num2];
					if (num7 > num3)
					{
						num = 10;
						break;
					}
					goto IL_017a;
				case 2:
					num2 += 1;
					goto IL_0064;
				case 1:
					num4 = ExprUtility.Subtract((rootTime), (((Slate.ActionClip)(this)).startTime));
					num5 = ExprUtility.Subtract((previousTime), (((Slate.ActionClip)(this)).startTime));
					num = (Mathf.Approximately((num4), (num5)) ? 0 : 8);
					break;
				case 8:
					num3 = Mathf.Min((num4), (num5));
					num6 = Mathf.Max((num4), (num5));
					num2 = 0;
					goto IL_0064;
				case 9:
					num = ((num2 < correctionPoints.Count) ? 3 : 11);
					break;
				case 11:
					{
						return (byte)(0) != 0;
					}
					IL_00af:
					num = 5;
					break;
					IL_0064:
					num = 9;
					break;
					IL_017a:
					num = 2;
					break;
				}
			}
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowLookAtClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
