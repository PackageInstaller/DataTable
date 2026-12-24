namespace Slate.ActionClips
{
	[Name("StoryFlow 眨眼Clip")]
	[Description("配置区间内的眨眼节奏（频率、速度、半眨比例）。")]
	[Category("StoryFlow 序列器")]
	[Attachable(new System.Type[] { typeof(StoryFlowProceduralEyesTrack) })]
	public class StoryFlowBlinkClip : StoryFlowActorActionClipBase, IStoryFlowPolymorphicActorActionClip<StoryFlowBlinkClipParams>
	{
		public StoryFlowActorPolymorphicConfig<StoryFlowBlinkClipParams> config = new StoryFlowActorPolymorphicConfig<StoryFlowBlinkClipParams>();

		public StoryFlowActorPolymorphicConfig<StoryFlowBlinkClipParams> polymorphicConfig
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

		internal void SubmitBlinkState(StoryFlowProceduralEyesTrack track, StoryFlowCharacterRuntimeComponent runtime, StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, bool muted)
		{
			int num = 4;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent3 = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId2 = default;
			float num3 = default;
			float num5 = default;
			StoryFlowBlinkParams blinkParams = default;
			StoryFlowClipIdentity clipKey = default;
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
				case 3:
					storyFlowCharacterRuntimeComponent2 = storyFlowCharacterRuntimeComponent3;
					storyFlowFrameSourceId = storyFlowFrameSourceId2;
					num2 = num3;
					num4 = num5;
					text = ((Slate.IDirectable)(((CutsceneTrack)(track)).parent)).name;
					goto IL_0111;
				case 1:
				{
					StoryFlowBlinkClipParams storyFlowBlinkClipParams = ((IStoryFlowPolymorphicActorActionClip<StoryFlowBlinkClipParams>)(this)).GetCfg();
					blinkParams = new StoryFlowBlinkParams(storyFlowBlinkClipParams.blinkFrequency, storyFlowBlinkClipParams.blinkFrequencyRandomStrength, storyFlowBlinkClipParams.blinkSpeed, storyFlowBlinkClipParams.blinkSpeedRandomStrength, storyFlowBlinkClipParams.closeDuration, storyFlowBlinkClipParams.closeDurationRandomStrength);
					clipKey = StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((CutsceneTrack)(track)).root), (Slate.IDirectable)(((CutsceneTrack)(track)).parent), (Slate.IDirectable)(this));
					if (((CutsceneTrack)(track)).parent == null)
					{
						num5 = previousTime;
						num3 = rootTime;
						storyFlowFrameSourceId2 = sourceId;
						storyFlowCharacterRuntimeComponent3 = runtime;
						num = 2;
					}
					else
					{
						num5 = previousTime;
						num3 = rootTime;
						storyFlowFrameSourceId2 = sourceId;
						storyFlowCharacterRuntimeComponent3 = runtime;
						num = 3;
					}
					break;
				}
				default:
					if (!(UnityEngine.Object)(runtime) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 2:
					storyFlowCharacterRuntimeComponent2 = storyFlowCharacterRuntimeComponent3;
					storyFlowFrameSourceId = storyFlowFrameSourceId2;
					num2 = num3;
					num4 = num5;
					text = "Blink";
					goto IL_0111;
				case 0:
					{
						((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitBlink((new StoryFlowBlinkSubmission(sourceId2, rootTime2, previousRootTime, (string)displayName, clipKey, blinkParams, muted, (byte)(0) != 0)), (track));
						return;
					}
					IL_0111:
					displayName = text;
					previousRootTime = num4;
					rootTime2 = num2;
					sourceId2 = storyFlowFrameSourceId;
					storyFlowCharacterRuntimeComponent = storyFlowCharacterRuntimeComponent2;
					num = 0;
					break;
				}
			}
		}

		Transform IStoryFlowPolymorphicActorActionClip<StoryFlowBlinkClipParams>.get_transform()
		{
			return ((UnityEngine.Component)(this)).transform;
		}
	}
}
