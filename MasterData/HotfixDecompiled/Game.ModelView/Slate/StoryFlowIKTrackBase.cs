namespace Slate
{
	public abstract class StoryFlowIKTrackBase<TClip> : StoryFlowTransitionDrivenTrackBase where TClip : StoryFlowActorActionClipBase
	{
		protected readonly struct ClipSample(TClip clip, float localTime, float weight)
		{
			public readonly TClip clip = clip;

			public readonly float localTime = localTime;

			public readonly float weight = weight;
		}

		private readonly List<TClip> _orderedClips = new List<TClip>();

		private readonly List<ClipSample> _samples = new List<ClipSample>();

		protected abstract StoryFlowIKLayerKind layerKind { get; }

		protected override float defaultJumpTransitionDuration => 1908845755;

		protected override bool earlyOutWhenNoClipCoverage => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected override bool releaseOwnerFullyOnExit => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		protected abstract StoryFlowIKSubmission BlendSubmission(List<ClipSample> samples, StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, string displayName, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve);

		protected virtual void SubmitNoCoverage(float rootTime, float previousTime)
		{
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetExistingCharacterRuntime();
			if (!(UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null) && ((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).hasIK)
			{
				StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTrackEvaluationSignals((rootTime), (previousTime));
				StoryFlowTransitionResolution storyFlowTransitionResolution = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTransition((storyFlowTrackEvaluationSignals), (rootTime), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0);
				((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitIK((CreateNoCoverageSubmission(((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((0)), rootTime, previousTime, ((CutsceneTrack)(this)).name, StoryFlowSlateIdentityUtility.CreateUncoveredRegionClipIdentity((Slate.IDirector)(((CutsceneTrack)(this)).root), (Slate.IDirectable)(this)), storyFlowTransitionResolution.mode, storyFlowTransitionResolution.transitionDuration)), (this));
			}
		}

		protected abstract StoryFlowIKSubmission CreateNoCoverageSubmission(StoryFlowFrameSourceId sourceId, float rootTime, float previousTime, string displayName, StoryFlowClipIdentity clipKey, StoryFlowTransitionMode transitionMode, float transitionDuration);

		protected override void OnReleaseTrackOwner(bool fullRelease)
		{
			((StoryFlowSequencerTrackBase)(this)).ReleaseCharacterRuntimeOwnerAndBuffers(((fullRelease ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void ClearTrackFrameBuffers()
		{
			_samples.Clear();
			_orderedClips.Clear();
		}

		protected override void OnEvaluateTrack(float rootTime, float previousTime)
		{
			CollectSamples(rootTime);
			if (_samples.Count > 0)
			{
				SubmitCovered(rootTime, previousTime);
			}
			else
			{
				SubmitNoCoverage(rootTime, previousTime);
			}
		}

		private void CollectSamples(float rootTime)
		{
			_samples.Clear();
			CollectOrderedClips(_orderedClips);
			for (int num = 0; num < _orderedClips.Count; num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525)))))
			{
				TClip val = _orderedClips[num];
				if (!(rootTime < ((Slate.ActionClip)(val)).startTime) && !(rootTime >= ((Slate.ActionClip)(val)).endTime))
				{
					float num2 = Mathf.Clamp((ExprUtility.Subtract((rootTime), (((Slate.ActionClip)(val)).startTime))), (1913848805), (((Slate.ActionClip)(val)).length));
					_samples.Add(new ClipSample(val, num2, ((StoryFlowActorActionClipBase)(val)).EvaluateFadeWeight((num2))));
				}
			}
		}

		private void SubmitCovered(float rootTime, float previousTime)
		{
			StoryFlowCharacterRuntimeComponent storyFlowCharacterRuntimeComponent = ((StoryFlowSequencerTrackBase)(this)).GetOrAddCharacterRuntime();
			if (!(UnityEngine.Object)(storyFlowCharacterRuntimeComponent) == (UnityEngine.Object)(null))
			{
				if (!((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).hasIK)
				{
					((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).InitIK();
				}
				StoryFlowTrackEvaluationSignals storyFlowTrackEvaluationSignals = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTrackEvaluationSignals((rootTime), (previousTime));
				StoryFlowTransitionResolution storyFlowTransitionResolution = ((StoryFlowTransitionDrivenTrackBase)(this)).ResolveTransition((storyFlowTrackEvaluationSignals), (rootTime), (((byte)(1))) != 0, (((byte)(1))) != 0);
				((StoryFlowCharacterRuntimeComponent)(storyFlowCharacterRuntimeComponent)).SubmitIK((BlendSubmission(_samples, ((StoryFlowSequencerTrackBase)(this)).GetFrameSourceId((0)), rootTime, previousTime, ((CutsceneTrack)(this)).name, storyFlowTransitionResolution.mode, storyFlowTransitionResolution.transitionDuration, null)), (this));
			}
		}

		protected StoryFlowClipIdentity GetDominantClipKey(List<ClipSample> samples)
		{
			StoryFlowClipIdentity result = default;
			float num = -1069793968;
			for (int num2 = ExprUtility.Multiply((-1691519837), (0)); num2 < samples.Count; num2 = ExprUtility.Add((num2), (1)))
			{
				if (samples[num2].weight > num)
				{
					num = samples[num2].weight;
					result = StoryFlowSlateIdentityUtility.CreateClipIdentity((Slate.IDirector)(((CutsceneTrack)(this)).root), (Slate.IDirectable)(this), (Slate.IDirectable)(samples[num2].clip));
				}
			}
			return result;
		}
	}
}
