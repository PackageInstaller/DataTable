namespace StoryFlowSequencer
{
	public readonly struct StoryFlowResolvedAnimationLayerFrame
	{
		public readonly bool hasSubmission;

		public readonly StoryFlowTrackStateKind stateKind;

		public readonly StoryFlowFrameSourceId sourceId;

		public readonly StoryFlowAnimationLayerType layerType;

		public readonly IList<StoryFlowAnimationPlayableClipBinding> clipBindings;

		public readonly IList<StoryFlowAnimationClipState> poseStates;

		public readonly StoryFlowAnimationGraphGlobalSettings globalSettings;

		public readonly StoryFlowAnimationLayerSettings layerSettings;

		public readonly bool disableAnimatorRootMotion;

		public readonly bool interactiveLayerMuteActive;

		public readonly float transitionDuration;

		public readonly AnimationCurve transitionCurve;

		public readonly StoryFlowTransitionMode transitionMode;

		public readonly bool usesRealtimeSampling;

		public bool hasPose
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return poseStates.Count > 0;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((poseStates == null) ? 2 : 0);
				}
			}
		}

		public StoryFlowResolvedAnimationLayerFrame(StoryFlowTrackStateKind stateKind, StoryFlowFrameSourceId sourceId, StoryFlowAnimationLayerType layerType, IList<StoryFlowAnimationPlayableClipBinding> clipBindings, IList<StoryFlowAnimationClipState> poseStates, StoryFlowAnimationGraphGlobalSettings globalSettings, StoryFlowAnimationLayerSettings layerSettings, bool disableAnimatorRootMotion, bool interactiveLayerMuteActive, float transitionDuration, AnimationCurve transitionCurve, StoryFlowTransitionMode transitionMode, bool usesRealtimeSampling)
		{
			hasSubmission = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			this.stateKind = stateKind;
			this.sourceId = sourceId;
			this.layerType = layerType;
			this.clipBindings = clipBindings;
			this.poseStates = poseStates;
			this.globalSettings = globalSettings;
			this.layerSettings = layerSettings;
			this.disableAnimatorRootMotion = disableAnimatorRootMotion;
			this.interactiveLayerMuteActive = interactiveLayerMuteActive;
			this.transitionDuration = transitionDuration;
			this.transitionCurve = transitionCurve;
			this.transitionMode = transitionMode;
			this.usesRealtimeSampling = usesRealtimeSampling;
		}

		private StoryFlowResolvedAnimationLayerFrame(StoryFlowAnimationLayerType layerType)
		{
			hasSubmission = (byte)(0) != 0;
			stateKind = (StoryFlowTrackStateKind)(0);
			sourceId = default;
			this.layerType = layerType;
			clipBindings = null;
			poseStates = null;
			globalSettings = default;
			layerSettings = default;
			disableAnimatorRootMotion = (byte)(0) != 0;
			interactiveLayerMuteActive = (byte)(0) != 0;
			transitionDuration = 1913848805;
			transitionCurve = null;
			transitionMode = (StoryFlowTransitionMode)(0);
			usesRealtimeSampling = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public static StoryFlowResolvedAnimationLayerFrame WithoutSubmission(StoryFlowAnimationLayerType layerType)
		{
			return new StoryFlowResolvedAnimationLayerFrame(layerType);
		}
	}
}
