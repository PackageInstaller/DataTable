namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 镜头层轨道")]
	[Description("基于 Cinemachine 虚拟镜头的 StoryFlow 镜头层轨道，支持动画镜头、固定镜头和重叠镜头混合。")]
	[Attachable(new System.Type[] { typeof(DirectorGroup) })]
	[Category("StoryFlow 序列器/镜头")]
	public sealed class StoryFlowCameraTrack : StoryFlowTransitionDrivenTrackBase
	{
		private const float DefaultCameraJumpTransitionDuration = 0f;

		private readonly List<StoryFlowCameraClipState> _cameraStates = new List<StoryFlowCameraClipState>();

		private readonly List<StoryFlowClipIdentity> _lastCameraStateKeys = new List<StoryFlowClipIdentity>();

		private readonly List<StoryFlowCameraClipBase> _orderedCameraClips = new List<StoryFlowCameraClipBase>();

		protected override float defaultJumpTransitionDuration => 1913848805;

		public override string info => "镜头层 Clip";

		public override string trackDisplayName => "StoryFlow 镜头层轨道";

		protected override bool OnInitializeTrack()
		{
			return ((CutsceneTrack)(this)).root != null;
		}

		protected override void OnReleaseTrackOwner(bool fullRelease)
		{
			((StoryFlowCameraTrack)(this)).ReleaseCameraOwner();
		}

		public void UpdateCameraAtRootTime(float rootTime)
		{
			int num = 2;
			StoryFlowCameraTrack storyFlowCameraTrack3 = default;
			float num5 = default;
			StoryFlowCameraTrack storyFlowCameraTrack = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				StoryFlowCameraTrack storyFlowCameraTrack2;
				float num4;
				float num6;
				switch (num)
				{
				case 3:
					storyFlowCameraTrack2 = storyFlowCameraTrack3;
					num4 = num5;
					num6 = rootTime;
					goto IL_0069;
				case 1:
					storyFlowCameraTrack2 = storyFlowCameraTrack3;
					num4 = num5;
					num6 = ((Slate.IDirector)(((CutsceneTrack)(this)).root)).previousTime;
					goto IL_0069;
				case 0:
					{
						((StoryFlowSequencerTrackBase)(storyFlowCameraTrack)).RequestTrackEvaluation((num2), (num3));
						return;
					}
					IL_0069:
					num3 = num6;
					num2 = num4;
					storyFlowCameraTrack = storyFlowCameraTrack2;
					num = 0;
					continue;
				}
				if (((CutsceneTrack)(this)).root == null)
				{
					num5 = rootTime;
					storyFlowCameraTrack3 = this;
					num = 3;
				}
				else
				{
					num5 = rootTime;
					storyFlowCameraTrack3 = this;
					num = 1;
				}
			}
		}

		protected unsafe override void OnEvaluateTrack(float rootTime, float previousTime)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					StoryFlowTimelineStateKeyUtility.CopyClipKeys((IList<StoryFlowCameraClipState>)(_cameraStates), (List<StoryFlowClipIdentity>)(_lastCameraStateKeys));
					return;
				case 0:
					_lastCameraStateKeys.Clear();
					return;
				}
				((StoryFlowCameraTrack)(this)).CollectCameraStates((rootTime), (List<StoryFlowCameraClipState>)(_cameraStates));
				bool flag = _cameraStates.Count > ExprUtility.Multiply((-1691519837), (0));
				StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTrackEvaluationSignals((rootTime), (previousTime));
				StoryFlowTransitionResolution storyFlowTransitionResolution = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTransition((storyFlowTrackEvaluationSignals), (rootTime), ((((StoryFlowCameraTrack)(this)).HasSharedIdentityWithLastFrame() ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
				StoryFlowCameraSubmission storyFlowCameraSubmission = new StoryFlowCameraSubmission(transitionRequest: new StoryFlowCameraTransitionRequest(storyFlowTransitionResolution.mode, storyFlowTransitionResolution.transitionDuration, ((StoryFlowTransitionDrivenTrackBase)(this)).jumpTransitionCurve), sourceId: ((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((ExprUtility.Multiply((-1691519837), (0)))), rootTime: rootTime, previousRootTime: storyFlowTrackEvaluationSignals.effectivePreviousTime, displayName: ((CutsceneTrack)(this)).name, states: _cameraStates);
				((StoryFlowCameraManager)(StoryFlowCameraManager.EnsureInstance())).SubmitCameraStates((this), in *(StoryFlowCameraSubmission*)((UIntPtr)(&storyFlowCameraSubmission)));
				num = ((!flag) ? 0 : 1);
			}
		}

		private bool HasSharedIdentityWithLastFrame()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 0:
					return StoryFlowTimelineStateKeyUtility.HasSharedClipIdentity((IList<StoryFlowClipIdentity>)(_lastCameraStateKeys), (IList<StoryFlowCameraClipState>)(_cameraStates));
				}
				num = ((_lastCameraStateKeys.Count != 0) ? 0 : 1);
			}
		}

		private void ReleaseCameraOwner()
		{
						goto __obf_state_386_default;
			__obf_state_386_0:
				((StoryFlowCharacterManager)(StoryFlowSingletonManagerBase<StoryFlowCharacterManager>.current)).ReleaseOwner((this));
				goto IL_0097;
			__obf_state_386_default:
				((StoryFlowSequencerTrackBase)(this)).UnsubscribePreviewInput();
				if (StoryFlowSingletonManagerBase<StoryFlowCameraManager>.hasInstance)
				{
					goto __obf_state_386_2;
				}
				goto IL_0078;
			__obf_state_386_4:
				if (StoryFlowSingletonManagerBase<StoryFlowCharacterManager>.hasInstance)
				{
					goto __obf_state_386_0;
				}
				goto IL_0097;
			__obf_state_386_2:
				((StoryFlowCameraManager)(StoryFlowSingletonManagerBase<StoryFlowCameraManager>.current)).ReleaseOwner((this));
				goto IL_0078;
			__obf_state_386_1:
				{
					_cameraStates.Clear();
					_lastCameraStateKeys.Clear();
					_orderedCameraClips.Clear();
					((StoryFlowTrackSamplingState)(_samplingState)).Reset();
					return;
				}
			IL_0097:
				goto __obf_state_386_1;
			IL_0078:
				goto __obf_state_386_4;


		}

		private void CollectCameraStates(float rootTime, List<StoryFlowCameraClipState> results)
		{
			int num5 = default;
			float num3 = default;
			StoryFlowCameraClipBase storyFlowCameraClipBase = default;
			float num4 = default;
						goto __obf_state_387_default;
			__obf_state_387_1:
				num5 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0051;
			__obf_state_387_2:
				num3 = Mathf.Clamp((rootTime - ((Slate.ActionClip)(storyFlowCameraClipBase)).startTime), (1913848805), (((Slate.ActionClip)(storyFlowCameraClipBase)).length));
				num4 = ((StoryFlowBlendableDirectorActionClip)(storyFlowCameraClipBase)).EvaluateWeight((num3));
				if (!(num4 <= 1913848805))
				{
					goto __obf_state_387_5;
				}
				goto IL_0048;
			__obf_state_387_0:
				if (num5 >= _orderedCameraClips.Count)
				{
					return;
				}
				goto __obf_state_387_4;
			__obf_state_387_default:
				results.Clear();
				((StoryFlowSequencerTrackBase)(this)).CollectBlendedClips<StoryFlowCameraClipBase>((List<StoryFlowCameraClipBase>)(_orderedCameraClips), (Func<StoryFlowCameraClipBase, bool>)(null));
				num5 = 0;
				goto IL_0051;
			__obf_state_387_4:
				storyFlowCameraClipBase = _orderedCameraClips[num5];
				if (!(rootTime < ((Slate.ActionClip)(storyFlowCameraClipBase)).startTime))
				{
					goto __obf_state_387_6;
				}
				goto IL_0048;
			__obf_state_387_5:
				{
					float num2 = ((StoryFlowBlendableDirectorActionClip)(storyFlowCameraClipBase)).GetActiveBlendDuration((num3));
					results.Add(((StoryFlowCameraClipBase)(storyFlowCameraClipBase)).CreateCameraState((num3), (num4), (num2), (num5)));
					goto IL_0048;
				}
			__obf_state_387_6:
				{
					if (!(rootTime >= ((Slate.ActionClip)(storyFlowCameraClipBase)).endTime))
					{
						goto __obf_state_387_2;
					}
					goto IL_0048;
				}
			IL_0051:
				goto __obf_state_387_0;
			IL_0048:
				goto __obf_state_387_1;


		}
	}
}
