namespace Slate
{
	public abstract class StoryFlowHandOverrideTrackBase : StoryFlowTransitionDrivenTrackBase
	{
		private const float DefaultHandOverrideJumpTransitionDuration = 1f;

		[InspectorName("轨道权重")]
		[Range(0f, 1f)]
		public float weight = 1908845755;

		private readonly List<StoryFlowAnimationClipState> _clipStates = new List<StoryFlowAnimationClipState>();

		private readonly List<StoryFlowHandOverrideClip> _orderedClips = new List<StoryFlowHandOverrideClip>();

		private readonly List<StoryFlowClipIdentity> _lastClipKeys = new List<StoryFlowClipIdentity>();

		protected abstract StoryFlowHandOverrideTargets targetHand { get; }

		protected override float defaultJumpTransitionDuration => 1908845755;

		protected override bool earlyOutWhenNoClipCoverage => (byte)(0) != 0;

		protected override bool releaseOwnerFullyOnExit => (byte)(0) != 0;

		protected override bool OnInitializeTrack()
		{
			return ((CutsceneTrack)(this)).root != null;
		}

		protected override bool TryBeginTrackEvaluation()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (UnityEngine.Object)(((CutsceneTrack)(this)).actor) != (UnityEngine.Object)(null);
				case 0:
					return (byte)(0) != 0;
				}
				num = ((((CutsceneTrack)(this)).root == null) ? 0 : 1);
			}
		}

		protected override void OnReleaseTrackOwner(bool fullRelease)
		{
			((StoryFlowSequencerTrackBase)(this)).ReleaseCharacterRuntimeOwnerAndBuffers(((fullRelease ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void ClearTrackFrameBuffers()
		{
			_clipStates.Clear();
			_orderedClips.Clear();
			_lastClipKeys.Clear();
		}

		protected override void OnEvaluateTrack(float rootTime, float previousTime)
		{
			int num = 4;
			int num3 = default;
			StoryFlowTransitionResolution storyFlowTransitionResolution = default;
			StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals = default;
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = default;
			bool flag = default;
			StoryFlowHandOverrideSubmission storyFlowHandOverrideSubmission2 = default;
			while (true)
			{
				int num2;
				StoryFlowHandOverrideSubmission storyFlowHandOverrideSubmission;
				switch (num)
				{
				case 0:
				{
					bool flag2 = (byte)num3 != 0;
					storyFlowTransitionResolution = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTransition((storyFlowTrackEvaluationSignals), (rootTime), ((flag2 ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0);
					storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetOrAddCharacterRuntime();
					if ((UnityEngine.Object)(storyFlowCharacterRuntimeComponent) != (UnityEngine.Object)(null))
					{
						num = (flag ? 6 : 5);
						break;
					}
					goto IL_00c7;
				}
				default:
					((StoryFlowHandOverrideTrackBase)(this)).CollectClipStates((rootTime), (List<StoryFlowAnimationClipState>)(_clipStates));
					flag = _clipStates.Count > 0;
					storyFlowTrackEvaluationSignals = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTrackEvaluationSignals((rootTime), (previousTime));
					num = (flag ? 2 : 1);
					break;
				case 3:
				{
					StoryFlowHandOverrideSubmission storyFlowHandOverrideSubmission3 = storyFlowHandOverrideSubmission2;
					((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitHandOverride((storyFlowHandOverrideSubmission3), (this));
					goto IL_00c7;
				}
				case 7:
					StoryFlowTimelineStateKeyUtility.CopyClipKeys((IList<StoryFlowAnimationClipState>)(_clipStates), (List<StoryFlowClipIdentity>)(_lastClipKeys));
					return;
				case 2:
					num2 = (((StoryFlowHandOverrideTrackBase)(this)).HasSharedIdentityWithLastFrame() ? 1 : 0);
					goto IL_0234;
				case 6:
					storyFlowHandOverrideSubmission = new StoryFlowHandOverrideSubmission(((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((0)), rootTime, storyFlowTrackEvaluationSignals.effectivePreviousTime, ((CutsceneTrack)(this)).name, (StoryFlowHandOverrideSourceKind)(0), ((StoryFlowHandOverrideTrackBase)(this)).targetHand, _clipStates, Mathf.Clamp01((weight * ((CutsceneTrack)(this)).GetTrackWeight())), storyFlowTransitionResolution.mode, storyFlowTransitionResolution.transitionDuration, ((StoryFlowTransitionDrivenTrackBase)(this)).jumpTransitionCurve);
					goto IL_0242;
				case 1:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0234;
				case 5:
					storyFlowHandOverrideSubmission = StoryFlowHandOverrideSubmission.CreateNone((((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((0))), (rootTime), (storyFlowTrackEvaluationSignals.effectivePreviousTime), (string)(((CutsceneTrack)(this)).name), (StoryFlowHandOverrideSourceKind)(0), (StoryFlowTransitionMode)((int)storyFlowTransitionResolution.mode), (storyFlowTransitionResolution.transitionDuration), (AnimationCurve)(((StoryFlowTransitionDrivenTrackBase)(this)).jumpTransitionCurve));
					goto IL_0242;
				case 8:
					{
						_lastClipKeys.Clear();
						return;
					}
					IL_0242:
					storyFlowHandOverrideSubmission2 = storyFlowHandOverrideSubmission;
					num = 3;
					break;
					IL_0234:
					num3 = num2;
					num = 0;
					break;
					IL_00c7:
					num = ((!flag) ? 8 : 7);
					break;
				}
			}
		}

		private void CollectClipStates(float rootTime, List<StoryFlowAnimationClipState> results)
		{
			int num2 = default;
			float num3 = default;
			StoryFlowHandOverrideClip storyFlowHandOverrideClip = default;
						goto __obf_state_391_default;
			__obf_state_391_6:
				if (num2 < _orderedClips.Count)
				{
					goto __obf_state_391_4;
				}
				return;
			__obf_state_391_3:
				num2 += 1;
				goto IL_0064;
			__obf_state_391_1:
				num3 = Mathf.Clamp((rootTime - ((Slate.ActionClip)(storyFlowHandOverrideClip)).startTime), (1913848805), (((Slate.ActionClip)(storyFlowHandOverrideClip)).length));
				if (!(((StoryFlowActorActionClipBase)(storyFlowHandOverrideClip)).EvaluateOverlapWeight((num3)) <= 1913848805))
				{
					goto __obf_state_391_2;
				}
				goto IL_006d;
			__obf_state_391_4:
				storyFlowHandOverrideClip = _orderedClips[num2];
				if (!(rootTime < ((Slate.ActionClip)(storyFlowHandOverrideClip)).startTime))
				{
					goto __obf_state_391_5;
				}
				goto IL_006d;
			__obf_state_391_default:
				results.Clear();
				((StoryFlowSequencerTrackBase)(this)).CollectBlendedClips<StoryFlowHandOverrideClip>((List<StoryFlowHandOverrideClip>)(_orderedClips), (Func<StoryFlowHandOverrideClip, bool>)(null));
				num2 = 0;
				goto IL_0064;
			__obf_state_391_2:
				{
					StoryFlowClipIdentity storyFlowClipIdentity = StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((CutsceneTrack)(this)).root), (Slate.IDirectable)(this), (Slate.IDirectable)(storyFlowHandOverrideClip));
					results.Add(((StoryFlowHandOverrideClip)(storyFlowHandOverrideClip)).SampleClipState((storyFlowClipIdentity), (num3)));
					goto IL_006d;
				}
			__obf_state_391_5:
				{
					if (!(rootTime >= ((Slate.ActionClip)(storyFlowHandOverrideClip)).endTime))
					{
						goto __obf_state_391_1;
					}
					goto IL_006d;
				}
			IL_0064:
				goto __obf_state_391_6;
			IL_006d:
				goto __obf_state_391_3;


		}

		private bool HasSharedIdentityWithLastFrame()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					return StoryFlowTimelineStateKeyUtility.HasSharedClipIdentity((IList<StoryFlowClipIdentity>)(_lastClipKeys), (IList<StoryFlowAnimationClipState>)(_clipStates));
				}
				num = ((_lastClipKeys.Count != 0) ? 2 : 0);
			}
		}
	}
}
