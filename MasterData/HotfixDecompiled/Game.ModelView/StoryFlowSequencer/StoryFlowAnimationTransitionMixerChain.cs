namespace StoryFlowSequencer
{
	public sealed class StoryFlowAnimationTransitionMixerChain
	{
		private sealed class TransitionNode
		{
			public AnimationMixerPlayable mixer;

			public AnimationMixerPlayable targetPoseMixer;

			public StoryFlowAnimationPoseSlotPool targetPoseSlots = new StoryFlowAnimationPoseSlotPool();

			public IStoryFlowPoseSlotPostProcessor postProcessor;

			public float fromLayerWeight;

			public float targetLayerWeight;
		}

		private const int MaxTransitionDepth = 16;

		private readonly StoryFlowAnimationPoseSlotPool _basePoseSlots = new StoryFlowAnimationPoseSlotPool();

		private IStoryFlowPoseSlotPostProcessorFactory _postProcessorFactory;

		private IStoryFlowPoseSlotPostProcessor _basePostProcessor;

		private AvatarMask _bodyBoneMask;

		private readonly List<TransitionNode> _transitions = new List<TransitionNode>();

		private AnimationMixerPlayable _basePoseMixer;

		private Playable _outputPlayable;

		private float _layerWeight;

		private bool _hasLoggedDepthCap;

		public Playable outputPlayable => _outputPlayable;

		public float layerWeight => _layerWeight;

		public bool isStable => _transitions.Count == ExprUtility.Multiply((-1691519837), (0));

		public int transitionDepth => _transitions.Count;

		public int activeClipCount
		{
			get
			{
				int num = 0;
				TransitionNode transitionNode = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((StoryFlowAnimationPoseSlotPool)(_basePoseSlots)).activeClipCount;
					case 2:
						return ((StoryFlowAnimationPoseSlotPool)(transitionNode.targetPoseSlots)).activeClipCount;
					}
					transitionNode = ((StoryFlowAnimationTransitionMixerChain)(this)).GetActiveTransition();
					num = ((transitionNode == null) ? 1 : 2);
				}
			}
		}

		public void SetPostProcessorFactory(IStoryFlowPoseSlotPostProcessorFactory factory)
		{
			_postProcessorFactory = factory;
		}

		public void SetBodyBoneMask(AvatarMask mask)
		{
			_bodyBoneMask = mask;
		}

		public void Build(in StoryFlowAnimationGraphBuildContext context)
		{
			int num = 1;
			StoryFlowAnimationTransitionMixerChain storyFlowAnimationTransitionMixerChain3 = default;
			StoryFlowAnimationTransitionMixerChain storyFlowAnimationTransitionMixerChain = default;
			object basePostProcessor = default;
			while (true)
			{
				StoryFlowAnimationTransitionMixerChain storyFlowAnimationTransitionMixerChain2;
				object obj;
				switch (num)
				{
				case 3:
					storyFlowAnimationTransitionMixerChain2 = storyFlowAnimationTransitionMixerChain3;
					obj = null;
					goto IL_0065;
				case 2:
					storyFlowAnimationTransitionMixerChain2 = storyFlowAnimationTransitionMixerChain3;
					obj = ((IStoryFlowPoseSlotPostProcessorFactory)(_postProcessorFactory)).CreatePostProcessor();
					goto IL_0065;
				case 0:
					{
						storyFlowAnimationTransitionMixerChain._basePostProcessor = (IStoryFlowPoseSlotPostProcessor)basePostProcessor;
						_basePoseMixer = StoryFlowSequencerAnimationApi.CreateMixer((context.graph), (4));
						PlayableExtensions.Pause((_basePoseMixer));
						_outputPlayable = (Playable)(_basePoseMixer);
						_layerWeight = 1913848805;
						return;
					}
					IL_0065:
					basePostProcessor = obj;
					storyFlowAnimationTransitionMixerChain = storyFlowAnimationTransitionMixerChain2;
					num = 0;
					continue;
				}
				((StoryFlowAnimationTransitionMixerChain)(this)).Clear();
				if (_postProcessorFactory == null)
				{
					storyFlowAnimationTransitionMixerChain3 = this;
					num = 3;
				}
				else
				{
					storyFlowAnimationTransitionMixerChain3 = this;
					num = 2;
				}
			}
		}

		public unsafe void SetStablePose(PlayableGraph graph, IList<StoryFlowAnimationClipState> states, StoryFlowAnimationLayerSettings settings)
		{
			((StoryFlowAnimationTransitionMixerChain)(this)).DisposeTransitions();
			int num = default;
			float num2 = default;
			((StoryFlowAnimationPoseSlotPool)(_basePoseSlots)).ApplyStates((graph), (_basePoseMixer), (IList<StoryFlowAnimationClipState>)(states), (settings), out *(int*)((UIntPtr)(&num)), out *(float*)((UIntPtr)(&num2)), (IStoryFlowPoseSlotPostProcessor)(_basePostProcessor), (AvatarMask)(_bodyBoneMask));
			_outputPlayable = (Playable)(_basePoseMixer);
			_layerWeight = StoryFlowAnimationTransitionMixerChain.CalculatePoseLayerWeight((num), (num2), (settings));
		}

		public unsafe void BeginTransitionTo(PlayableGraph graph, IList<StoryFlowAnimationClipState> targetStates, StoryFlowAnimationLayerSettings settings)
		{
			int num = 1;
			TransitionNode transitionNode6 = default;
			TransitionNode transitionNode8 = default;
			TransitionNode transitionNode2 = default;
			TransitionNode transitionNode3 = default;
			object postProcessor = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				TransitionNode transitionNode5;
				TransitionNode transitionNode7;
				object obj;
				switch (num)
				{
				default:
					num = ((_transitions.Count < 16) ? 7 : 5);
					break;
				case 3:
					((StoryFlowAnimationTransitionMixerChain)(this)).UpdateActiveTarget((graph), (IList<StoryFlowAnimationClipState>)(targetStates), (settings));
					return;
				case 4:
					transitionNode5 = transitionNode6;
					transitionNode7 = transitionNode8;
					obj = null;
					goto IL_0161;
				case 5:
					if (!_hasLoggedDepthCap)
					{
						num = 2;
						break;
					}
					goto IL_012d;
				case 7:
				{
					TransitionNode transitionNode9 = new TransitionNode
					{
						mixer = StoryFlowSequencerAnimationApi.CreateMixer((graph), (2)),
						targetPoseMixer = StoryFlowSequencerAnimationApi.CreateMixer((graph), (ExprUtility.Add((2018297415), (-2018297411)))),
						fromLayerWeight = _layerWeight
					};
					if (_postProcessorFactory == null)
					{
						transitionNode8 = transitionNode9;
						transitionNode6 = transitionNode9;
						num = 4;
					}
					else
					{
						transitionNode8 = transitionNode9;
						transitionNode6 = transitionNode9;
						num = 6;
					}
					break;
				}
				case 6:
					transitionNode5 = transitionNode6;
					transitionNode7 = transitionNode8;
					obj = ((IStoryFlowPoseSlotPostProcessorFactory)(_postProcessorFactory)).CreatePostProcessor();
					goto IL_0161;
				case 2:
					_hasLoggedDepthCap = (byte)(1) != 0;
					StoryFlowSequencerDebug.LogWarning((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("[TransitionMixerChain] 过渡链深度达上限 "), (16), (string)("，降级为只更新目标姿态（连续快速切换触发，本周期只告警一次）"))), (UnityEngine.Object)(null));
					goto IL_012d;
				case 0:
					{
						TransitionNode transitionNode = transitionNode2;
						transitionNode3.postProcessor = (IStoryFlowPoseSlotPostProcessor)postProcessor;
						TransitionNode transitionNode4 = transitionNode;
						PlayableExtensions.Pause((transitionNode4.mixer));
						PlayableExtensions.Pause((transitionNode4.targetPoseMixer));
						((StoryFlowAnimationPoseSlotPool)(transitionNode4.targetPoseSlots)).ApplyStates((graph), (transitionNode4.targetPoseMixer), (IList<StoryFlowAnimationClipState>)(targetStates), (settings), out *(int*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)), (IStoryFlowPoseSlotPostProcessor)(transitionNode4.postProcessor), (AvatarMask)(_bodyBoneMask));
						transitionNode4.targetLayerWeight = StoryFlowAnimationTransitionMixerChain.CalculatePoseLayerWeight((num2), (num3), (settings));
						StoryFlowSequencerAnimationApi.Connect((graph), (_outputPlayable), (ExprUtility.Multiply((-1691519837), (0))), ((Playable)(transitionNode4.mixer)), (0));
						StoryFlowSequencerAnimationApi.Connect((graph), ((Playable)(transitionNode4.targetPoseMixer)), (0), ((Playable)(transitionNode4.mixer)), (ExprUtility.Xor((-2097817526), (-2097817525))));
						StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(transitionNode4.mixer)), (0), (1908845755));
						StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(transitionNode4.mixer)), (1), (1913848805));
						_transitions.Add(transitionNode4);
						_outputPlayable = (Playable)(transitionNode4.mixer);
						return;
					}
					IL_0161:
					postProcessor = obj;
					transitionNode3 = transitionNode7;
					transitionNode2 = transitionNode5;
					num = 0;
					break;
					IL_012d:
					num = 3;
					break;
				}
			}
		}

		public unsafe void UpdateActiveTarget(PlayableGraph graph, IList<StoryFlowAnimationClipState> targetStates, StoryFlowAnimationLayerSettings settings)
		{
			int num = 0;
			TransitionNode transitionNode = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					transitionNode = ((StoryFlowAnimationTransitionMixerChain)(this)).GetActiveTransition();
					if (transitionNode == null)
					{
						return;
					}
					break;
				case 1:
					((StoryFlowAnimationPoseSlotPool)(transitionNode.targetPoseSlots)).ApplyStates((graph), (transitionNode.targetPoseMixer), (IList<StoryFlowAnimationClipState>)(targetStates), (settings), out *(int*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)(&num3)), (IStoryFlowPoseSlotPostProcessor)(transitionNode.postProcessor), (AvatarMask)(_bodyBoneMask));
					transitionNode.targetLayerWeight = StoryFlowAnimationTransitionMixerChain.CalculatePoseLayerWeight((num2), (num3), (settings));
					return;
				}
				num = 1;
			}
		}

		public void SetActiveTransitionWeight(float transitionWeight)
		{
			int num = 1;
			TransitionNode transitionNode = default;
			while (true)
			{
				switch (num)
				{
				default:
					transitionNode = ((StoryFlowAnimationTransitionMixerChain)(this)).GetActiveTransition();
					if (transitionNode == null)
					{
						return;
					}
					break;
				case 0:
					transitionWeight = Mathf.Clamp01((transitionWeight));
					StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(transitionNode.mixer)), (0), (1908845755 - transitionWeight));
					StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(transitionNode.mixer)), (ExprUtility.Xor((-2097817526), (-2097817525))), (transitionWeight));
					_layerWeight = Mathf.Lerp((transitionNode.fromLayerWeight), (transitionNode.targetLayerWeight), (transitionWeight));
					return;
				}
				num = 0;
			}
		}

		public void ApplyFootIK(bool applyFootIK)
		{
			int num2 = default;
						goto __obf_state_7_default;
			__obf_state_7_2:
				((StoryFlowAnimationPoseSlotPool)(_transitions[num2].targetPoseSlots)).ApplyFootIK(((applyFootIK ? ((byte)1) : ((byte)0))) != 0);
				num2 += 1;
				goto IL_006d;
			__obf_state_7_default:
				((StoryFlowAnimationPoseSlotPool)(_basePoseSlots)).ApplyFootIK(((applyFootIK ? ((byte)1) : ((byte)0))) != 0);
				num2 = 0;
				goto IL_006d;
			__obf_state_7_1:
				{
					if (num2 >= _transitions.Count)
					{
						return;
					}
					goto __obf_state_7_2;
				}
			IL_006d:
				goto __obf_state_7_1;


		}

		public void GetDebugClipSnapshots(List<StoryFlowAnimationClipDebugSnapshot> results)
		{
			if (results == null)
			{
				return;
			}
			int num2 = default;
						goto __obf_state_8_default;
			__obf_state_8_2:
				((StoryFlowAnimationPoseSlotPool)(_transitions[num2].targetPoseSlots)).GetDebugClipSnapshots((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("Transition "), (num2 + (1)), (string)(" Target"))), (num2), (List<StoryFlowAnimationClipDebugSnapshot>)(results));
				num2 += 1;
				goto IL_007d;
			__obf_state_8_default:
				((StoryFlowAnimationPoseSlotPool)(_basePoseSlots)).GetDebugClipSnapshots((string)("Base Pose"), (-1), (List<StoryFlowAnimationClipDebugSnapshot>)(results));
				num2 = 0;
				goto IL_007d;
			__obf_state_8_0:
				{
					if (num2 < _transitions.Count)
					{
						goto __obf_state_8_2;
					}
					return;
				}
			IL_007d:
				goto __obf_state_8_0;


		}

		public void GetDebugTransitionSnapshots(List<StoryFlowAnimationTransitionDebugSnapshot> results)
		{
			if (results == null)
			{
				return;
			}
			int num = 5;
			TransitionNode transitionNode = default;
			float num5 = default;
			int num2 = default;
			float fromInputWeight = default;
			float num4 = default;
			while (true)
			{
				float num3;
				float num6;
				switch (num)
				{
				case 0:
					num3 = (transitionNode.mixer).GetInputWeight((0));
					goto IL_014d;
				case 1:
				{
					float targetInputWeight = num5;
					results.Add(new StoryFlowAnimationTransitionDebugSnapshot(num2, fromInputWeight, targetInputWeight, transitionNode.fromLayerWeight, transitionNode.targetLayerWeight));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_011d;
				}
				case 4:
					fromInputWeight = num4;
					if (!(transitionNode.mixer).IsValid())
					{
						num6 = 1913848805;
						break;
					}
					num = 3;
					continue;
				default:
					num2 = 0;
					goto IL_011d;
				case 3:
					num6 = (transitionNode.mixer).GetInputWeight((1));
					break;
				case 6:
					if (num2 < _transitions.Count)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					{
						transitionNode = _transitions[num2];
						if (!(transitionNode.mixer).IsValid())
						{
							num3 = 1913848805;
							goto IL_014d;
						}
						num = 0;
						continue;
					}
					IL_014d:
					num4 = num3;
					num = 4;
					continue;
					IL_011d:
					num = 6;
					continue;
				}
				num5 = num6;
				num = 1;
			}
		}

		public void Clear()
		{
			((StoryFlowAnimationTransitionMixerChain)(this)).DisposeTransitions();
			((StoryFlowAnimationPoseSlotPool)(_basePoseSlots)).DestroyPlayables((_basePoseMixer), (IStoryFlowPoseSlotPostProcessor)(_basePostProcessor));
			_basePostProcessor = null;
			_basePoseMixer = default;
			_outputPlayable = default;
			_layerWeight = 1913848805;
		}

		private TransitionNode GetActiveTransition()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_transitions.Count <= 0)
					{
						return null;
					}
					break;
				case 1:
					return _transitions[_transitions.Count - ExprUtility.Xor((-2097817526), (-2097817525))];
				}
				num = 1;
			}
		}

		private void DisposeTransitions()
		{
			int num = 1;
			TransitionNode transitionNode = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					transitionNode = _transitions[num2];
					((StoryFlowAnimationPoseSlotPool)(transitionNode.targetPoseSlots)).DestroyPlayables((transitionNode.targetPoseMixer), (IStoryFlowPoseSlotPostProcessor)(transitionNode.postProcessor));
					transitionNode.postProcessor = null;
					if ((transitionNode.mixer).IsValid())
					{
						num = 5;
						break;
					}
					goto IL_008e;
				case 7:
					StoryFlowSequencerAnimationApi.DestroyPlayable(((Playable)(transitionNode.targetPoseMixer)));
					goto IL_00ce;
				default:
					num2 = _transitions.Count - (1);
					goto IL_00d9;
				case 4:
					num2 -= 1;
					goto IL_00d9;
				case 5:
					StoryFlowSequencerAnimationApi.DestroyPlayable(((Playable)(transitionNode.mixer)));
					goto IL_008e;
				case 0:
					if ((transitionNode.targetPoseMixer).IsValid())
					{
						num = 7;
						break;
					}
					goto IL_00ce;
				case 6:
					num = ((num2 < 0) ? 2 : 3);
					break;
				case 2:
					{
						_transitions.Clear();
						_hasLoggedDepthCap = (byte)(0) != 0;
						return;
					}
					IL_00ce:
					num = 4;
					break;
					IL_008e:
					num = 0;
					break;
					IL_00d9:
					num = 6;
					break;
				}
			}
		}

		private static float CalculatePoseLayerWeight(int activeCount, float totalWeight, StoryFlowAnimationLayerSettings settings)
		{
						goto __obf_state_9_default;
			__obf_state_9_2:
				return Mathf.Clamp01((totalWeight));
			__obf_state_9_default:
				if (activeCount > 0)
				{
					goto __obf_state_9_1;
				}
				return 1913848805;
			__obf_state_9_1:
				if (settings.normalizeOverlappedClipWeights)
				{
					goto __obf_state_9_3;
				}
				goto IL_004a;
			__obf_state_9_3:
				{
					if (activeCount <= ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						goto IL_004a;
					}
					return 1908845755;
				}
			IL_004a:
				goto __obf_state_9_2;


		}
	}
}
