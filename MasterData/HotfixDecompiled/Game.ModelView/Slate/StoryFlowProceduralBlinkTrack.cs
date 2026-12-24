namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 程序化眨眼轨道")]
	[Description("StoryFlow 程序化眨眼轨道：Clip 覆盖区间内启用事件眨眼与低头半闭眼。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/程序化层")]
	public sealed class StoryFlowProceduralBlinkTrack : StoryFlowSequencerTrackBase
	{
		private readonly List<StoryFlowProceduralBlinkClip> _orderedClips = new List<StoryFlowProceduralBlinkClip>();

		public override string info => "程序化眨眼 Clip";

		public override string trackDisplayName => "StoryFlow 程序化眨眼轨道";

		protected override bool releaseOwnerFullyOnExit => (byte)(0) != 0;

		protected override bool earlyOutWhenNoClipCoverage => (byte)(0) != 0;

		protected override void OnReleaseTrackOwner(bool fullRelease)
		{
			((StoryFlowSequencerTrackBase)(this)).ReleaseCharacterRuntimeOwnerAndBuffers(((fullRelease ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void ClearTrackFrameBuffers()
		{
			_orderedClips.Clear();
		}

		protected override void OnEvaluateTrack(float rootTime, float previousTime)
		{
			int num = 3;
			bool flag = default;
			StoryFlowProceduralBlinkClip storyFlowProceduralBlinkClip = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId = default;
			bool flag2 = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					flag = (byte)(1) != 0;
					((StoryFlowProceduralBlinkClip)(storyFlowProceduralBlinkClip)).SubmitProceduralBlinkState((StoryFlowProceduralBlinkTrack)(this), (StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent), (storyFlowFrameSourceId), (rootTime), (previousTime), ((flag2 ? ((byte)1) : ((byte)0))) != 0);
					goto IL_01f5;
				case 8:
					if (!(rootTime >= ((Slate.ActionClip)(storyFlowProceduralBlinkClip)).endTime))
					{
						if (!flag)
						{
							num = 0;
							break;
						}
						goto IL_019a;
					}
					goto IL_01f5;
				case 2:
					storyFlowCharacterRuntimeComponent2 = ((StoryFlowSequencerTrackBase)(this)).GetExistingCharacterRuntime();
					if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent2) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 6:
					((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent2)).SubmitProceduralBlink((StoryFlowProceduralBlinkSubmission.CreateNone((storyFlowFrameSourceId), (rootTime), (previousTime), (string)(((CutsceneTrack)(this)).name), ((flag2 ? ((byte)1) : ((byte)0))) != 0)), (this));
					return;
				case 7:
					storyFlowProceduralBlinkClip = _orderedClips[num2];
					if (!(rootTime < ((Slate.ActionClip)(storyFlowProceduralBlinkClip)).startTime))
					{
						num = 8;
						break;
					}
					goto IL_01f5;
				default:
					flag2 = StoryFlowTransitionIntentCenter.ResolveGuiInteractionKind() == (StoryFlowTimelineGuiInteractionKind)2;
					storyFlowFrameSourceId = ((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((0));
					((StoryFlowSequencerTrackBase)(this)).CollectOrderedClips<StoryFlowProceduralBlinkClip>((List<StoryFlowProceduralBlinkClip>)(_orderedClips), (Func<StoryFlowProceduralBlinkClip, bool>)(null));
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					storyFlowCharacterRuntimeComponent = null;
					num2 = 0;
					goto IL_00a6;
				case 4:
					if (num2 >= _orderedClips.Count)
					{
						if (flag)
						{
							return;
						}
						num = 2;
					}
					else
					{
						num = 7;
					}
					break;
				case 0:
					storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetOrAddCharacterRuntime();
					goto IL_019a;
				case 1:
					{
						num2 = ExprUtility.Add((num2), (1));
						goto IL_00a6;
					}
					IL_019a:
					num = 5;
					break;
					IL_00a6:
					num = 4;
					break;
					IL_01f5:
					num = 1;
					break;
				}
			}
		}
	}
}
