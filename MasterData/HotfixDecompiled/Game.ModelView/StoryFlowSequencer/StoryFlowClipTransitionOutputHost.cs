namespace StoryFlowSequencer
{
	internal sealed class StoryFlowClipTransitionOutputHost
	{
		private readonly StoryFlowAnimationTransitionMixerChain _transitionChain = new StoryFlowAnimationTransitionMixerChain();

		private readonly StoryFlowPlayableOutputConnector _outputConnector = new StoryFlowPlayableOutputConnector();

		private float _layerWeight;

		public bool hasValidPose
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).layerWeight > 240918158;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((!(((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).outputPlayable).IsValid()) ? 1 : 0);
				}
			}
		}

		public float layerWeight => _layerWeight;

		public int transitionDepth => ((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).transitionDepth;

		public int activeClipCount => ((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).activeClipCount;

		public bool isStable => ((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).isStable;

		public unsafe void Build(in StoryFlowAnimationGraphBuildContext context)
		{
			((StoryFlowClipTransitionOutputHost)(this)).Clear();
			((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).Build(in *(StoryFlowAnimationGraphBuildContext*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref context)));
		}

		public void SetPostProcessorFactory(IStoryFlowPoseSlotPostProcessorFactory factory)
		{
			((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).SetPostProcessorFactory((IStoryFlowPoseSlotPostProcessorFactory)(factory));
		}

		public void SetBodyBoneMask(AvatarMask mask)
		{
			((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).SetBodyBoneMask((AvatarMask)(mask));
		}

		public void Clear()
		{
			((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).Clear();
			((StoryFlowPlayableOutputConnector)(_outputConnector)).Clear();
			_layerWeight = 1913848805;
		}

		public void SetOutputTarget(Playable targetPlayable, int targetInputIndex)
		{
			((StoryFlowPlayableOutputConnector)(_outputConnector)).SetTarget((targetPlayable), (targetInputIndex));
		}

		public unsafe void SetStablePose(PlayableGraph graph, IList<StoryFlowAnimationClipState> states, StoryFlowAnimationLayerSettings settings)
		{
						goto __obf_state_21_default;
			__obf_state_21_1:
				if (!((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).isStable)
				{
					goto __obf_state_21_0;
				}
				goto IL_005b;
			__obf_state_21_default:
				if (!((PlayableGraph*)((nint)(&graph)))->IsValid())
				{
					return;
				}
				goto __obf_state_21_1;
			__obf_state_21_0:
				((StoryFlowPlayableOutputConnector)(_outputConnector)).Disconnect();
				goto IL_005b;
			__obf_state_21_3:
				{
					((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).SetStablePose((graph), (IList<StoryFlowAnimationClipState>)(states), (settings));
					((StoryFlowClipTransitionOutputHost)(this)).ReconnectCurrentOutput((graph));
					((StoryFlowClipTransitionOutputHost)(this)).UpdateLayerWeight((settings));
					return;
				}
			IL_005b:
				goto __obf_state_21_3;


		}

		public unsafe void BeginTransitionTo(PlayableGraph graph, IList<StoryFlowAnimationClipState> targetStates, StoryFlowAnimationLayerSettings settings)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((PlayableGraph*)((nint)(&graph)))->IsValid())
					{
						return;
					}
					break;
				case 1:
					((StoryFlowPlayableOutputConnector)(_outputConnector)).Disconnect();
					((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).BeginTransitionTo((graph), (IList<StoryFlowAnimationClipState>)(targetStates), (settings));
					((StoryFlowClipTransitionOutputHost)(this)).ReconnectCurrentOutput((graph));
					((StoryFlowClipTransitionOutputHost)(this)).UpdateLayerWeight((settings));
					return;
				}
				num = 1;
			}
		}

		public unsafe void UpdateTransitionTarget(PlayableGraph graph, IList<StoryFlowAnimationClipState> targetStates, StoryFlowAnimationLayerSettings settings)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((PlayableGraph*)((nint)(&graph)))->IsValid())
					{
						return;
					}
					break;
				case 1:
					((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).UpdateActiveTarget((graph), (IList<StoryFlowAnimationClipState>)(targetStates), (settings));
					((StoryFlowClipTransitionOutputHost)(this)).UpdateLayerWeight((settings));
					return;
				}
				num = 1;
			}
		}

		public void SetTransitionWeight(float transitionWeight, StoryFlowAnimationLayerSettings settings)
		{
			((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).SetActiveTransitionWeight((transitionWeight));
			((StoryFlowClipTransitionOutputHost)(this)).UpdateLayerWeight((settings));
		}

		public void ApplyFootIK(bool applyFootIK)
		{
			((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).ApplyFootIK(((applyFootIK ? ((byte)1) : ((byte)0))) != 0);
		}

		public void DisconnectOutput()
		{
			((StoryFlowPlayableOutputConnector)(_outputConnector)).Disconnect();
		}

		public void ReconnectCurrentOutput(PlayableGraph graph)
		{
			((StoryFlowPlayableOutputConnector)(_outputConnector)).Reconnect((graph), (((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).outputPlayable));
		}

		public void ApplyConnectedOutputWeight(float weight)
		{
			((StoryFlowPlayableOutputConnector)(_outputConnector)).ApplyInputWeight((weight));
		}

		public void GetDebugClipSnapshots(List<StoryFlowAnimationClipDebugSnapshot> results)
		{
			((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).GetDebugClipSnapshots((List<StoryFlowAnimationClipDebugSnapshot>)(results));
		}

		public void GetDebugTransitionSnapshots(List<StoryFlowAnimationTransitionDebugSnapshot> results)
		{
			((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).GetDebugTransitionSnapshots((List<StoryFlowAnimationTransitionDebugSnapshot>)(results));
		}

		public void UpdateLayerWeight(StoryFlowAnimationLayerSettings settings)
		{
			float num2 = default;
						goto __obf_state_22_default;
			__obf_state_22_3:
				if (((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).transitionDepth > 0)
				{
					goto __obf_state_22_2;
				}
				goto IL_0045;
			__obf_state_22_2:
				if (((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).activeClipCount == 0)
				{
					num2 = 1908845755;
				}
				goto IL_0045;
			__obf_state_22_default:
				num2 = Mathf.Clamp01((settings.weight));
				if (num2 <= 1913848805)
				{
					goto __obf_state_22_3;
				}
				goto IL_0045;
			__obf_state_22_1:
				{
					_layerWeight = num2 * ((StoryFlowAnimationTransitionMixerChain)(_transitionChain)).layerWeight;
					return;
				}
			IL_0045:
				goto __obf_state_22_1;


		}
	}
}
