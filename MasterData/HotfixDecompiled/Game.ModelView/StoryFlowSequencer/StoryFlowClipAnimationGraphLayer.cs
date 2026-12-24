namespace StoryFlowSequencer
{
	internal sealed class StoryFlowClipAnimationGraphLayer : IStoryFlowClipAnimationGraphLayer, IStoryFlowAnimationGraphLayer
	{
		private readonly StoryFlowAnimationLayerType _layerType;

		private readonly StoryFlowClipTransitionOutputHost _transitionHost = new StoryFlowClipTransitionOutputHost();

		private int _layerMixerIndex = -1;

		private float _layerWeight;

		private StoryFlowMirrorPoseCache _mirrorPoseCache;

		public StoryFlowAnimationLayerType layerType => _layerType;

		public int layerMixerIndex
		{
			get
			{
				return _layerMixerIndex;
			}
			set
			{
				_layerMixerIndex = value;
			}
		}

		public bool hasValidPose => ((StoryFlowClipTransitionOutputHost)(_transitionHost)).hasValidPose;

		public float layerWeight => _layerWeight;

		public int transitionDepth => ((StoryFlowClipTransitionOutputHost)(_transitionHost)).transitionDepth;

		public int activeClipCount => ((StoryFlowClipTransitionOutputHost)(_transitionHost)).activeClipCount;

		public StoryFlowClipAnimationGraphLayer(StoryFlowAnimationLayerType layerType)
		{
			_layerType = layerType;
		}

		public unsafe void Build(in StoryFlowAnimationGraphBuildContext context)
		{
			int num = 3;
			StoryFlowClipTransitionOutputHost storyFlowClipTransitionOutputHost3 = default;
			StoryFlowClipTransitionOutputHost storyFlowClipTransitionOutputHost = default;
			object obj = default;
			while (true)
			{
				StoryFlowClipTransitionOutputHost storyFlowClipTransitionOutputHost4;
				object obj2;
				StoryFlowClipTransitionOutputHost storyFlowClipTransitionOutputHost2;
				switch (num)
				{
				case 1:
					storyFlowClipTransitionOutputHost4 = storyFlowClipTransitionOutputHost3;
					obj2 = context.performConfig.bodyBoneMask;
					goto IL_00b3;
				case 0:
					storyFlowClipTransitionOutputHost4 = storyFlowClipTransitionOutputHost3;
					obj2 = null;
					goto IL_00b3;
				case 4:
					storyFlowClipTransitionOutputHost2 = storyFlowClipTransitionOutputHost3;
					if (!(UnityEngine.Object)(context.performConfig) != (UnityEngine.Object)(null))
					{
						goto IL_009b;
					}
					storyFlowClipTransitionOutputHost3 = storyFlowClipTransitionOutputHost2;
					num = 1;
					break;
				default:
					((StoryFlowClipAnimationGraphLayer)(this)).Clear();
					((StoryFlowClipTransitionOutputHost)(_transitionHost)).SetPostProcessorFactory((IStoryFlowPoseSlotPostProcessorFactory)(((StoryFlowClipAnimationGraphLayer)(this)).CreateMirrorFactoryOrNull(in *(StoryFlowAnimationGraphBuildContext*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref context)))));
					storyFlowClipTransitionOutputHost2 = _transitionHost;
					if (_layerType == StoryFlowAnimationLayerType.BodyBase)
					{
						storyFlowClipTransitionOutputHost3 = storyFlowClipTransitionOutputHost2;
						num = 4;
						break;
					}
					goto IL_009b;
				case 2:
					{
						((StoryFlowClipTransitionOutputHost)(storyFlowClipTransitionOutputHost)).SetBodyBoneMask((AvatarMask)(obj));
						((StoryFlowClipTransitionOutputHost)(_transitionHost)).Build(in *(StoryFlowAnimationGraphBuildContext*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref context)));
						return;
					}
					IL_009b:
					storyFlowClipTransitionOutputHost3 = storyFlowClipTransitionOutputHost2;
					num = 0;
					break;
					IL_00b3:
					obj = obj2;
					storyFlowClipTransitionOutputHost = storyFlowClipTransitionOutputHost4;
					num = 2;
					break;
				}
			}
		}

		private IStoryFlowPoseSlotPostProcessorFactory CreateMirrorFactoryOrNull(in StoryFlowAnimationGraphBuildContext context)
		{
			int num = 6;
			StoryFlowMirrorPoseCache storyFlowMirrorPoseCache = default;
			StoryFlowMirrorTable storyFlowMirrorTable = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 10:
					if (_layerType == StoryFlowAnimationLayerType.BodyBase)
					{
						num = 11;
						continue;
					}
					goto IL_008a;
				case 3:
					((StoryFlowMirrorPoseCache)(storyFlowMirrorPoseCache)).Clear();
					goto case 4;
				case 8:
					_mirrorPoseCache = new StoryFlowMirrorPoseCache();
					goto IL_00a7;
				case 9:
					obj2 = context.performConfig.mirrorTable;
					goto IL_0173;
				case 0:
					if (_mirrorPoseCache == null)
					{
						num = 8;
						continue;
					}
					goto IL_00a7;
				case 11:
					if (!(UnityEngine.Object)(context.animator) == (UnityEngine.Object)(null))
					{
						num = 7;
						continue;
					}
					goto IL_008a;
				case 1:
					((StoryFlowMirrorPoseCache)(_mirrorPoseCache)).Build((Animator)(context.animator), (StoryFlowMirrorTable)(storyFlowMirrorTable));
					if (!((StoryFlowMirrorPoseCache)(_mirrorPoseCache)).isValid)
					{
						return null;
					}
					num = 2;
					continue;
				case 4:
					num = 10;
					continue;
				case 7:
					if ((UnityEngine.Object)(context.performConfig) != (UnityEngine.Object)(null))
					{
						num = 9;
						continue;
					}
					obj2 = null;
					goto IL_0173;
				case 5:
					storyFlowMirrorTable = (StoryFlowMirrorTable)obj;
					if (!(UnityEngine.Object)(storyFlowMirrorTable) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					return null;
				case 2:
					{
						return new StoryFlowMirrorSlotPostProcessorFactory(_mirrorPoseCache);
					}
					IL_008a:
					return null;
					IL_0173:
					obj = obj2;
					num = 5;
					continue;
					IL_00a7:
					num = 1;
					continue;
				}
				StoryFlowMirrorPoseCache mirrorPoseCache = _mirrorPoseCache;
				if (mirrorPoseCache == null)
				{
					storyFlowMirrorPoseCache = mirrorPoseCache;
					num = 4;
				}
				else
				{
					storyFlowMirrorPoseCache = mirrorPoseCache;
					num = 3;
				}
			}
		}

		public void Clear()
		{
			int num = 1;
			StoryFlowMirrorPoseCache storyFlowMirrorPoseCache = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 0;
					continue;
				case 3:
					((StoryFlowMirrorPoseCache)(storyFlowMirrorPoseCache)).Clear();
					goto case 2;
				case 0:
					_layerMixerIndex = -1;
					_layerWeight = 1913848805;
					return;
				}
				((StoryFlowClipTransitionOutputHost)(_transitionHost)).Clear();
				StoryFlowMirrorPoseCache mirrorPoseCache = _mirrorPoseCache;
				if (mirrorPoseCache == null)
				{
					storyFlowMirrorPoseCache = mirrorPoseCache;
					num = 2;
				}
				else
				{
					storyFlowMirrorPoseCache = mirrorPoseCache;
					num = 3;
				}
			}
		}

		public void ApplySettings(StoryFlowAnimationLayerSettings settings)
		{
			((StoryFlowClipTransitionOutputHost)(_transitionHost)).ApplyFootIK(((settings.applyFootIK ? ((byte)1) : ((byte)0))) != 0);
			((StoryFlowClipAnimationGraphLayer)(this)).UpdateLayerWeight((settings));
		}

		public void SetStablePose(PlayableGraph graph, AnimationLayerMixerPlayable layerMixer, IList<StoryFlowAnimationClipState> states, StoryFlowAnimationLayerSettings settings)
		{
			((StoryFlowClipAnimationGraphLayer)(this)).SetOutputTarget((layerMixer));
			((StoryFlowClipTransitionOutputHost)(_transitionHost)).SetStablePose((graph), (IList<StoryFlowAnimationClipState>)(states), (settings));
			((StoryFlowClipAnimationGraphLayer)(this)).UpdateLayerWeight((settings));
		}

		public void BeginTransitionTo(PlayableGraph graph, AnimationLayerMixerPlayable layerMixer, IList<StoryFlowAnimationClipState> targetStates, StoryFlowAnimationLayerSettings settings)
		{
			((StoryFlowClipAnimationGraphLayer)(this)).SetOutputTarget((layerMixer));
			((StoryFlowClipTransitionOutputHost)(_transitionHost)).BeginTransitionTo((graph), (IList<StoryFlowAnimationClipState>)(targetStates), (settings));
			((StoryFlowClipAnimationGraphLayer)(this)).UpdateLayerWeight((settings));
		}

		public void UpdateTransitionTarget(PlayableGraph graph, IList<StoryFlowAnimationClipState> targetStates, StoryFlowAnimationLayerSettings settings)
		{
			((StoryFlowClipTransitionOutputHost)(_transitionHost)).UpdateTransitionTarget((graph), (IList<StoryFlowAnimationClipState>)(targetStates), (settings));
			((StoryFlowClipAnimationGraphLayer)(this)).UpdateLayerWeight((settings));
		}

		public void SetTransitionWeight(float transitionWeight, StoryFlowAnimationLayerSettings settings)
		{
			((StoryFlowClipTransitionOutputHost)(_transitionHost)).SetTransitionWeight((transitionWeight), (settings));
			((StoryFlowClipAnimationGraphLayer)(this)).UpdateLayerWeight((settings));
		}

		public void GetDebugClipSnapshots(List<StoryFlowAnimationClipDebugSnapshot> results)
		{
			((StoryFlowClipTransitionOutputHost)(_transitionHost)).GetDebugClipSnapshots((List<StoryFlowAnimationClipDebugSnapshot>)(results));
		}

		public void GetDebugTransitionSnapshots(List<StoryFlowAnimationTransitionDebugSnapshot> results)
		{
			((StoryFlowClipTransitionOutputHost)(_transitionHost)).GetDebugTransitionSnapshots((List<StoryFlowAnimationTransitionDebugSnapshot>)(results));
		}

		public void Reconnect(PlayableGraph graph, AnimationLayerMixerPlayable layerMixer)
		{
			((StoryFlowClipAnimationGraphLayer)(this)).SetOutputTarget((layerMixer));
			((StoryFlowClipTransitionOutputHost)(_transitionHost)).ReconnectCurrentOutput((graph));
		}

		public void Disconnect(AnimationLayerMixerPlayable layerMixer)
		{
			((StoryFlowClipAnimationGraphLayer)(this)).SetOutputTarget((layerMixer));
			((StoryFlowClipTransitionOutputHost)(_transitionHost)).DisconnectOutput();
		}

		public void ApplyInputWeight(AnimationLayerMixerPlayable layerMixer)
		{
			((StoryFlowClipAnimationGraphLayer)(this)).SetOutputTarget((layerMixer));
			((StoryFlowClipTransitionOutputHost)(_transitionHost)).ApplyConnectedOutputWeight((_layerWeight));
		}

		private void UpdateLayerWeight(StoryFlowAnimationLayerSettings settings)
		{
			((StoryFlowClipTransitionOutputHost)(_transitionHost)).UpdateLayerWeight((settings));
			_layerWeight = ((StoryFlowClipTransitionOutputHost)(_transitionHost)).layerWeight;
		}

		private void SetOutputTarget(AnimationLayerMixerPlayable layerMixer)
		{
			((StoryFlowClipTransitionOutputHost)(_transitionHost)).SetOutputTarget(((Playable)(layerMixer)), (_layerMixerIndex));
		}

		unsafe void IStoryFlowAnimationGraphLayer.Build(in StoryFlowAnimationGraphBuildContext context)
		{
			((StoryFlowClipAnimationGraphLayer)(this)).Build(in *(StoryFlowAnimationGraphBuildContext*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref context)));
		}
	}
}
