namespace Slate.ActionClips
{
	[Name("StoryFlow 程序化眨眼Clip")]
	[Description("区间内启用程序化眨眼：动作 / 眉眼表情 / 看向切换与快速转头时眨眼。")]
	[Category("StoryFlow 序列器")]
	[Attachable(new System.Type[] { typeof(StoryFlowProceduralBlinkTrack) })]
	public class StoryFlowProceduralBlinkClip : StoryFlowActorActionClipBase, IStoryFlowPolymorphicActorActionClip<StoryFlowProceduralBlinkClipParams>
	{
		public StoryFlowActorPolymorphicConfig<StoryFlowProceduralBlinkClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowProceduralBlinkClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowProceduralBlinkClipParams> polymorphicConfig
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

		public override string info => "程序化眨眼";

		public override bool isValid => (UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null);

		internal void SubmitProceduralBlinkState(StoryFlowProceduralBlinkTrack track, StoryFlowCharacterRuntimeComponent runtime, StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, bool muted)
		{
			int num = 3;
			StoryFlowProceduralBlinkSwitches switches = default;
			float num5 = default;
			float num3 = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId2 = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent3 = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			StoryFlowFrameSourceId sourceId2 = default;
			float rootTime2 = default;
			float previousRootTime = default;
			object displayName = default;
			while (true)
			{
				StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent2;
				StoryFlowFrameSourceId storyFlowFrameSourceId;
				float num2;
				float num4;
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
				case 0:
				{
					StoryFlowProceduralBlinkClipParams storyFlowProceduralBlinkClipParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowProceduralBlinkClipParams>)(this)).GetCfg();
					switches = new StoryFlowProceduralBlinkSwitches(storyFlowProceduralBlinkClipParams.blinkOnBodySwitch, storyFlowProceduralBlinkClipParams.blinkOnFaceUpperSwitch, storyFlowProceduralBlinkClipParams.blinkOnLookAtTargetSwitch, storyFlowProceduralBlinkClipParams.blinkOnFastHeadRotate);
					if (((CutsceneTrack)(track)).parent == null)
					{
						num5 = previousTime;
						num3 = rootTime;
						storyFlowFrameSourceId2 = sourceId;
						storyFlowCharacterRuntimeComponent3 = runtime;
						num = 1;
					}
					else
					{
						num5 = previousTime;
						num3 = rootTime;
						storyFlowFrameSourceId2 = sourceId;
						storyFlowCharacterRuntimeComponent3 = runtime;
						num = 4;
					}
					break;
				}
				case 4:
					storyFlowCharacterRuntimeComponent2 = storyFlowCharacterRuntimeComponent3;
					storyFlowFrameSourceId = storyFlowFrameSourceId2;
					num2 = num3;
					num4 = num5;
					text = ((Slate.IDirectable)(((CutsceneTrack)(track)).parent)).name;
					goto IL_00d3;
				case 1:
					storyFlowCharacterRuntimeComponent2 = storyFlowCharacterRuntimeComponent3;
					storyFlowFrameSourceId = storyFlowFrameSourceId2;
					num2 = num3;
					num4 = num5;
					text = "ProceduralBlink";
					goto IL_00d3;
				case 2:
					{
						((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitProceduralBlink((new StoryFlowProceduralBlinkSubmission(sourceId2, rootTime2, previousRootTime, (string)displayName, StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((CutsceneTrack)(track)).root), (Slate.IDirectable)(((CutsceneTrack)(track)).parent), (Slate.IDirectable)(this)), switches, muted, (byte)(0) != 0)), (track));
						return;
					}
					IL_00d3:
					displayName = text;
					previousRootTime = num4;
					rootTime2 = num2;
					sourceId2 = storyFlowFrameSourceId;
					storyFlowCharacterRuntimeComponent = storyFlowCharacterRuntimeComponent2;
					num = 2;
					break;
				}
			}
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowProceduralBlinkClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
