namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 面部细节轨道")]
	[Description("StoryFlow 角色面部细节轨道：贴花、面部材质情绪层、眼高光序列帧与面部特效的整体表现包。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/材质贴画")]
	public sealed class StoryFlowFaceDetailTrack : StoryFlowSequencerTrackBase
	{
		private readonly struct StoryFlowFaceDetailClipState(StoryFlowFaceDetailClip clip, float localTime, int submitOrder)
		{
			public readonly StoryFlowFaceDetailClip clip = clip;

			public readonly float localTime = localTime;

			public readonly int submitOrder = submitOrder;
		}

		private readonly List<StoryFlowFaceDetailClipState> _faceDetailClipStates = new List<StoryFlowFaceDetailClipState>();

		private readonly List<StoryFlowFaceDetailClip> _orderedClips = new List<StoryFlowFaceDetailClip>();

		public override string info => "面部细节 Clip";

		public override string trackDisplayName => "StoryFlow 面部细节轨道";

		protected override bool releaseOwnerFullyOnExit => (byte)(0) != 0;

		protected override bool earlyOutWhenNoClipCoverage => (byte)(0) != 0;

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
			_faceDetailClipStates.Clear();
			_orderedClips.Clear();
		}

		protected override void OnEvaluateTrack(float rootTime, float previousTime)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					((StoryFlowFaceDetailTrack)(this)).CollectFaceDetailClipStates((rootTime), (List<StoryFlowFaceDetailTrack.StoryFlowFaceDetailClipState>)(_faceDetailClipStates));
					num = ((_faceDetailClipStates.Count <= ExprUtility.Multiply((-1691519837), (0))) ? 0 : 2);
					break;
				case 2:
					((StoryFlowFaceDetailTrack)(this)).SubmitCoveredStates((rootTime), (previousTime));
					return;
				case 0:
					((StoryFlowFaceDetailTrack)(this)).SubmitNoneState((rootTime), (previousTime));
					return;
				}
			}
		}

		private void SubmitCoveredStates(float rootTime, float previousTime)
		{
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			Animator animator = default;
			int num2 = default;
						goto __obf_state_388_default;
			__obf_state_388_2:
				((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).InitFaceDetail((Animator)(animator));
				goto IL_0067;
			__obf_state_388_0:
				num2 = 0;
				goto IL_005e;
			__obf_state_388_4:
				if (num2 < _faceDetailClipStates.Count)
				{
					goto __obf_state_388_5;
				}
				return;
			__obf_state_388_5:
				{
					StoryFlowFaceDetailClipState storyFlowFaceDetailClipState = _faceDetailClipStates[num2];
					((StoryFlowFaceDetailClip)(storyFlowFaceDetailClipState.clip)).SubmitFaceDetailState((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent), (this), (((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((0))), (rootTime), (previousTime), (storyFlowFaceDetailClipState.localTime));
					num2 += 1;
					goto IL_005e;
				}
			__obf_state_388_default:
				storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetOrAddCharacterRuntime();
				if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_388_1;
			__obf_state_388_1:
				if (!((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).hasFaceDetail)
				{
					goto __obf_state_388_6;
				}
				goto IL_0067;
			__obf_state_388_6:
				{
					animator = ((GameObject)(((CutsceneTrack)(this)).actor)).GetComponent<Animator>();
					if ((UnityEngine.Object)(animator) != (UnityEngine.Object)(null))
					{
						goto __obf_state_388_2;
					}
					goto IL_0067;
				}
			IL_005e:
				goto __obf_state_388_4;
			IL_0067:
				goto __obf_state_388_0;


		}

		private void SubmitNoneState(float rootTime, float previousTime)
		{
			int num = 1;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).hasFaceDetail)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitFaceDetail((StoryFlowFaceDetailSubmission.CreateNone((((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((ExprUtility.Multiply((-1691519837), (0))))), (rootTime), (previousTime), (string)(((CutsceneTrack)(this)).name))), (this));
					return;
				}
				storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetExistingCharacterRuntime();
				if (!(UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void CollectFaceDetailClipStates(float rootTime, List<StoryFlowFaceDetailClipState> results)
		{
			StoryFlowFaceDetailClip storyFlowFaceDetailClip = default;
			int num2 = default;
						goto __obf_state_389_default;
			__obf_state_389_3:
				storyFlowFaceDetailClip = _orderedClips[num2];
				if (!(rootTime < ((Slate.ActionClip)(storyFlowFaceDetailClip)).startTime))
				{
					goto __obf_state_389_5;
				}
				goto IL_0112;
			__obf_state_389_0:
				num2 += 1;
				goto IL_007f;
			__obf_state_389_5:
				if (!(rootTime >= ((Slate.ActionClip)(storyFlowFaceDetailClip)).endTime))
				{
					goto __obf_state_389_1;
				}
				goto IL_0112;
			__obf_state_389_4:
				if (num2 < _orderedClips.Count)
				{
					goto __obf_state_389_3;
				}
				return;
			__obf_state_389_1:
				{
					float localTime = Mathf.Clamp((ExprUtility.Subtract((rootTime), (((Slate.ActionClip)(storyFlowFaceDetailClip)).startTime))), (1913848805), (((Slate.ActionClip)(storyFlowFaceDetailClip)).length));
					results.Add(new StoryFlowFaceDetailClipState(storyFlowFaceDetailClip, localTime, num2));
					goto IL_0112;
				}
			__obf_state_389_default:
				{
					results.Clear();
					((StoryFlowSequencerTrackBase)(this)).CollectOrderedClips<StoryFlowFaceDetailClip>((List<StoryFlowFaceDetailClip>)(_orderedClips), (Func<StoryFlowFaceDetailClip, bool>)(null));
					num2 = 0;
					goto IL_007f;
				}
			IL_0112:
				goto __obf_state_389_0;
			IL_007f:
				goto __obf_state_389_4;


		}
	}
}
