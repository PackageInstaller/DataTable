namespace Slate.ActionClips
{
	[Name("StoryFlow 闭眼Clip")]
	[Description("持续闭眼主张：完全闭眼 / 半闭眼 / 自定义闭眼资产（固定姿态帧）。")]
	[Category("StoryFlow 序列器")]
	[Attachable(new System.Type[] { typeof(StoryFlowProceduralEyesTrack) })]
	public class StoryFlowCloseClip : StoryFlowActorActionClipBase, IStoryFlowPolymorphicActorActionClip<StoryFlowCloseClipParams>
	{
		public StoryFlowActorPolymorphicConfig<StoryFlowCloseClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowCloseClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowCloseClipParams> polymorphicConfig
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

		protected override bool supportsExplicitFadeRegion => (byte)(1) != 0;

		public override bool isValid
		{
			get
			{
				int num = 1;
				StoryFlowCloseClipParams storyFlowCloseClipParams = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						storyFlowCloseClipParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowCloseClipParams>)(this)).GetCfg();
						num = ((storyFlowCloseClipParams.closeKind == (StoryFlowCloseKind)2) ? 2 : 3);
						break;
					default:
						num = ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null) ? 4 : 0);
						break;
					case 2:
						return (UnityEngine.Object)(storyFlowCloseClipParams.customClip) != (UnityEngine.Object)(null);
					case 4:
						return (byte)(0) != 0;
					case 3:
						return (byte)(1) != 0;
					}
				}
			}
		}

		protected override void OnCreate()
		{
						goto __obf_state_674_default;
			__obf_state_674_1:
				fadeOutTime = -1530698754;
				return;
			__obf_state_674_default:
				((Slate.ActionClip)(this)).OnCreate();
				if (fadeInTime <= 1913848805)
				{
					goto __obf_state_674_3;
				}
				goto IL_0079;
			__obf_state_674_0:
				if (fadeOutTime <= 1913848805)
				{
					goto __obf_state_674_1;
				}
				return;
			__obf_state_674_3:
				{
					fadeInTime = -950000248;
					goto IL_0079;
				}
			IL_0079:
				goto __obf_state_674_0;


		}

		internal void SubmitCloseState(StoryFlowProceduralEyesTrack track, StoryFlowCharacterRuntimeComponent runtime, StoryFlowFrameSourceId sourceId, float rootTime, bool muted)
		{
			int num = 3;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent2 = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId = default;
			float num4 = default;
			float num3 = default;
			StoryFlowCloseClipParams storyFlowCloseClipParams = default;
			float weight = default;
			StoryFlowClipIdentity clipKey = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			StoryFlowFrameSourceId sourceId2 = default;
			float rootTime2 = default;
			float previousRootTime = default;
			object displayName = default;
			while (true)
			{
				StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent3;
				StoryFlowFrameSourceId storyFlowFrameSourceId2;
				float num6;
				float num5;
				string text;
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(runtime) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 2:
					storyFlowCharacterRuntimeComponent3 = storyFlowCharacterRuntimeComponent2;
					storyFlowFrameSourceId2 = storyFlowFrameSourceId;
					num6 = num4;
					num5 = num3;
					text = ((Slate.IDirectable)(((CutsceneTrack)(track)).parent)).name;
					goto IL_011c;
				case 1:
					storyFlowCharacterRuntimeComponent3 = storyFlowCharacterRuntimeComponent2;
					storyFlowFrameSourceId2 = storyFlowFrameSourceId;
					num6 = num4;
					num5 = num3;
					text = "Close";
					goto IL_011c;
				case 0:
				{
					storyFlowCloseClipParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowCloseClipParams>)(this)).GetCfg();
					float num2 = Mathf.Clamp((rootTime - ((Slate.ActionClip)(this)).startTime), (1913848805), (((Slate.ActionClip)(this)).length));
					weight = ((StoryFlowActorActionClipBase)(this)).EvaluateFadeWeight((num2));
					clipKey = StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((CutsceneTrack)(track)).root), (Slate.IDirectable)(((CutsceneTrack)(track)).parent), (Slate.IDirectable)(this));
					if (((CutsceneTrack)(track)).parent == null)
					{
						num3 = rootTime;
						num4 = rootTime;
						storyFlowFrameSourceId = sourceId;
						storyFlowCharacterRuntimeComponent2 = runtime;
						num = 1;
					}
					else
					{
						num3 = rootTime;
						num4 = rootTime;
						storyFlowFrameSourceId = sourceId;
						storyFlowCharacterRuntimeComponent2 = runtime;
						num = 2;
					}
					break;
				}
				case 4:
					{
						((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitClose((new StoryFlowCloseSubmission(sourceId2, rootTime2, previousRootTime, (string)displayName, clipKey, storyFlowCloseClipParams.closeKind, storyFlowCloseClipParams.customClip, storyFlowCloseClipParams.customFrameTime, storyFlowCloseClipParams.halfCloseDegree, fadeInTime, fadeOutTime, weight, muted, (byte)(0) != 0)), (track));
						return;
					}
					IL_011c:
					displayName = text;
					previousRootTime = num5;
					rootTime2 = num6;
					sourceId2 = storyFlowFrameSourceId2;
					storyFlowCharacterRuntimeComponent = storyFlowCharacterRuntimeComponent3;
					num = 4;
					break;
				}
			}
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowCloseClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
