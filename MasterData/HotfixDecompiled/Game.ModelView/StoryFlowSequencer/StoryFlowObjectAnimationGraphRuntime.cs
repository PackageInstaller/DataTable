namespace StoryFlowSequencer
{
	[DisallowMultipleComponent]
	public sealed class StoryFlowObjectAnimationGraphRuntime : StoryFlowPlayableGraphRuntimeBase
	{
		private readonly StoryFlowAnimationTransitionMixerChain _chain = new StoryFlowAnimationTransitionMixerChain();

		private Animator _animator;

		private AnimationPlayableOutput _output;

		public int transitionDepth => ((StoryFlowAnimationTransitionMixerChain)(_chain)).transitionDepth;

		public int activeClipCount => ((StoryFlowAnimationTransitionMixerChain)(_chain)).activeClipCount;

		public bool isTransitioning => (((StoryFlowAnimationTransitionMixerChain)(_chain)).isStable ? 1 : 0) == 0;

		public Animator boundAnimator => _animator;

		protected override bool automaticallyRefreshes => (byte)(0) != 0;

		private static StoryFlowAnimationLayerSettings CreateSettings()
		{
			return new StoryFlowAnimationLayerSettings
			{
				weight = 1908845755,
				applyFootIK = ((byte)(0) != 0),
				normalizeOverlappedClipWeights = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
			};
		}

		internal bool EnsureGraphBuilt()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((!((StoryFlowObjectAnimationGraphRuntime)(this)).EnsureAnimator()) ? 4 : 0);
					break;
				default:
					num = (((StoryFlowPlayableGraphRuntimeBase)(this)).hasGraph ? 3 : 2);
					break;
				case 0:
					return ((StoryFlowPlayableGraphRuntimeBase)(this)).EnsurePlayableGraph((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow ObjectAnimation Graph - "), (string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name))));
				}
			}
		}

		internal bool HasValidPose()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((StoryFlowAnimationTransitionMixerChain)(_chain)).activeClipCount > 0;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!((StoryFlowPlayableGraphRuntimeBase)(this)).hasGraph) ? 0 : 2);
			}
		}

		internal void SetStablePose(IList<StoryFlowAnimationClipState> states)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowObjectAnimationGraphRuntime)(this)).EnsureGraphBuilt())
					{
						return;
					}
					break;
				case 1:
					((StoryFlowAnimationTransitionMixerChain)(_chain)).SetStablePose((((StoryFlowPlayableGraphRuntimeBase)(this)).graph), (IList<StoryFlowAnimationClipState>)(states), (StoryFlowObjectAnimationGraphRuntime.CreateSettings()));
					((StoryFlowObjectAnimationGraphRuntime)(this)).RebindOutput();
					return;
				}
				num = 1;
			}
		}

		internal void BeginTransitionTo(IList<StoryFlowAnimationClipState> targetStates)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowObjectAnimationGraphRuntime)(this)).EnsureGraphBuilt())
					{
						return;
					}
					break;
				case 0:
					((StoryFlowAnimationTransitionMixerChain)(_chain)).BeginTransitionTo((((StoryFlowPlayableGraphRuntimeBase)(this)).graph), (IList<StoryFlowAnimationClipState>)(targetStates), (StoryFlowObjectAnimationGraphRuntime.CreateSettings()));
					((StoryFlowObjectAnimationGraphRuntime)(this)).RebindOutput();
					return;
				}
				num = 0;
			}
		}

		internal void UpdateTransitionTarget(IList<StoryFlowAnimationClipState> targetStates)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowObjectAnimationGraphRuntime)(this)).EnsureGraphBuilt())
					{
						return;
					}
					break;
				case 0:
					((StoryFlowAnimationTransitionMixerChain)(_chain)).UpdateActiveTarget((((StoryFlowPlayableGraphRuntimeBase)(this)).graph), (IList<StoryFlowAnimationClipState>)(targetStates), (StoryFlowObjectAnimationGraphRuntime.CreateSettings()));
					return;
				}
				num = 0;
			}
		}

		internal void SetTransitionWeight(float weight)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowObjectAnimationGraphRuntime)(this)).EnsureGraphBuilt())
					{
						return;
					}
					break;
				case 0:
					((StoryFlowAnimationTransitionMixerChain)(_chain)).SetActiveTransitionWeight((weight));
					return;
				}
				num = 0;
			}
		}

		internal void ClearPose()
		{
			((StoryFlowAnimationTransitionMixerChain)(_chain)).Clear();
		}

		internal void EvaluateFrame()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryFlowPlayableGraphRuntimeBase)(this)).EvaluatePlayableGraph((1913848805));
					return;
				}
				if (((StoryFlowPlayableGraphRuntimeBase)(this)).hasGraph)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		internal void GetDebugClipSnapshots(List<StoryFlowAnimationClipDebugSnapshot> results)
		{
			((StoryFlowAnimationTransitionMixerChain)(_chain)).GetDebugClipSnapshots((List<StoryFlowAnimationClipDebugSnapshot>)(results));
		}

		internal void GetDebugTransitionSnapshots(List<StoryFlowAnimationTransitionDebugSnapshot> results)
		{
			((StoryFlowAnimationTransitionMixerChain)(_chain)).GetDebugTransitionSnapshots((List<StoryFlowAnimationTransitionDebugSnapshot>)(results));
		}

		protected unsafe override void OnPlayableGraphCreated(PlayableGraph playableGraph)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					StoryFlowAnimationTransitionMixerChain chain = _chain;
					StoryFlowAnimationGraphBuildContext storyFlowAnimationGraphBuildContext = new StoryFlowAnimationGraphBuildContext(playableGraph, _animator, null);
					((StoryFlowAnimationTransitionMixerChain)(chain)).Build(in *(StoryFlowAnimationGraphBuildContext*)((UIntPtr)(&storyFlowAnimationGraphBuildContext)));
					if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				}
				case 0:
					_output = StoryFlowSequencerAnimationApi.CreateAnimationOutput((playableGraph), (string)("ObjectAnimation"), (Animator)(_animator));
					((StoryFlowObjectAnimationGraphRuntime)(this)).RebindOutput();
					return;
				}
				num = 0;
			}
		}

		protected override void OnPlayableGraphDestroyed()
		{
			((StoryFlowAnimationTransitionMixerChain)(_chain)).Clear();
			_output = default;
		}

		private void RebindOutput()
		{
						goto __obf_state_179_default;
			__obf_state_179_2:
				if ((((StoryFlowAnimationTransitionMixerChain)(_chain)).outputPlayable).IsValid())
				{
					goto __obf_state_179_0;
				}
				return;
			__obf_state_179_0:
				StoryFlowSequencerAnimationApi.SetOutputSourcePlayable((_output), (((StoryFlowAnimationTransitionMixerChain)(_chain)).outputPlayable));
				return;
			__obf_state_179_default:
				if (((StoryFlowPlayableGraphRuntimeBase)(this)).hasGraph)
				{
					goto __obf_state_179_2;
				}
				return;


		}

		private bool EnsureAnimator()
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0095;
				case 2:
					_animator = ((UnityEngine.Component)(this)).GetComponent<Animator>();
					goto IL_0095;
				case 8:
					_animator = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<Animator>();
					goto IL_00d7;
				case 6:
					num = ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null) ? 4 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_00d7;
				case 7:
					((Behaviour)(_animator)).enabled = (((byte)(1))) != 0;
					goto IL_0151;
				case 3:
					((Animator)(_animator)).cullingMode = (AnimatorCullingMode)(0);
					if (!((Behaviour)(_animator)).enabled)
					{
						num = 7;
						break;
					}
					goto IL_0151;
				case 0:
					{
						return (byte)(1) != 0;
					}
					IL_00d7:
					num = 6;
					break;
					IL_0151:
					num = 0;
					break;
					IL_0095:
					num = 1;
					break;
				}
			}
		}
	}
}
