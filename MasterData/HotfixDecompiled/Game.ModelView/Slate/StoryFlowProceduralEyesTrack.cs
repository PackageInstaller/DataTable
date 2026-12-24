namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 眨眼闭眼轨道")]
	[Description("StoryFlow 眨眼闭眼轨道：眨眼节奏 Clip 与闭眼主张 Clip 共轨（两类提交独立，语义不变）。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/程序化层")]
	public sealed class StoryFlowProceduralEyesTrack : StoryFlowSequencerTrackBase
	{
		private delegate void ClipSubmitter<in TClip>(TClip clip, StoryFlowCharacterRuntimeComponent runtime, StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, bool muted);

		private readonly List<StoryFlowBlinkClip> _orderedBlinkClips = new List<StoryFlowBlinkClip>();

		private readonly List<StoryFlowCloseClip> _orderedCloseClips = new List<StoryFlowCloseClip>();

		private readonly ClipSubmitter<StoryFlowBlinkClip> _submitBlink;

		private readonly ClipSubmitter<StoryFlowCloseClip> _submitClose;

		public override string info => "眨眼 / 闭眼 Clip";

		public override string trackDisplayName => "StoryFlow 眨眼闭眼轨道";

		protected override bool releaseOwnerFullyOnExit => (byte)(0) != 0;

		protected override bool earlyOutWhenNoClipCoverage => (byte)(0) != 0;

		private StoryFlowProceduralEyesTrack()
		{
			_submitBlink = SubmitBlinkClip;
			_submitClose = SubmitCloseClip;
		}

		protected override bool OnInitializeTrack()
		{
			return ((CutsceneTrack)(this)).root != null;
		}

		protected override void OnReleaseTrackOwner(bool fullRelease)
		{
			((StoryFlowSequencerTrackBase)(this)).ReleaseCharacterRuntimeOwnerAndBuffers(((fullRelease ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void ClearTrackFrameBuffers()
		{
			_orderedBlinkClips.Clear();
			_orderedCloseClips.Clear();
		}

		protected override void OnEvaluateTrack(float rootTime, float previousTime)
		{
			int num = 3;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId = default;
			bool flag2 = default;
			StoryFlowFrameSourceId storyFlowFrameSourceId2 = default;
			bool flag = default;
			bool flag3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitClose((StoryFlowCloseSubmission.CreateNone((storyFlowFrameSourceId), (rootTime), (previousTime), (string)(((CutsceneTrack)(this)).name), ((flag2 ? ((byte)1) : ((byte)0))) != 0)), (this));
					return;
				case 0:
					((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitBlink((StoryFlowBlinkSubmission.CreateNone((storyFlowFrameSourceId2), (rootTime), (previousTime), (string)(((CutsceneTrack)(this)).name), ((flag2 ? ((byte)1) : ((byte)0))) != 0)), (this));
					goto IL_00e9;
				case 1:
					{
						storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetExistingCharacterRuntime();
						if (!(UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
						{
							if (!flag)
							{
								num = 0;
								continue;
							}
							goto IL_00e9;
						}
						return;
					}
					IL_00e9:
					if (!flag3)
					{
						num = 2;
						continue;
					}
					return;
				}
				flag2 = StoryFlowTransitionIntentCenter.ResolveGuiInteractionKind() == (StoryFlowTimelineGuiInteractionKind)2;
				storyFlowFrameSourceId2 = ((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((ExprUtility.Multiply((-1691519837), (0))));
				storyFlowFrameSourceId = ((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((ExprUtility.Xor((-2097817526), (-2097817525))));
				flag = ((StoryFlowProceduralEyesTrack)(this)).EvaluateClipRange<StoryFlowBlinkClip>((List<StoryFlowBlinkClip>)(_orderedBlinkClips), (storyFlowFrameSourceId2), (rootTime), (previousTime), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (StoryFlowProceduralEyesTrack.ClipSubmitter<StoryFlowBlinkClip>)(_submitBlink));
				flag3 = ((StoryFlowProceduralEyesTrack)(this)).EvaluateClipRange<StoryFlowCloseClip>((List<StoryFlowCloseClip>)(_orderedCloseClips), (storyFlowFrameSourceId), (rootTime), (previousTime), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (StoryFlowProceduralEyesTrack.ClipSubmitter<StoryFlowCloseClip>)(_submitClose));
				if (flag & flag3)
				{
					return;
				}
				num = 1;
			}
		}

		private bool EvaluateClipRange<TClip>(List<TClip> buffer, StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, bool muted, ClipSubmitter<TClip> submit) where TClip : class, IDirectable
		{
			CollectOrderedClips(buffer);
			bool flag = (byte)(0) != 0;
			StoryFlowCharacterRuntimeComponent runtime = null;
			for (int i = 0; i < buffer.Count; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				TClip val = buffer[i];
				if (!(rootTime < ((Slate.IDirectable)(val)).startTime) && !(rootTime >= ((Slate.IDirectable)(val)).endTime))
				{
					if (!flag)
					{
						runtime = ((StoryFlowSequencerTrackBase)(this)).GetOrAddCharacterRuntime();
					}
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					submit(val, runtime, sourceId, rootTime, previousTime, muted);
				}
			}
			return flag;
		}

		private void SubmitBlinkClip(StoryFlowBlinkClip clip, StoryFlowCharacterRuntimeComponent runtime, StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, bool muted)
		{
			((StoryFlowBlinkClip)(clip)).SubmitBlinkState((StoryFlowProceduralEyesTrack)(this), (StoryFlowCharacterRuntimeComponent)(runtime), (sourceId), (rootTime), (previousTime), ((muted ? ((byte)1) : ((byte)0))) != 0);
		}

		private void SubmitCloseClip(StoryFlowCloseClip clip, StoryFlowCharacterRuntimeComponent runtime, StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, bool muted)
		{
			((StoryFlowCloseClip)(clip)).SubmitCloseState((StoryFlowProceduralEyesTrack)(this), (StoryFlowCharacterRuntimeComponent)(runtime), (sourceId), (rootTime), ((muted ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
