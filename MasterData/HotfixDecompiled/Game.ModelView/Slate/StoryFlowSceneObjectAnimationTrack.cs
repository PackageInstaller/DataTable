namespace Slate
{
	[UniqueElement]
	[Name("StoryFlow 物体动画层轨道")]
	[Description("StoryFlow 场景物体动画轨道，以 AnimationClip 驱动普通场景物体姿态。")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	[Category("StoryFlow 序列器/场景物体")]
	public sealed class StoryFlowSceneObjectAnimationTrack : StoryFlowTransitionDrivenTrackBase
	{
		private readonly List<StoryFlowAnimationClipState> _clipStates = new List<StoryFlowAnimationClipState>();

		private readonly List<StoryFlowSceneObjectAnimationClip> _orderedClips = new List<StoryFlowSceneObjectAnimationClip>();

		private readonly List<StoryFlowClipIdentity> _lastClipKeys = new List<StoryFlowClipIdentity>();

		protected override float defaultJumpTransitionDuration => 1908845755;

		public override string info => "物体动画 Clip";

		public override string trackDisplayName => "StoryFlow 场景物体动画轨道";

		protected override bool OnInitializeTrack()
		{
			return ((CutsceneTrack)(this)).root != null;
		}

		protected override bool TryBeginTrackEvaluation()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (UnityEngine.Object)(((CutsceneTrack)(this)).actor) != (UnityEngine.Object)(null);
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((((CutsceneTrack)(this)).root != null) ? 0 : 2);
			}
		}

		protected override void OnReleaseTrackOwner(bool fullRelease)
		{
			int num = 5;
			StoryFlowSceneObjectAnimationComponent storyFlowSceneObjectAnimationComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					obj2 = ((GameObject)(((CutsceneTrack)(this)).actor)).GetComponent<StoryFlowSceneObjectAnimationComponent>();
					goto IL_00ec;
				case 4:
					storyFlowSceneObjectAnimationComponent = (StoryFlowSceneObjectAnimationComponent)obj;
					if ((UnityEngine.Object)(storyFlowSceneObjectAnimationComponent) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_00cb;
				default:
					if ((UnityEngine.Object)(((CutsceneTrack)(this)).actor) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					obj2 = null;
					goto IL_00ec;
				case 0:
					((StoryFlowTrackSamplingState)(_samplingState)).Reset();
					return;
				case 2:
					((StoryFlowSceneObjectAnimationComponent)(storyFlowSceneObjectAnimationComponent)).ReleaseOwner((this));
					goto IL_00cb;
				case 1:
					{
						_clipStates.Clear();
						_orderedClips.Clear();
						_lastClipKeys.Clear();
						if (fullRelease)
						{
							num = 0;
							break;
						}
						return;
					}
					IL_00ec:
					obj = obj2;
					num = 4;
					break;
					IL_00cb:
					num = 1;
					break;
				}
			}
		}

		protected unsafe override void OnEvaluateTrack(float rootTime, float previousTime)
		{
			int num = 0;
			bool flag = default;
			StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals = default;
			StoryFlowTransitionResolution storyFlowTransitionResolution = default;
			StoryFlowSceneObjectAnimationComponent storyFlowSceneObjectAnimationComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					((StoryFlowSceneObjectAnimationTrack)(this)).CollectClipStates((rootTime), (List<StoryFlowAnimationClipState>)(_clipStates));
					flag = _clipStates.Count > 0;
					storyFlowTrackEvaluationSignals = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTrackEvaluationSignals((rootTime), (previousTime));
					storyFlowTransitionResolution = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTransition((storyFlowTrackEvaluationSignals), (rootTime), ((((StoryFlowSceneObjectAnimationTrack)(this)).HasSharedIdentityWithLastFrame() ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
					storyFlowSceneObjectAnimationComponent = StoryFlowSceneObjectAnimationComponent.GetOrAdd((GameObject)(((CutsceneTrack)(this)).actor));
					if ((UnityEngine.Object)(storyFlowSceneObjectAnimationComponent) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_00a5;
				case 1:
				{
					StoryFlowSceneObjectAnimationSubmission storyFlowSceneObjectAnimationSubmission = new StoryFlowSceneObjectAnimationSubmission(((CutsceneTrack)(this)).name, ((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((0)), rootTime, storyFlowTrackEvaluationSignals.effectivePreviousTime, _clipStates, storyFlowTransitionResolution.mode, storyFlowTransitionResolution.transitionDuration, ((StoryFlowTransitionDrivenTrackBase)(this)).jumpTransitionCurve);
					((StoryFlowSceneObjectAnimationComponent)(storyFlowSceneObjectAnimationComponent)).SubmitSceneObjectAnimation(in *(StoryFlowSceneObjectAnimationSubmission*)((UIntPtr)(&storyFlowSceneObjectAnimationSubmission)), (this));
					goto IL_00a5;
				}
				case 2:
					StoryFlowTimelineStateKeyUtility.CopyClipKeys((IList<StoryFlowAnimationClipState>)(_clipStates), (List<StoryFlowClipIdentity>)(_lastClipKeys));
					return;
				case 3:
					{
						_lastClipKeys.Clear();
						return;
					}
					IL_00a5:
					num = ((!flag) ? 3 : 2);
					break;
				}
			}
		}

		private void CollectClipStates(float rootTime, List<StoryFlowAnimationClipState> results)
		{
			int num3 = default;
			StoryFlowSceneObjectAnimationClip storyFlowSceneObjectAnimationClip = default;
			float num2 = default;
						goto __obf_state_403_default;
			__obf_state_403_5:
				num3 += 1;
				goto IL_0138;
			__obf_state_403_4:
				{
					StoryFlowClipIdentity storyFlowClipIdentity = StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((CutsceneTrack)(this)).root), (Slate.IDirectable)(this), (Slate.IDirectable)(storyFlowSceneObjectAnimationClip));
					results.Add(((StoryFlowSceneObjectAnimationClip)(storyFlowSceneObjectAnimationClip)).SampleClipState((storyFlowClipIdentity), (num2)));
					goto IL_00e3;
				}
			__obf_state_403_default:
				results.Clear();
				((StoryFlowSequencerTrackBase)(this)).CollectBlendedClips<StoryFlowSceneObjectAnimationClip>((List<StoryFlowSceneObjectAnimationClip>)(_orderedClips), (Func<StoryFlowSceneObjectAnimationClip, bool>)(null));
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0138;
			__obf_state_403_3:
				if (num3 < _orderedClips.Count)
				{
					goto __obf_state_403_2;
				}
				return;
			__obf_state_403_2:
				storyFlowSceneObjectAnimationClip = _orderedClips[num3];
				if (!(rootTime < ((Slate.ActionClip)(storyFlowSceneObjectAnimationClip)).startTime))
				{
					goto __obf_state_403_0;
				}
				goto IL_00e3;
			__obf_state_403_6:
				num2 = Mathf.Clamp((rootTime - ((Slate.ActionClip)(storyFlowSceneObjectAnimationClip)).startTime), (1913848805), (((Slate.ActionClip)(storyFlowSceneObjectAnimationClip)).length));
				if (!(((StoryFlowActorActionClipBase)(storyFlowSceneObjectAnimationClip)).EvaluateOverlapWeight((num2)) <= 1913848805))
				{
					goto __obf_state_403_4;
				}
				goto IL_00e3;
			__obf_state_403_0:
				{
					if (!(rootTime >= ((Slate.ActionClip)(storyFlowSceneObjectAnimationClip)).endTime))
					{
						goto __obf_state_403_6;
					}
					goto IL_00e3;
				}
			IL_00e3:
				goto __obf_state_403_5;
			IL_0138:
				goto __obf_state_403_3;


		}

		private bool HasSharedIdentityWithLastFrame()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 1:
					return StoryFlowTimelineStateKeyUtility.HasSharedClipIdentity((IList<StoryFlowClipIdentity>)(_lastClipKeys), (IList<StoryFlowAnimationClipState>)(_clipStates));
				}
				num = ((_lastClipKeys.Count != 0) ? 1 : 2);
			}
		}
	}
}
