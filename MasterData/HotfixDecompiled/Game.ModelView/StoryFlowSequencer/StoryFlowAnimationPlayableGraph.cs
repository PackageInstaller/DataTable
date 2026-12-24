namespace StoryFlowSequencer
{
	public sealed class StoryFlowAnimationPlayableGraph
	{
		private readonly struct OutputLayerTopology(StoryFlowAnimationLayerSettings settings, bool hasMask)
		{
			public readonly StoryFlowAnimationLayerType layerType = settings.layerType;

			public readonly int priority = settings.priority;

			public readonly bool hasMask = hasMask;
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private readonly struct LayerSettingsOrderComparer : IComparer<StoryFlowAnimationLayerSettings>
		{
			public static readonly LayerSettingsOrderComparer Instance;

			public int Compare(StoryFlowAnimationLayerSettings left, StoryFlowAnimationLayerSettings right)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ExprUtility.Subtract(((int)left.layerType), ((int)right.layerType));
					}
					int num2 = left.priority.CompareTo(right.priority);
					if (num2 == 0)
					{
						num = 1;
						continue;
					}
					return num2;
				}
			}
		}

		private readonly struct LayerMixerWrite(AvatarMask mask, bool isAdditive)
		{
			public readonly AvatarMask mask = mask;

			public readonly bool isAdditive = isAdditive;
		}

		private readonly Dictionary<StoryFlowAnimationLayerType, IStoryFlowAnimationGraphLayer> _graphLayers = new Dictionary<StoryFlowAnimationLayerType, IStoryFlowAnimationGraphLayer>();

		private readonly List<StoryFlowAnimationLayerSettings> _orderedLayerSettings = new List<StoryFlowAnimationLayerSettings>();

		private readonly List<StoryFlowAnimationLayerType> _persistentOutputLayerTypes = new List<StoryFlowAnimationLayerType>();

		private readonly List<OutputLayerTopology> _outputTopology = new List<OutputLayerTopology>();

		private readonly List<IStoryFlowAnimationGraphLayer> _orderedOutputLayers = new List<IStoryFlowAnimationGraphLayer>();

		private readonly Dictionary<int, LayerMixerWrite> _layerMixerWrites = new Dictionary<int, LayerMixerWrite>();

		private PlayableGraph _graph;

		private AnimationPlayableOutput _output;

		private AnimationLayerMixerPlayable _layerMixer;

		private AnimatorControllerPlayable _controllerPlayable;

		private bool _hasControllerLayer;

		private Animator _animator;

		private StoryFlowAnimationPlayableGraphSettings _settings;

		private bool _outputHasControllerLayer;

		public unsafe bool isValid => ((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid();

		public int debugLayerCount => _orderedOutputLayers.Count;

		public StoryFlowAnimationPlayableGraph()
		{
			StoryFlowAnimationGraphLayerRegistry.CreateGraphLayers((Dictionary<StoryFlowAnimationLayerType, IStoryFlowAnimationGraphLayer>)(_graphLayers));
		}

		public void Build(Animator animator, StoryFlowAnimationPlayableGraphSettings settings)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((StoryFlowAnimationPlayableGraph)(this)).Destroy();
					_animator = animator;
					_settings = settings;
					if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((StoryFlowAnimationPlayableGraph)(this)).CreateGraph();
					((StoryFlowAnimationPlayableGraph)(this)).BuildGraphLayers();
					((StoryFlowAnimationPlayableGraph)(this)).ResolveOutputLayerAvailability();
					((StoryFlowAnimationPlayableGraph)(this)).RefreshOrderedLayerSettings();
					((StoryFlowAnimationPlayableGraph)(this)).BuildOutputLayers();
					StoryFlowSequencerAnimationApi.PlayGraph((_graph));
					return;
				}
				num = 1;
			}
		}

		private void CreateGraph()
		{
			int num = 3;
			object obj = default;
			while (true)
			{
				string text2;
				switch (num)
				{
				case 1:
					if (!(UnityEngine.Object)(((UnityEngine.Component)(_animator)).gameObject) != (UnityEngine.Object)(null))
					{
						goto IL_0055;
					}
					num = 0;
					break;
				default:
					if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0055;
				case 0:
					text2 = ((UnityEngine.Object)(((UnityEngine.Component)(_animator)).gameObject)).name;
					goto IL_008d;
				case 2:
					{
						string text = (string)obj;
						_graph = StoryFlowSequencerAnimationApi.CreateGraph((string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow Character Animation Graph - "), (string)(text))));
						StoryFlowSequencerAnimationApi.SetGraphTimeUpdateMode((_graph), (DirectorUpdateMode)(3));
						_output = StoryFlowSequencerAnimationApi.CreateAnimationOutput((_graph), (string)(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)("StoryFlow Character Animation - "), (string)(text))), (Animator)(_animator));
						return;
					}
					IL_008d:
					obj = text2;
					num = 2;
					break;
					IL_0055:
					text2 = "<No Animator>";
					goto IL_008d;
				}
			}
		}

		private unsafe void BuildGraphLayers()
		{
			switch (0)
			{
			default:
			{
				StoryFlowAnimationGraphBuildContext storyFlowAnimationGraphBuildContext = new StoryFlowAnimationGraphBuildContext(_graph, _animator, StoryFlowCharacterPerformConfigProvider.GetPerformConfig());
				Dictionary<StoryFlowAnimationLayerType, IStoryFlowAnimationGraphLayer>.ValueCollection.Enumerator enumerator = _graphLayers.Values.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((IStoryFlowAnimationGraphLayer)(enumerator.Current)).Build(in *(StoryFlowAnimationGraphBuildContext*)((UIntPtr)(&storyFlowAnimationGraphBuildContext)));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private void ResolveOutputLayerAvailability()
		{
			int num = 2;
			StoryFlowAnimationPlayableGraph storyFlowAnimationPlayableGraph3 = default;
			StoryFlowAnimationPlayableGraph storyFlowAnimationPlayableGraph = default;
			int hasControllerLayer = default;
			while (true)
			{
				StoryFlowAnimationPlayableGraph storyFlowAnimationPlayableGraph2;
				int num2;
				switch (num)
				{
				case 1:
					storyFlowAnimationPlayableGraph2 = storyFlowAnimationPlayableGraph3;
					num2 = ((UnityEngine.Object)(((Animator)(_animator)).runtimeAnimatorController) != (UnityEngine.Object)(null) ? 1 : 0);
					goto IL_007a;
				case 3:
					storyFlowAnimationPlayableGraph2 = storyFlowAnimationPlayableGraph3;
					num2 = 0;
					goto IL_007a;
				case 0:
					{
						storyFlowAnimationPlayableGraph._hasControllerLayer = (byte)hasControllerLayer != 0;
						return;
					}
					IL_007a:
					hasControllerLayer = num2;
					storyFlowAnimationPlayableGraph = storyFlowAnimationPlayableGraph2;
					num = 0;
					continue;
				}
				if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
				{
					storyFlowAnimationPlayableGraph3 = this;
					num = 1;
				}
				else
				{
					storyFlowAnimationPlayableGraph3 = this;
					num = 3;
				}
			}
		}

		public unsafe void SetSettings(StoryFlowAnimationPlayableGraphSettings settings)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryFlowAnimationPlayableGraph)(this)).RebuildOutputLayers();
					return;
				case 4:
					_settings = settings;
					return;
				default:
					num = (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid() ? 1 : 4);
					break;
				case 1:
				{
					((StoryFlowAnimationPlayableGraph)(this)).ResolveOutputLayerAvailability();
					((StoryFlowAnimationPlayableGraph)(this)).CollectOrderedLayerSettings((settings), (List<StoryFlowAnimationLayerSettings>)(_orderedLayerSettings));
					bool flag = ((StoryFlowAnimationPlayableGraph)(this)).ShouldRebuildOutputLayers((settings));
					_settings = settings;
					num = (flag ? 0 : 3);
					break;
				}
				case 3:
					((StoryFlowAnimationPlayableGraph)(this)).ApplyLayerSettings();
					return;
				}
			}
		}

		private bool ShouldRebuildOutputLayers(StoryFlowAnimationPlayableGraphSettings settings)
		{
			int num = 11;
			int num2 = default;
			StoryFlowAnimationLayerSettings storyFlowAnimationLayerSettings = default;
			OutputLayerTopology outputLayerTopology = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_outputHasControllerLayer == _hasControllerLayer)
					{
						num = 1;
						break;
					}
					goto IL_0090;
				case 4:
					num = ((num2 < _orderedLayerSettings.Count) ? 8 : 5);
					break;
				case 2:
					if (storyFlowAnimationLayerSettings.priority == outputLayerTopology.priority)
					{
						num = 6;
						break;
					}
					goto IL_0142;
				case 9:
					return (byte)(0) != 0;
				default:
					num = ((!(_layerMixer).IsValid()) ? 9 : 0);
					break;
				case 7:
					num2 += 1;
					goto IL_00fc;
				case 12:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 8:
					storyFlowAnimationLayerSettings = _orderedLayerSettings[num2];
					outputLayerTopology = _outputTopology[num2];
					if (storyFlowAnimationLayerSettings.layerType == outputLayerTopology.layerType)
					{
						num = 2;
						break;
					}
					goto IL_0142;
				case 10:
					num2 = 0;
					goto IL_00fc;
				case 1:
					if (_outputTopology.Count == _orderedLayerSettings.Count)
					{
						num = 10;
						break;
					}
					goto IL_0090;
				case 6:
					if ((UnityEngine.Object)(StoryFlowAnimationPlayableGraph.ResolveLayerMask((settings), (storyFlowAnimationLayerSettings))) != (UnityEngine.Object)(null) == outputLayerTopology.hasMask)
					{
						num = 7;
						break;
					}
					goto IL_0142;
				case 3:
					return (byte)(1) != 0;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_0090:
					num = 12;
					break;
					IL_0142:
					num = 3;
					break;
					IL_00fc:
					num = 4;
					break;
				}
			}
		}

		public unsafe void SetEyesOverride(AnimationClip clip, float frameTime, float weight)
		{
			StoryFlowEyesOverrideGraphLayer storyFlowEyesOverrideGraphLayer = default;
			IStoryFlowAnimationGraphLayer value = default;
						goto __obf_state_23_default;
			__obf_state_23_1:
				((StoryFlowEyesOverrideGraphLayer)(storyFlowEyesOverrideGraphLayer)).SetOverride((_layerMixer), (AnimationClip)(clip), (frameTime), (weight));
				return;
			__obf_state_23_3:
				storyFlowEyesOverrideGraphLayer = value as StoryFlowEyesOverrideGraphLayer;
				if (storyFlowEyesOverrideGraphLayer != null)
				{
					goto __obf_state_23_1;
				}
				return;
			__obf_state_23_default:
				if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid())
				{
					goto __obf_state_23_2;
				}
				return;
			__obf_state_23_2:
				if (_graphLayers.TryGetValue((StoryFlowAnimationLayerType)7, out value))
				{
					goto __obf_state_23_3;
				}
				return;


		}

		public unsafe bool HasValidLayerPose(StoryFlowAnimationLayerType layerType)
		{
			int num = 5;
			IStoryFlowClipAnimationGraphLayer storyFlowClipAnimationGraphLayer = default;
			IStoryFlowClipAnimationGraphLayerRouter storyFlowClipAnimationGraphLayerRouter = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid()) ? 1 : 3);
					break;
				case 2:
					return ((IStoryFlowAnimationGraphLayer)(storyFlowClipAnimationGraphLayer)).hasValidPose;
				case 6:
					num = ((!((StoryFlowAnimationPlayableGraph)(this)).TryGetClipLayerRouter((StoryFlowAnimationLayerType)((int)layerType), out *(IStoryFlowClipAnimationGraphLayerRouter*)((UIntPtr)(&storyFlowClipAnimationGraphLayerRouter)))) ? 4 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 3:
					num = (((StoryFlowAnimationPlayableGraph)(this)).TryGetClipGraphLayer((StoryFlowAnimationLayerType)((int)layerType), out *(IStoryFlowClipAnimationGraphLayer*)((UIntPtr)(&storyFlowClipAnimationGraphLayer))) ? 2 : 6);
					break;
				case 0:
					return ((IStoryFlowClipAnimationGraphLayerRouter)(storyFlowClipAnimationGraphLayerRouter)).HasValidClipLayerPose((StoryFlowAnimationLayerType)((int)layerType));
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public bool TryApplyFrameDrivenLayerFrame(StoryFlowResolvedAnimationLayerFrame frame)
		{
			IStoryFlowFrameDrivenGraphLayer storyFlowFrameDrivenGraphLayer = default;
			IStoryFlowAnimationGraphLayer value = default;
						goto __obf_state_24_default;
			__obf_state_24_0:
				storyFlowFrameDrivenGraphLayer = value as IStoryFlowFrameDrivenGraphLayer;
				if (storyFlowFrameDrivenGraphLayer == null)
				{
					goto IL_0065;
				}
				goto __obf_state_24_3;
			__obf_state_24_1:
				return (byte)(0) != 0;
			__obf_state_24_default:
				if (_graphLayers.TryGetValue(frame.layerType, out value))
				{
					goto __obf_state_24_0;
				}
				goto IL_0065;
			__obf_state_24_3:
				{
					((IStoryFlowFrameDrivenGraphLayer)(storyFlowFrameDrivenGraphLayer)).ApplyFrame((_graph), (_layerMixer), (frame), (((StoryFlowAnimationPlayableGraph)(this)).GetLayerSettings((StoryFlowAnimationLayerType)((int)frame.layerType))));
					return (byte)(1) != 0;
				}
			IL_0065:
				goto __obf_state_24_1;


		}

		public unsafe void SetLayerPoseStates(StoryFlowAnimationLayerType layerType, IList<StoryFlowAnimationClipState> states)
		{
			int num = 0;
			IStoryFlowClipAnimationGraphLayerRouter storyFlowClipAnimationGraphLayerRouter = default;
			StoryFlowAnimationLayerSettings storyFlowAnimationLayerSettings = default;
			IStoryFlowClipAnimationGraphLayer storyFlowClipAnimationGraphLayer = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((IStoryFlowClipAnimationGraphLayerRouter)(storyFlowClipAnimationGraphLayerRouter)).SetClipLayerStablePose((StoryFlowAnimationLayerType)((int)layerType), (_graph), (_layerMixer), (IList<StoryFlowAnimationClipState>)(states), (storyFlowAnimationLayerSettings));
					return;
				case 3:
					((IStoryFlowClipAnimationGraphLayer)(storyFlowClipAnimationGraphLayer)).SetStablePose((_graph), (_layerMixer), (IList<StoryFlowAnimationClipState>)(states), (storyFlowAnimationLayerSettings));
					return;
				default:
					storyFlowAnimationLayerSettings = ((StoryFlowAnimationPlayableGraph)(this)).GetLayerSettings((StoryFlowAnimationLayerType)((int)layerType));
					num = (((StoryFlowAnimationPlayableGraph)(this)).TryGetClipGraphLayer((StoryFlowAnimationLayerType)((int)layerType), out *(IStoryFlowClipAnimationGraphLayer*)((UIntPtr)(&storyFlowClipAnimationGraphLayer))) ? 3 : 1);
					break;
				case 1:
					if (((StoryFlowAnimationPlayableGraph)(this)).TryGetClipLayerRouter((StoryFlowAnimationLayerType)((int)layerType), out *(IStoryFlowClipAnimationGraphLayerRouter*)((UIntPtr)(&storyFlowClipAnimationGraphLayerRouter))))
					{
						num = 2;
						break;
					}
					return;
				}
			}
		}

		public unsafe void BeginLayerTransitionTo(StoryFlowAnimationLayerType layerType, IList<StoryFlowAnimationClipState> targetStates)
		{
			int num = 0;
			IStoryFlowClipAnimationGraphLayerRouter storyFlowClipAnimationGraphLayerRouter = default;
			StoryFlowAnimationLayerSettings storyFlowAnimationLayerSettings = default;
			IStoryFlowClipAnimationGraphLayer storyFlowClipAnimationGraphLayer = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((IStoryFlowClipAnimationGraphLayerRouter)(storyFlowClipAnimationGraphLayerRouter)).BeginClipLayerTransitionTo((StoryFlowAnimationLayerType)((int)layerType), (_graph), (_layerMixer), (IList<StoryFlowAnimationClipState>)(targetStates), (storyFlowAnimationLayerSettings));
					return;
				default:
					storyFlowAnimationLayerSettings = ((StoryFlowAnimationPlayableGraph)(this)).GetLayerSettings((StoryFlowAnimationLayerType)((int)layerType));
					num = (((StoryFlowAnimationPlayableGraph)(this)).TryGetClipGraphLayer((StoryFlowAnimationLayerType)((int)layerType), out *(IStoryFlowClipAnimationGraphLayer*)((UIntPtr)(&storyFlowClipAnimationGraphLayer))) ? 1 : 2);
					break;
				case 1:
					((IStoryFlowClipAnimationGraphLayer)(storyFlowClipAnimationGraphLayer)).BeginTransitionTo((_graph), (_layerMixer), (IList<StoryFlowAnimationClipState>)(targetStates), (storyFlowAnimationLayerSettings));
					return;
				case 2:
					if (((StoryFlowAnimationPlayableGraph)(this)).TryGetClipLayerRouter((StoryFlowAnimationLayerType)((int)layerType), out *(IStoryFlowClipAnimationGraphLayerRouter*)((UIntPtr)(&storyFlowClipAnimationGraphLayerRouter))))
					{
						num = 3;
						break;
					}
					return;
				}
			}
		}

		public unsafe void UpdateLayerTransitionTarget(StoryFlowAnimationLayerType layerType, IList<StoryFlowAnimationClipState> targetStates)
		{
			int num = 0;
			IStoryFlowClipAnimationGraphLayerRouter storyFlowClipAnimationGraphLayerRouter = default;
			StoryFlowAnimationLayerSettings storyFlowAnimationLayerSettings = default;
			IStoryFlowClipAnimationGraphLayer storyFlowClipAnimationGraphLayer = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((IStoryFlowClipAnimationGraphLayerRouter)(storyFlowClipAnimationGraphLayerRouter)).UpdateClipLayerTransitionTarget((StoryFlowAnimationLayerType)((int)layerType), (_graph), (IList<StoryFlowAnimationClipState>)(targetStates), (storyFlowAnimationLayerSettings));
					return;
				default:
					storyFlowAnimationLayerSettings = ((StoryFlowAnimationPlayableGraph)(this)).GetLayerSettings((StoryFlowAnimationLayerType)((int)layerType));
					num = (((StoryFlowAnimationPlayableGraph)(this)).TryGetClipGraphLayer((StoryFlowAnimationLayerType)((int)layerType), out *(IStoryFlowClipAnimationGraphLayer*)((UIntPtr)(&storyFlowClipAnimationGraphLayer))) ? 2 : 1);
					break;
				case 1:
					if (((StoryFlowAnimationPlayableGraph)(this)).TryGetClipLayerRouter((StoryFlowAnimationLayerType)((int)layerType), out *(IStoryFlowClipAnimationGraphLayerRouter*)((UIntPtr)(&storyFlowClipAnimationGraphLayerRouter))))
					{
						num = 3;
						break;
					}
					return;
				case 2:
					((IStoryFlowClipAnimationGraphLayer)(storyFlowClipAnimationGraphLayer)).UpdateTransitionTarget((_graph), (IList<StoryFlowAnimationClipState>)(targetStates), (storyFlowAnimationLayerSettings));
					return;
				}
			}
		}

		public unsafe void SetLayerTransitionWeight(StoryFlowAnimationLayerType layerType, float transitionWeight)
		{
			int num = 2;
			IStoryFlowClipAnimationGraphLayer storyFlowClipAnimationGraphLayer = default;
			StoryFlowAnimationLayerSettings storyFlowAnimationLayerSettings = default;
			IStoryFlowClipAnimationGraphLayerRouter storyFlowClipAnimationGraphLayerRouter = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((IStoryFlowClipAnimationGraphLayer)(storyFlowClipAnimationGraphLayer)).SetTransitionWeight((transitionWeight), (storyFlowAnimationLayerSettings));
					return;
				default:
					storyFlowAnimationLayerSettings = ((StoryFlowAnimationPlayableGraph)(this)).GetLayerSettings((StoryFlowAnimationLayerType)((int)layerType));
					num = (((StoryFlowAnimationPlayableGraph)(this)).TryGetClipGraphLayer((StoryFlowAnimationLayerType)((int)layerType), out *(IStoryFlowClipAnimationGraphLayer*)((UIntPtr)(&storyFlowClipAnimationGraphLayer))) ? 3 : 0);
					break;
				case 0:
					if (((StoryFlowAnimationPlayableGraph)(this)).TryGetClipLayerRouter((StoryFlowAnimationLayerType)((int)layerType), out *(IStoryFlowClipAnimationGraphLayerRouter*)((UIntPtr)(&storyFlowClipAnimationGraphLayerRouter))))
					{
						num = 1;
						break;
					}
					return;
				case 1:
					((IStoryFlowClipAnimationGraphLayerRouter)(storyFlowClipAnimationGraphLayerRouter)).SetClipLayerTransitionWeight((StoryFlowAnimationLayerType)((int)layerType), (transitionWeight), (storyFlowAnimationLayerSettings));
					return;
				}
			}
		}

		public unsafe void Evaluate(float deltaTime = 0f)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid())
					{
						return;
					}
					break;
				case 1:
					((StoryFlowAnimationPlayableGraph)(this)).ApplyLayerWeights();
					StoryFlowSequencerAnimationApi.Evaluate((_graph), (deltaTime));
					return;
				}
				num = 1;
			}
		}

		public void GetDebugLayerSnapshots(List<StoryFlowAnimationGraphLayerDebugSnapshot> results)
		{
			if (results == null)
			{
				return;
			}
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					results.Add(new StoryFlowAnimationGraphLayerDebugSnapshot(_orderedOutputLayers[num2]));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				default:
					results.Clear();
					num2 = 0;
					break;
				case 2:
					if (num2 < _orderedOutputLayers.Count)
					{
						num = 0;
						continue;
					}
					return;
				}
				num = 2;
			}
		}

		public unsafe void Destroy()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					StoryFlowSequencerAnimationApi.DestroyGraph((_graph));
					goto IL_0050;
				default:
					if (((PlayableGraph*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _graph)))->IsValid())
					{
						num = 0;
						break;
					}
					goto IL_0050;
				case 2:
					{
						Dictionary<StoryFlowAnimationLayerType, IStoryFlowAnimationGraphLayer>.ValueCollection.Enumerator enumerator = _graphLayers.Values.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0094:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0071;
									}
									((IStoryFlowAnimationGraphLayer)(enumerator.Current)).Clear();
									goto IL_0094;
									continue;
									end_IL_0071:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						}
						_orderedLayerSettings.Clear();
						_persistentOutputLayerTypes.Clear();
						_outputTopology.Clear();
						_orderedOutputLayers.Clear();
						((StoryFlowAnimationPlayableGraph)(this)).InvalidateLayerMixerWriteCache();
						_outputHasControllerLayer = (byte)(0) != 0;
						_hasControllerLayer = (byte)(0) != 0;
						_animator = null;
						_settings = default;
						_graph = default;
						_output = default;
						_layerMixer = default;
						_controllerPlayable = default;
						return;
					}
					IL_0050:
					num = 2;
					break;
				}
			}
		}

		private void BuildOutputLayers()
		{
			int num = 5;
			int num6 = default;
			int num4 = default;
			IStoryFlowAnimationGraphLayer value = default;
			int num3 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 8:
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02e0;
				case 1:
					num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0271;
				case 6:
					_controllerPlayable = StoryFlowSequencerAnimationApi.CreateAnimatorControllerPlayable((_graph), (RuntimeAnimatorController)(((Animator)(_animator)).runtimeAnimatorController));
					StoryFlowSequencerAnimationApi.Connect((_graph), ((Playable)(_controllerPlayable)), (ExprUtility.Multiply((-1691519837), (0))), ((Playable)(_layerMixer)), (num4));
					StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(_layerMixer)), (num4), (1908845755));
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_024f;
				case 10:
				{
					StoryFlowAnimationLayerSettings storyFlowAnimationLayerSettings = _orderedLayerSettings[num6];
					if (_graphLayers.TryGetValue(storyFlowAnimationLayerSettings.layerType, out value) && value != null)
					{
						num = 3;
						break;
					}
					goto IL_0243;
				}
				case 2:
					num = ((num6 >= _orderedLayerSettings.Count) ? 7 : 10);
					break;
				case 3:
					((IStoryFlowAnimationGraphLayer)(value)).layerMixerIndex = (num4);
					((IStoryFlowAnimationGraphLayer)(value)).Reconnect((_graph), (_layerMixer));
					StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(_layerMixer)), (((IStoryFlowAnimationGraphLayer)(value)).layerMixerIndex), (1913848805));
					_orderedOutputLayers.Add(value);
					num4 += 1;
					goto IL_0243;
				case 0:
					_orderedOutputLayers.Clear();
					num6 = 0;
					goto IL_0271;
				default:
					((StoryFlowAnimationPlayableGraph)(this)).ResetLayerMixerIndices();
					((StoryFlowAnimationPlayableGraph)(this)).InvalidateLayerMixerWriteCache();
					num = (_hasControllerLayer ? 8 : 9);
					break;
				case 9:
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02e0;
				case 4:
				{
					int num2 = num3 + _orderedLayerSettings.Count;
					_layerMixer = StoryFlowSequencerAnimationApi.CreateLayerMixer((_graph), (num2));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					if (_hasControllerLayer)
					{
						num = 6;
						break;
					}
					goto IL_024f;
				}
				case 7:
					{
						((StoryFlowAnimationPlayableGraph)(this)).ApplyLayerSettings();
						StoryFlowSequencerAnimationApi.SetOutputSourcePlayable((_output), ((Playable)(_layerMixer)));
						((StoryFlowAnimationPlayableGraph)(this)).RememberOutputTopology();
						return;
					}
					IL_0243:
					num = 1;
					break;
					IL_024f:
					num = 0;
					break;
					IL_0271:
					num = 2;
					break;
					IL_02e0:
					num3 = num5;
					num = 4;
					break;
				}
			}
		}

		private void ResetLayerMixerIndices()
		{
			switch (0)
			{
			default:
			{
				Dictionary<StoryFlowAnimationLayerType, IStoryFlowAnimationGraphLayer>.ValueCollection.Enumerator enumerator = _graphLayers.Values.GetEnumerator();
				try
				{
					IStoryFlowAnimationGraphLayer current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								((IStoryFlowAnimationGraphLayer)(current)).layerMixerIndex = (-1);
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		private void RebuildOutputLayers()
		{
			((StoryFlowAnimationPlayableGraph)(this)).DisconnectOutputLayers();
			((StoryFlowAnimationPlayableGraph)(this)).DestroyOutputMixer();
			((StoryFlowAnimationPlayableGraph)(this)).BuildOutputLayers();
		}

		private void DisconnectOutputLayers()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((IStoryFlowAnimationGraphLayer)(_orderedOutputLayers[num2])).Disconnect((_layerMixer));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0061;
				default:
					num2 = 0;
					goto IL_0061;
				case 2:
					num = ((num2 < _orderedOutputLayers.Count) ? 0 : 3);
					break;
				case 3:
					{
						_orderedOutputLayers.Clear();
						return;
					}
					IL_0061:
					num = 2;
					break;
				}
			}
		}

		private void DestroyOutputMixer()
		{
						goto __obf_state_25_default;
			__obf_state_25_default:
				if ((_controllerPlayable).IsValid())
				{
					goto __obf_state_25_1;
				}
				goto IL_0062;
			__obf_state_25_0:
				StoryFlowSequencerAnimationApi.DestroyPlayable(((Playable)(_layerMixer)));
				goto IL_007e;
			__obf_state_25_2:
				if ((_layerMixer).IsValid())
				{
					goto __obf_state_25_0;
				}
				goto IL_007e;
			__obf_state_25_1:
				StoryFlowSequencerAnimationApi.DestroyPlayable(((Playable)(_controllerPlayable)));
				goto IL_0062;
			__obf_state_25_3:
				{
					_controllerPlayable = default;
					_layerMixer = default;
					return;
				}
			IL_0062:
				goto __obf_state_25_2;
			IL_007e:
				goto __obf_state_25_3;


		}

		private void RefreshOrderedLayerSettings()
		{
			((StoryFlowAnimationPlayableGraph)(this)).CollectOrderedLayerSettings((_settings), (List<StoryFlowAnimationLayerSettings>)(_orderedLayerSettings));
		}

		private unsafe void CollectOrderedLayerSettings(StoryFlowAnimationPlayableGraphSettings settings, List<StoryFlowAnimationLayerSettings> results)
		{
			int num = 0;
			int num2 = default;
			StoryFlowAnimationLayerSettings current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 >= _persistentOutputLayerTypes.Count) ? 2 : 1);
					break;
				case 1:
				{
					StoryFlowAnimationLayerType storyFlowAnimationLayerType = _persistentOutputLayerTypes[num2];
					((StoryFlowAnimationPlayableGraph)(this)).AddConfiguredLayerSetting((List<StoryFlowAnimationLayerSettings>)(results), (((StoryFlowAnimationPlayableGraphSettings*)((nint)(&settings)))->GetLayerSettingsOrDefault((StoryFlowAnimationLayerType)((int)storyFlowAnimationLayerType), (StoryFlowAnimationPlayableGraph.CreateDisabledLayerSettings((StoryFlowAnimationLayerType)((int)storyFlowAnimationLayerType))))));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0020;
				}
				default:
					results.Clear();
					StoryFlowAnimationLayerDescriptor.CollectPersistentOutputLayerTypes((List<StoryFlowAnimationLayerType>)(_persistentOutputLayerTypes));
					num2 = 0;
					goto IL_0020;
				case 2:
					{
						Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings>.ValueCollection.Enumerator enumerator = ((StoryFlowAnimationPlayableGraphSettings*)((nint)(&settings)))->GetConfiguredLayerSettings().GetEnumerator();
						try
						{
							while (true)
							{
								IL_0140:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (!_persistentOutputLayerTypes.Contains(current.layerType))
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										((StoryFlowAnimationPlayableGraph)(this)).AddConfiguredLayerSetting((List<StoryFlowAnimationLayerSettings>)(results), (current));
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00e0;
									}
									goto IL_0140;
									continue;
									end_IL_00e0:
									break;
								}
								break;
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						}
						results.Sort(LayerSettingsOrderComparer.Instance);
						return;
					}
					IL_0020:
					num = 3;
					break;
				}
			}
		}

		private void AddConfiguredLayerSetting(List<StoryFlowAnimationLayerSettings> settingsList, StoryFlowAnimationLayerSettings settings)
		{
						goto __obf_state_26_default;
			__obf_state_26_default:
				if (_graphLayers.ContainsKey(settings.layerType))
				{
					goto __obf_state_26_2;
				}
				return;
			__obf_state_26_0:
				settingsList.Add(settings);
				return;
			__obf_state_26_2:
				if (!StoryFlowAnimationPlayableGraph.ContainsLayerSetting((IList<StoryFlowAnimationLayerSettings>)(settingsList), (StoryFlowAnimationLayerType)((int)settings.layerType)))
				{
					goto __obf_state_26_0;
				}
				return;


		}

		private static bool ContainsLayerSetting(IList<StoryFlowAnimationLayerSettings> settingsList, StoryFlowAnimationLayerType layerType)
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += 1;
					goto IL_0081;
				default:
					num2 = 0;
					goto IL_0081;
				case 1:
					return (byte)(1) != 0;
				case 0:
					num = ((settingsList[num2].layerType != layerType) ? 2 : 1);
					break;
				case 3:
					num = ((num2 >= settingsList.Count) ? 4 : 0);
					break;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_0081:
					num = 3;
					break;
				}
			}
		}

		private void RememberOutputTopology()
		{
			int num2 = default;
						goto __obf_state_27_default;
			__obf_state_27_1:
				{
					StoryFlowAnimationLayerSettings storyFlowAnimationLayerSettings = _orderedLayerSettings[num2];
					_outputTopology.Add(new OutputLayerTopology(storyFlowAnimationLayerSettings, (UnityEngine.Object)(((StoryFlowAnimationPlayableGraph)(this)).ResolveLayerMask((storyFlowAnimationLayerSettings))) != (UnityEngine.Object)(null)));
					num2 += 1;
					goto IL_006f;
				}
			__obf_state_27_2:
				if (num2 >= _orderedLayerSettings.Count)
				{
					return;
				}
				goto __obf_state_27_1;
			__obf_state_27_default:
				{
					_outputHasControllerLayer = _hasControllerLayer;
					_outputTopology.Clear();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_006f;
				}
			IL_006f:
				goto __obf_state_27_2;


		}

		private static StoryFlowAnimationLayerSettings CreateDisabledLayerSettings(StoryFlowAnimationLayerType layerType)
		{
			return StoryFlowAnimationLayerDescriptor.CreateDisabledSettings((StoryFlowAnimationLayerType)((int)layerType));
		}

		private void ApplyLayerSettings()
		{
			int num2 = default;
			IStoryFlowAnimationGraphLayer value = default;
			StoryFlowAnimationLayerSettings storyFlowAnimationLayerSettings = default;
						goto __obf_state_28_default;
			__obf_state_28_0:
				if (num2 >= _orderedLayerSettings.Count)
				{
					return;
				}
				goto __obf_state_28_4;
			__obf_state_28_3:
				if (((IStoryFlowAnimationGraphLayer)(value)).layerMixerIndex >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_28_2;
				}
				goto IL_0040;
			__obf_state_28_1:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00f3;
			__obf_state_28_4:
				storyFlowAnimationLayerSettings = _orderedLayerSettings[num2];
				if (_graphLayers.TryGetValue(storyFlowAnimationLayerSettings.layerType, out value) && value != null)
				{
					goto __obf_state_28_3;
				}
				goto IL_0040;
			__obf_state_28_6:
				num2 = 0;
				goto IL_00f3;
			__obf_state_28_2:
				((IStoryFlowAnimationGraphLayer)(value)).ApplySettings((storyFlowAnimationLayerSettings));
				((StoryFlowAnimationPlayableGraph)(this)).ApplyLayerMixerSettings((IStoryFlowAnimationGraphLayer)(value), (storyFlowAnimationLayerSettings));
				goto IL_0040;
			__obf_state_28_default:
				{
					if (!(_layerMixer).IsValid())
					{
						return;
					}
					goto __obf_state_28_6;
				}
			IL_0040:
				goto __obf_state_28_1;
			IL_00f3:
				goto __obf_state_28_0;


		}

		private void ApplyLayerMixerSettings(IStoryFlowAnimationGraphLayer layer, StoryFlowAnimationLayerSettings settings)
		{
			int num2 = default;
			AvatarMask avatarMask = default;
			bool flag = default;
			bool flag2 = default;
			LayerMixerWrite value = default;
						goto __obf_state_29_default;
			__obf_state_29_2:
				StoryFlowSequencerAnimationApi.SetLayerMask((_layerMixer), (num2), (AvatarMask)(avatarMask));
				goto IL_00d7;
			__obf_state_29_3:
				StoryFlowSequencerAnimationApi.SetLayerAdditive((_layerMixer), (num2), ((flag ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0056;
			__obf_state_29_default:
				avatarMask = ((StoryFlowAnimationPlayableGraph)(this)).ResolveLayerMask((settings));
				flag = settings.blendMode == (AnimationBlendMode)(1);
				num2 = ((IStoryFlowAnimationGraphLayer)(layer)).layerMixerIndex;
				flag2 = _layerMixerWrites.TryGetValue(num2, out value);
				if ((UnityEngine.Object)(avatarMask) != (UnityEngine.Object)(null))
				{
					if (flag2)
					{
						goto __obf_state_29_0;
					}
					goto IL_00cb;
				}
				goto IL_00d7;
			__obf_state_29_0:
				if ((UnityEngine.Object)(value.mask) != (UnityEngine.Object)(avatarMask))
				{
					goto IL_00cb;
				}
				goto IL_00d7;
			__obf_state_29_1:
				if (value.isAdditive == flag)
				{
					goto IL_0056;
				}
				goto IL_00bf;
			__obf_state_29_4:
				{
					_layerMixerWrites[num2] = new LayerMixerWrite(avatarMask, flag);
					return;
				}
			IL_00d7:
				if (flag2)
				{
					goto __obf_state_29_1;
				}
				goto IL_00bf;
			IL_00bf:
				goto __obf_state_29_3;
			IL_00cb:
				goto __obf_state_29_2;
			IL_0056:
				goto __obf_state_29_4;


		}

		private void InvalidateLayerMixerWriteCache()
		{
			_layerMixerWrites.Clear();
		}

		private AvatarMask ResolveLayerMask(StoryFlowAnimationLayerSettings settings)
		{
			return StoryFlowAnimationPlayableGraph.ResolveLayerMask((_settings), (settings));
		}

		private unsafe static AvatarMask ResolveLayerMask(StoryFlowAnimationPlayableGraphSettings graphSettings, StoryFlowAnimationLayerSettings settings)
		{
			int num = 0;
			StoryFlowAnimationLayerDescriptor storyFlowAnimationLayerDescriptor = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return settings.mask;
				default:
					num = ((!(UnityEngine.Object)(settings.mask) != (UnityEngine.Object)(null)) ? 2 : 3);
					break;
				case 2:
					storyFlowAnimationLayerDescriptor = StoryFlowAnimationLayerDescriptor.Get((StoryFlowAnimationLayerType)((int)settings.layerType));
					if (storyFlowAnimationLayerDescriptor.hasMaskFallbackLayer)
					{
						num = 1;
						break;
					}
					return null;
				case 1:
					return ((StoryFlowAnimationPlayableGraphSettings*)((nint)(&graphSettings)))->GetLayerSettingsOrDefault((StoryFlowAnimationLayerType)((int)storyFlowAnimationLayerDescriptor.maskFallbackLayer)).mask;
				}
			}
		}

		private void ApplyLayerWeights()
		{
			int num = 0;
			int num8 = default;
			Playable playable4 = default;
			int num6 = default;
			float num7 = default;
			Playable playable2 = default;
			int num3 = default;
			while (true)
			{
				Playable playable;
				int num2;
				float num4;
				switch (num)
				{
				case 8:
					num8 = 0;
					goto IL_00aa;
				case 5:
					StoryFlowSequencerAnimationApi.SetInputWeight((playable4), (num6), (num7));
					goto IL_0040;
				case 3:
					if (num8 >= _orderedOutputLayers.Count)
					{
						return;
					}
					num = 6;
					continue;
				case 7:
					playable = playable2;
					num2 = num3;
					num4 = 1908845755;
					break;
				default:
					if (!(_layerMixer).IsValid())
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					if (_hasControllerLayer)
					{
						num = 4;
						continue;
					}
					goto IL_0040;
				case 6:
					((IStoryFlowAnimationGraphLayer)(_orderedOutputLayers[num8])).ApplyInputWeight((_layerMixer));
					num8 += 1;
					goto IL_00aa;
				case 4:
				{
					Playable playable3 = (Playable)(_layerMixer);
					int num5 = 0;
					if (!_settings.globalSettings.keepAnimatorController)
					{
						num3 = num5;
						playable2 = playable3;
						num = 1;
					}
					else
					{
						num3 = num5;
						playable2 = playable3;
						num = 7;
					}
					continue;
				}
				case 1:
					{
						playable = playable2;
						num2 = num3;
						num4 = 1913848805;
						break;
					}
					IL_00aa:
					num = 3;
					continue;
					IL_0040:
					num = 8;
					continue;
				}
				num7 = num4;
				num6 = num2;
				playable4 = playable;
				num = 5;
			}
		}

		private bool TryGetClipGraphLayer(StoryFlowAnimationLayerType layerType, out IStoryFlowClipAnimationGraphLayer clipLayer)
		{
			int num = 2;
			IStoryFlowAnimationGraphLayer value = default;
			while (true)
			{
				switch (num)
				{
				default:
					clipLayer = null;
					num = ((!_graphLayers.TryGetValue(layerType, out value)) ? 1 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					clipLayer = value as IStoryFlowClipAnimationGraphLayer;
					return clipLayer != null;
				}
			}
		}

		private bool TryGetClipLayerRouter(StoryFlowAnimationLayerType layerType, out IStoryFlowClipAnimationGraphLayerRouter router)
		{
			switch (0)
			{
			default:
			{
				Dictionary<StoryFlowAnimationLayerType, IStoryFlowAnimationGraphLayer>.ValueCollection.Enumerator enumerator = _graphLayers.Values.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0088:
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (((IStoryFlowClipAnimationGraphLayerRouter)(router)).HandlesClipLayer((StoryFlowAnimationLayerType)((int)layerType)))
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							default:
							{
								IStoryFlowAnimationGraphLayer current = enumerator.Current;
								router = current as IStoryFlowClipAnimationGraphLayerRouter;
								if (router != null)
								{
									num = 2;
									continue;
								}
								break;
							}
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0033;
							}
							goto IL_0088;
							continue;
							end_IL_0033:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				switch (0)
				{
				default:
					router = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
			}
		}

		private unsafe StoryFlowAnimationLayerSettings GetLayerSettings(StoryFlowAnimationLayerType layerType)
		{
			return ((StoryFlowAnimationPlayableGraphSettings*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _settings)))->GetLayerSettingsOrDefault((StoryFlowAnimationLayerType)((int)layerType), (StoryFlowAnimationPlayableGraph.CreateDisabledLayerSettings((StoryFlowAnimationLayerType)((int)layerType))));
		}
	}
}
