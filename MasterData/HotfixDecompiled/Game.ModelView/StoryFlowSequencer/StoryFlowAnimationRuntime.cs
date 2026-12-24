namespace StoryFlowSequencer
{
	public sealed class StoryFlowAnimationRuntime : IStoryFlowAnimationBackend
	{
		private struct LayerGateDebugRecord
		{
			public bool hasNewSubmission;

			public bool frameHasSubmission;

			public StoryFlowTransitionMode producedMode;

			public bool usesRealtimeSampling;

			public bool isLayerTransitioning;

			public StoryFlowTransitionMode effectiveMode;

			public int frameCount;

			public StoryFlowTransitionPipelineDebugSnapshot pipeline;
		}

		private sealed class LayerGateDebugHistory
		{
			private const int Capacity = 8;

			private readonly LayerGateDebugRecord[] _records = new LayerGateDebugRecord[8];

			private int _writeIndex;

			public int count { get; private set; }

			public void Add(in LayerGateDebugRecord record)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						_records[_writeIndex] = record;
						_writeIndex = ExprUtility.Add((_writeIndex), (1)) % 8;
						if (((StoryFlowAnimationRuntime.LayerGateDebugHistory)(this)).count < 8)
						{
							break;
						}
						return;
					case 1:
					{
						int num2 = ((StoryFlowAnimationRuntime.LayerGateDebugHistory)(this)).count;
						((StoryFlowAnimationRuntime.LayerGateDebugHistory)(this)).count = (ExprUtility.Add((num2), (1)));
						return;
					}
					}
					num = 1;
				}
			}

			public void CopyTo(StoryFlowAnimationLayerType layerType, List<StoryFlowAnimationLayerTransitionDebugEntry> results)
			{
				int num = 3;
				int num5 = default;
				int num3 = default;
				int num4 = default;
				while (true)
				{
					int num2;
					switch (num)
					{
					case 4:
						if (num5 >= ((StoryFlowAnimationRuntime.LayerGateDebugHistory)(this)).count)
						{
							return;
						}
						num = 1;
						continue;
					default:
						num = ((((StoryFlowAnimationRuntime.LayerGateDebugHistory)(this)).count >= 8) ? 0 : 5);
						continue;
					case 1:
					{
						LayerGateDebugRecord layerGateDebugRecord = _records[ExprUtility.Rem((ExprUtility.Add((num3), (num5))), (8))];
						results.Add(new StoryFlowAnimationLayerTransitionDebugEntry(layerType, num5 + ExprUtility.Xor((-2097817526), (-2097817525)), layerGateDebugRecord.hasNewSubmission, layerGateDebugRecord.frameHasSubmission, layerGateDebugRecord.producedMode, layerGateDebugRecord.usesRealtimeSampling, layerGateDebugRecord.isLayerTransitioning, layerGateDebugRecord.effectiveMode, layerGateDebugRecord.frameCount, layerGateDebugRecord.pipeline));
						num5 += 1;
						goto IL_0110;
					}
					case 2:
						num3 = num4;
						num5 = 0;
						goto IL_0110;
					case 0:
						num2 = _writeIndex;
						break;
					case 5:
						{
							num2 = ExprUtility.Multiply((-1691519837), (0));
							break;
						}
						IL_0110:
						num = 4;
						continue;
					}
					num4 = num2;
					num = 2;
				}
			}
		}

		private readonly StoryFlowAnimationPlayableGraph _playableGraph = new StoryFlowAnimationPlayableGraph();

		private readonly Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerTransition> _layerStates = new Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerTransition>();

		private readonly Dictionary<StoryFlowAnimationLayerType, LayerGateDebugHistory> _layerGateHistory = new Dictionary<StoryFlowAnimationLayerType, LayerGateDebugHistory>();

		private readonly Dictionary<StoryFlowAnimationLayerType, StoryFlowScalarTransition> _layerWeightTransitions = new Dictionary<StoryFlowAnimationLayerType, StoryFlowScalarTransition>();

		private Animator _animator;

		private AnimatorCullingMode _wasCullingMode;

		private bool _wasApplyRootMotion;

		private bool _storedAnimatorState;

		private bool _disableAnimatorRootMotion;

		private bool _requiresRealtimeSampling;

		private readonly List<StoryFlowAnimationLayerSettings> _updatedLayerSettings = new List<StoryFlowAnimationLayerSettings>();

		private int _lastGraphEvaluationRefreshIndex;

		private StoryFlowAnimationPlayableGraphSettings _lastPoseSettings;

		private bool _hasLastPoseSettings;

		public Animator animator => _animator;

		public bool hasGraph => ((StoryFlowAnimationPlayableGraph)(_playableGraph)).isValid;

		public bool needsRealtimeEvaluation
		{
			get
			{
								goto __obf_state_73_default;
				__obf_state_73_3:
					if (!((StoryFlowAnimationRuntime)(this)).HasTransitioningLayer())
					{
						goto __obf_state_73_1;
					}
					goto IL_004b;
				__obf_state_73_default:
					if (!_requiresRealtimeSampling)
					{
						goto __obf_state_73_3;
					}
					goto IL_004b;
				__obf_state_73_1:
					return ((StoryFlowAnimationRuntime)(this)).HasActiveLayerWeightTransition();
				__obf_state_73_0:
					{
						return (byte)(1) != 0;
					}
				IL_004b:
					goto __obf_state_73_0;


			}
		}

		public int graphLayerCount => ((StoryFlowAnimationPlayableGraph)(_playableGraph)).debugLayerCount;

		public Animator BindActor(GameObject actor)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 5:
					_animator = null;
					return null;
				case 1:
					if (!(UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0026;
				case 2:
					_animator = ((GameObject)(actor)).GetComponentInChildren<Animator>();
					goto IL_008a;
				default:
					num = ((UnityEngine.Object)(actor) == (UnityEngine.Object)(null) ? 5 : 1);
					break;
				case 3:
					if (!((Transform)(((UnityEngine.Component)(_animator)).transform)).IsChildOf((Transform)(((GameObject)(actor)).transform)))
					{
						goto IL_0026;
					}
					goto IL_008a;
				case 4:
					{
						((StoryFlowAnimationRuntime)(this)).RefreshLayerDebugLabels((string)(((UnityEngine.Object)(actor)).name));
						return _animator;
					}
					IL_0026:
					num = 2;
					break;
					IL_008a:
					num = 4;
					break;
				}
			}
		}

		private void RefreshLayerDebugLabels(string actorName)
		{
			switch (0)
			{
			default:
			{
				Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerTransition>.ValueCollection.Enumerator enumerator = _layerStates.Values.GetEnumerator();
				try
				{
					StoryFlowAnimationLayerTransition storyFlowAnimationLayerTransition = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								((StoryFlowAnimationLayerTransition)(storyFlowAnimationLayerTransition)).SetActorDebugLabel((string)(actorName));
								break;
							default:
							{
								StoryFlowAnimationLayerTransition current = enumerator.Current;
								if (current == null)
								{
									storyFlowAnimationLayerTransition = current;
									num = 1;
								}
								else
								{
									storyFlowAnimationLayerTransition = current;
									num = 0;
								}
								continue;
							}
							case 1:
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 3;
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

		public bool BuildGraph(GameObject actor, StoryFlowAnimationPlayableGraphSettings settings, bool disableAnimatorRootMotion)
		{
			int num = 2;
			Animator animator = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryFlowAnimationRuntime)(this)).ApplyAnimatorRootMotionPolicy((Animator)(animator));
					return (byte)(1) != 0;
				case 1:
					_disableAnimatorRootMotion = disableAnimatorRootMotion;
					num = ((!((StoryFlowAnimationPlayableGraph)(_playableGraph)).isValid) ? 3 : 0);
					break;
				default:
					animator = ((StoryFlowAnimationRuntime)(this)).BindActor((GameObject)(actor));
					num = ((UnityEngine.Object)(animator) == (UnityEngine.Object)(null) ? 4 : 1);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					_lastGraphEvaluationRefreshIndex = 0;
					_lastPoseSettings = default;
					_hasLastPoseSettings = (byte)(0) != 0;
					((StoryFlowAnimationRuntime)(this)).StoreAnimatorState((Animator)(animator));
					((StoryFlowAnimationRuntime)(this)).ApplyAnimatorRootMotionPolicy((Animator)(animator));
					((StoryFlowAnimationPlayableGraph)(_playableGraph)).Build((Animator)(animator), (settings));
					((StoryFlowAnimationRuntime)(this)).MarkConfiguredLayerStatesDirty((settings));
					return ((StoryFlowAnimationPlayableGraph)(_playableGraph)).isValid;
				}
			}
		}

		public void SetAnimatorRootMotionDisabled(bool disableAnimatorRootMotion)
		{
			_disableAnimatorRootMotion = disableAnimatorRootMotion;
			((StoryFlowAnimationRuntime)(this)).ApplyAnimatorRootMotionPolicy((Animator)(_animator));
		}

		internal StoryFlowAnimationPlayableGraphSettings ApplyFramesAndEvaluate(IList<StoryFlowResolvedAnimationLayerFrame> frames, bool hasNewSubmission, StoryFlowAnimationGraphSettingsBuilder settings)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_0074;
				case 3:
					((StoryFlowAnimationRuntime)(this)).ApplyLayerFrame((frames[num2]), ((hasNewSubmission ? ((byte)1) : ((byte)0))) != 0);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0074;
				case 1:
					num = ((num2 < frames.Count) ? 3 : 0);
					break;
				case 0:
					{
						return ((StoryFlowAnimationRuntime)(this)).Evaluate((StoryFlowAnimationGraphSettingsBuilder)(settings));
					}
					IL_0074:
					num = 1;
					break;
				}
			}
		}

		private void ApplyLayerFrame(StoryFlowResolvedAnimationLayerFrame frame, bool hasNewSubmission)
		{
			int num = 3;
			StoryFlowAnimationLayerTransition storyFlowAnimationLayerTransition = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!frame.hasSubmission) ? 0 : 1);
					break;
				case 1:
					storyFlowAnimationLayerTransition = ((StoryFlowAnimationRuntime)(this)).GetLayerState((StoryFlowAnimationLayerType)((int)frame.layerType));
					((StoryFlowAnimationRuntime)(this)).ApplyLayerWeightTransition((frame), ((((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(storyFlowAnimationLayerTransition)).isTransitioning ? ((byte)1) : ((byte)0))) != 0);
					if (!((StoryFlowAnimationPlayableGraph)(_playableGraph)).TryApplyFrameDrivenLayerFrame((frame)))
					{
						num = 2;
						break;
					}
					return;
				case 0:
					((StoryFlowAnimationPlayableGraph)(_playableGraph)).TryApplyFrameDrivenLayerFrame((frame));
					return;
				case 2:
				{
					StoryFlowTransitionMode storyFlowTransitionMode = StoryFlowAnimationLayerPlaybackPolicy.ResolveEffectiveLayerTransitionMode((frame), ((hasNewSubmission ? ((byte)1) : ((byte)0))) != 0, ((((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(storyFlowAnimationLayerTransition)).isTransitioning ? ((byte)1) : ((byte)0))) != 0);
					((StoryFlowAnimationRuntime)(this)).SetLayerPoseStates((StoryFlowAnimationLayerType)((int)frame.layerType), (IList<StoryFlowAnimationClipState>)(frame.poseStates), (StoryFlowTransitionMode)((int)storyFlowTransitionMode), (frame.transitionDuration), (AnimationCurve)(frame.transitionCurve));
					return;
				}
				}
			}
		}

		private unsafe StoryFlowAnimationPlayableGraphSettings Evaluate(StoryFlowAnimationGraphSettingsBuilder settings)
		{
			switch (0)
			{
			default:
			{
				_requiresRealtimeSampling = settings.globalSettings.requiresRealtimeSampling;
				((StoryFlowAnimationRuntime)(this)).ApplyLayerWeightTransitions((StoryFlowAnimationGraphSettingsBuilder)(settings));
				StoryFlowAnimationPlayableGraphSettings storyFlowAnimationPlayableGraphSettings = ((StoryFlowAnimationGraphSettingsBuilder)(settings)).Build();
				((StoryFlowAnimationPlayableGraph)(_playableGraph)).SetSettings((storyFlowAnimationPlayableGraphSettings));
				Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings>.ValueCollection.Enumerator enumerator = ((StoryFlowAnimationPlayableGraphSettings*)((nint)(&storyFlowAnimationPlayableGraphSettings)))->GetConfiguredLayerSettings().GetEnumerator();
				try
				{
					while (true)
					{
						IL_0089:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_006e;
								}
								num = 0;
								continue;
							}
							((StoryFlowAnimationRuntime)(this)).ApplyLayerStateToGraph((StoryFlowAnimationLayerType)((int)enumerator.Current.layerType));
							goto IL_0089;
							continue;
							end_IL_006e:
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
					((StoryFlowAnimationRuntime)(this)).EvaluateGraph((StoryFlowRuntimeClock.deltaTime));
					return storyFlowAnimationPlayableGraphSettings;
				}
			}
			}
		}

		internal void RefreshCurrentOutput(StoryFlowRuntimeRefreshArgs args, bool requiresPoseBaseline)
		{
						goto __obf_state_74_default;
			__obf_state_74_4:
				((StoryFlowAnimationRuntime)(this)).EvaluatePoseBaseline();
				return;
			__obf_state_74_2:
				if (_hasLastPoseSettings)
				{
					goto __obf_state_74_4;
				}
				goto IL_0022;
			__obf_state_74_default:
				if (args.refreshIndex != 0)
				{
					goto __obf_state_74_0;
				}
				goto IL_006a;
			__obf_state_74_0:
				if (_lastGraphEvaluationRefreshIndex == args.refreshIndex)
				{
					return;
				}
				goto IL_006a;
			__obf_state_74_3:
				{
					((StoryFlowAnimationRuntime)(this)).EvaluateGraph((1913848805));
					return;
				}
			IL_006a:
				if (requiresPoseBaseline)
				{
					goto __obf_state_74_2;
				}
				goto IL_0022;
			IL_0022:
				goto __obf_state_74_3;


		}

		private void EvaluateGraph(float deltaTime)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowAnimationRuntime)(this)).hasGraph)
					{
						return;
					}
					break;
				case 1:
				{
					int lastGraphEvaluationRefreshIndex = StoryFlowRuntimeRefreshManager.activeRefreshIndex;
					((StoryFlowAnimationPlayableGraph)(_playableGraph)).Evaluate((deltaTime));
					_lastGraphEvaluationRefreshIndex = lastGraphEvaluationRefreshIndex;
					return;
				}
				}
				num = 1;
			}
		}

		public void RememberPoseBaseline(StoryFlowAnimationPlayableGraphSettings settings)
		{
			_lastPoseSettings = settings;
			_hasLastPoseSettings = (byte)(1) != 0;
		}

		public unsafe void EvaluatePoseBaseline()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!_hasLastPoseSettings)
					{
						return;
					}
					num = 2;
					break;
				default:
					if (((StoryFlowAnimationRuntime)(this)).hasGraph)
					{
						num = 1;
						break;
					}
					return;
				case 2:
				{
					((StoryFlowAnimationPlayableGraph)(_playableGraph)).SetSettings((_lastPoseSettings));
					Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings>.ValueCollection.Enumerator enumerator = ((StoryFlowAnimationPlayableGraphSettings*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _lastPoseSettings)))->GetConfiguredLayerSettings().GetEnumerator();
					try
					{
						while (true)
						{
							IL_0090:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0080;
									}
									num = 1;
									continue;
								}
								((StoryFlowAnimationRuntime)(this)).ApplyLayerStateToGraph((StoryFlowAnimationLayerType)((int)enumerator.Current.layerType));
								goto IL_0090;
								continue;
								end_IL_0080:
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
					((StoryFlowAnimationRuntime)(this)).EvaluateGraph((1913848805));
					return;
				}
				}
			}
		}

		internal void GetDebugLayerSnapshots(List<StoryFlowAnimationGraphLayerDebugSnapshot> results)
		{
			((StoryFlowAnimationPlayableGraph)(_playableGraph)).GetDebugLayerSnapshots((List<StoryFlowAnimationGraphLayerDebugSnapshot>)(results));
		}

		internal void GetDebugLayerTransitionEntries(List<StoryFlowAnimationLayerTransitionDebugEntry> results)
		{
			if (results == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				results.Clear();
				Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerTransition>.Enumerator enumerator = _layerStates.GetEnumerator();
				try
				{
					KeyValuePair<StoryFlowAnimationLayerType, StoryFlowAnimationLayerTransition> current = default;
					LayerGateDebugHistory value = default;
					while (true)
					{
						int num = 5;
						while (true)
						{
							switch (num)
							{
							case 5:
								if (enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								return;
							case 1:
								if (_layerGateHistory.TryGetValue(current.Key, out value) && value != null)
								{
									num = 3;
									continue;
								}
								goto IL_00df;
							case 0:
								results.Add(new StoryFlowAnimationLayerTransitionDebugEntry(current.Key, 0, default));
								break;
							case 2:
								((StoryFlowAnimationRuntime.LayerGateDebugHistory)(value)).CopyTo((StoryFlowAnimationLayerType)((int)current.Key), (List<StoryFlowAnimationLayerTransitionDebugEntry>)(results));
								break;
							default:
								current = enumerator.Current;
								if (current.Value != null)
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								{
									if (((StoryFlowAnimationRuntime.LayerGateDebugHistory)(value)).count > 0)
									{
										num = 2;
										continue;
									}
									goto IL_00df;
								}
								IL_00df:
								num = 0;
								continue;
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

		[Conditional("UNITY_EDITOR")]
		[Conditional("STORYFLOW_RUNTIME_DEBUG")]
		private unsafe void RecordLayerGateForDebug(StoryFlowResolvedAnimationLayerFrame frame, bool hasNewSubmission, bool isLayerTransitioning, StoryFlowTransitionMode effectiveMode)
		{
			LayerGateDebugHistory value = default;
						goto __obf_state_75_default;
			__obf_state_75_0:
				value = new LayerGateDebugHistory();
				_layerGateHistory[frame.layerType] = value;
				goto IL_0044;
			__obf_state_75_default:
				if (!_layerGateHistory.TryGetValue(frame.layerType, out value) || value == null)
				{
					goto __obf_state_75_0;
				}
				goto IL_0044;
			__obf_state_75_2:
				{
					LayerGateDebugHistory layerGateDebugHistory = value;
					LayerGateDebugRecord layerGateDebugRecord = new LayerGateDebugRecord
					{
						hasNewSubmission = hasNewSubmission,
						frameHasSubmission = frame.hasSubmission,
						producedMode = frame.transitionMode,
						usesRealtimeSampling = frame.usesRealtimeSampling,
						isLayerTransitioning = isLayerTransitioning,
						effectiveMode = effectiveMode,
						frameCount = Time.frameCount,
						pipeline = ((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(((StoryFlowAnimationRuntime)(this)).GetLayerState((StoryFlowAnimationLayerType)((int)frame.layerType)))).debugSnapshot
					};
					((StoryFlowAnimationRuntime.LayerGateDebugHistory)(layerGateDebugHistory)).Add(in *(StoryFlowAnimationRuntime.LayerGateDebugRecord*)((UIntPtr)(&layerGateDebugRecord)));
					return;
				}
			IL_0044:
				goto __obf_state_75_2;


		}

		public void DestroyGraph()
		{
			((StoryFlowAnimationPlayableGraph)(_playableGraph)).Destroy();
			((StoryFlowAnimationRuntime)(this)).ClearLayerStates();
			((StoryFlowAnimationRuntime)(this)).ClearLayerWeightTransitions();
			_requiresRealtimeSampling = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_lastGraphEvaluationRefreshIndex = ExprUtility.Multiply((-1691519837), (0));
			_lastPoseSettings = default;
			_hasLastPoseSettings = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((StoryFlowAnimationRuntime)(this)).RestoreAnimatorState();
			_disableAnimatorRootMotion = (byte)(0) != 0;
		}

		private void SetLayerPoseStates(StoryFlowAnimationLayerType layerType, IList<StoryFlowAnimationClipState> states, StoryFlowTransitionMode transitionMode, float transitionDuration, AnimationCurve transitionCurve)
		{
			((StoryFlowClipStateTransitionBase)(((StoryFlowAnimationRuntime)(this)).GetLayerState((StoryFlowAnimationLayerType)((int)layerType)))).SetPoseStates((IList<StoryFlowAnimationClipState>)(states), (StoryFlowTransitionMode)((int)transitionMode), (transitionDuration), (AnimationCurve)(transitionCurve));
		}

		private unsafe void MarkConfiguredLayerStatesDirty(StoryFlowAnimationPlayableGraphSettings settings)
		{
			switch (0)
			{
			default:
			{
				Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings>.ValueCollection.Enumerator enumerator = ((StoryFlowAnimationPlayableGraphSettings*)((nint)(&settings)))->GetConfiguredLayerSettings().GetEnumerator();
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
						((StoryFlowClipStateTransitionBase)(((StoryFlowAnimationRuntime)(this)).GetLayerState((StoryFlowAnimationLayerType)((int)enumerator.Current.layerType)))).MarkStablePoseDirty();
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

		private unsafe void ApplyLayerWeightTransition(StoryFlowResolvedAnimationLayerFrame frame, bool isLayerTransitioning)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!StoryFlowAnimationLayerDescriptor.Get((StoryFlowAnimationLayerType)((int)frame.layerType)).useRuntimeWeightTransition)
					{
						return;
					}
					break;
				case 1:
				{
					bool flag = ((StoryFlowResolvedAnimationLayerFrame*)((nint)(&frame)))->hasPose | isLayerTransitioning;
					((StoryFlowAnimationRuntime)(this)).SetLayerWeightTransition((StoryFlowAnimationLayerType)((int)frame.layerType), ((flag ? ((byte)1) : ((byte)0))) != 0, (frame.transitionDuration), (AnimationCurve)(frame.transitionCurve));
					return;
				}
				}
				num = 1;
			}
		}

		private void SetLayerWeightTransition(StoryFlowAnimationLayerType layerType, bool enabled, float transitionDuration, AnimationCurve transitionCurve)
		{
			int num = 3;
			StoryFlowScalarTransition storyFlowScalarTransition3 = default;
			StoryFlowScalarTransition storyFlowScalarTransition = default;
			float num2 = default;
			while (true)
			{
				StoryFlowScalarTransition storyFlowScalarTransition2;
				float num3;
				switch (num)
				{
				case 2:
					storyFlowScalarTransition2 = storyFlowScalarTransition3;
					num3 = 1908845755;
					goto IL_0059;
				case 1:
					storyFlowScalarTransition2 = storyFlowScalarTransition3;
					num3 = 1913848805;
					goto IL_0059;
				case 0:
					{
						((StoryFlowScalarTransition)(storyFlowScalarTransition)).SetTarget((num2), (transitionDuration), (AnimationCurve)(transitionCurve));
						return;
					}
					IL_0059:
					num2 = num3;
					storyFlowScalarTransition = storyFlowScalarTransition2;
					num = 0;
					continue;
				}
				StoryFlowScalarTransition storyFlowScalarTransition4 = ((StoryFlowAnimationRuntime)(this)).GetLayerWeightTransition((StoryFlowAnimationLayerType)((int)layerType));
				if (!enabled)
				{
					storyFlowScalarTransition3 = storyFlowScalarTransition4;
					num = 1;
				}
				else
				{
					storyFlowScalarTransition3 = storyFlowScalarTransition4;
					num = 2;
				}
			}
		}

		private StoryFlowScalarTransition GetLayerWeightTransition(StoryFlowAnimationLayerType layerType)
		{
			StoryFlowScalarTransition value;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_layerWeightTransitions.TryGetValue(layerType, out value) || value == null)
					{
						goto IL_0028;
					}
					break;
				case 1:
					value = new StoryFlowScalarTransition();
					_layerWeightTransitions[layerType] = value;
					break;
				}
				break;
				IL_0028:
				num = 1;
			}
			return value;
		}

		private void ApplyLayerWeightTransitions(StoryFlowAnimationGraphSettingsBuilder settings)
		{
			switch (0)
			{
			default:
			{
				_updatedLayerSettings.Clear();
				Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerSettings>.ValueCollection.Enumerator enumerator = ((StoryFlowAnimationGraphSettingsBuilder)(settings)).GetConfiguredLayerSettings().GetEnumerator();
				int num;
				try
				{
					StoryFlowAnimationLayerSettings current = default;
					while (true)
					{
						IL_00ce:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0045;
							default:
								current = enumerator.Current;
								if (StoryFlowAnimationLayerDescriptor.Get((StoryFlowAnimationLayerType)((int)current.layerType)).useRuntimeWeightTransition)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
							{
								StoryFlowAnimationLayerSettings item = current;
								item.weight *= ((StoryFlowScalarTransition)(((StoryFlowAnimationRuntime)(this)).GetLayerWeightTransition((StoryFlowAnimationLayerType)((int)current.layerType)))).Update();
								_updatedLayerSettings.Add(item);
								break;
							}
							}
							goto IL_00ce;
							continue;
							end_IL_0045:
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
				num = 1;
				int num2 = default;
								goto __obf_state_76_0;
				__obf_state_76_2:
					((StoryFlowAnimationGraphSettingsBuilder)(settings)).SetLayerSettings((_updatedLayerSettings[num2]));
					num2 += 1;
					goto IL_0155;
				__obf_state_76_default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0155;
				__obf_state_76_0:
					{
						if (num2 < _updatedLayerSettings.Count)
						{
							goto __obf_state_76_2;
						}
						return;
					}
				IL_0155:
					goto __obf_state_76_0;


			}
			}
		}

		private void ClearLayerWeightTransitions()
		{
			switch (0)
			{
			}
			Dictionary<StoryFlowAnimationLayerType, StoryFlowScalarTransition>.ValueCollection.Enumerator enumerator = _layerWeightTransitions.Values.GetEnumerator();
			try
			{
				StoryFlowScalarTransition storyFlowScalarTransition = default;
				while (true)
				{
					IL_004b:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 2:
							break;
						default:
						{
							StoryFlowScalarTransition current = enumerator.Current;
							if (current == null)
							{
								storyFlowScalarTransition = current;
								num = 2;
							}
							else
							{
								storyFlowScalarTransition = current;
								num = 1;
							}
							continue;
						}
						case 1:
							((StoryFlowScalarTransition)(storyFlowScalarTransition)).Clear();
							break;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 3;
								continue;
							}
							goto end_IL_0033;
						}
						goto IL_004b;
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
			}
			_layerWeightTransitions.Clear();
		}

		private void ApplyLayerStateToGraph(StoryFlowAnimationLayerType layerType)
		{
			((StoryFlowClipStateTransitionBase)(((StoryFlowAnimationRuntime)(this)).GetLayerState((StoryFlowAnimationLayerType)((int)layerType)))).FlushToGraph();
		}

		bool IStoryFlowAnimationBackend.HasValidLayerPose(StoryFlowAnimationLayerType layerType)
		{
			return ((StoryFlowAnimationPlayableGraph)(_playableGraph)).HasValidLayerPose((StoryFlowAnimationLayerType)((int)layerType));
		}

		void IStoryFlowAnimationBackend.SetLayerPoseStates(StoryFlowAnimationLayerType layerType, IList<StoryFlowAnimationClipState> states)
		{
			((StoryFlowAnimationPlayableGraph)(_playableGraph)).SetLayerPoseStates((StoryFlowAnimationLayerType)((int)layerType), (IList<StoryFlowAnimationClipState>)(states));
		}

		public void SetEyesOverride(AnimationClip clip, float frameTime, float weight)
		{
			((StoryFlowAnimationPlayableGraph)(_playableGraph)).SetEyesOverride((AnimationClip)(clip), (frameTime), (weight));
		}

		void IStoryFlowAnimationBackend.BeginLayerTransitionTo(StoryFlowAnimationLayerType layerType, IList<StoryFlowAnimationClipState> targetStates)
		{
			((StoryFlowAnimationPlayableGraph)(_playableGraph)).BeginLayerTransitionTo((StoryFlowAnimationLayerType)((int)layerType), (IList<StoryFlowAnimationClipState>)(targetStates));
		}

		void IStoryFlowAnimationBackend.UpdateLayerTransitionTarget(StoryFlowAnimationLayerType layerType, IList<StoryFlowAnimationClipState> targetStates)
		{
			((StoryFlowAnimationPlayableGraph)(_playableGraph)).UpdateLayerTransitionTarget((StoryFlowAnimationLayerType)((int)layerType), (IList<StoryFlowAnimationClipState>)(targetStates));
		}

		void IStoryFlowAnimationBackend.SetLayerTransitionWeight(StoryFlowAnimationLayerType layerType, float transitionWeight)
		{
			((StoryFlowAnimationPlayableGraph)(_playableGraph)).SetLayerTransitionWeight((StoryFlowAnimationLayerType)((int)layerType), (transitionWeight));
		}

		private StoryFlowAnimationLayerTransition GetLayerState(StoryFlowAnimationLayerType layerType)
		{
			int num = 1;
			StoryFlowAnimationLayerTransition value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_layerStates.TryGetValue(layerType, out value) || value == null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					_layerStates[layerType] = value;
					break;
				case 0:
					((StoryFlowAnimationLayerTransition)(value)).SetActorDebugLabel((string)(((UnityEngine.Object)(((UnityEngine.Component)(_animator)).gameObject)).name));
					goto IL_0083;
				case 2:
					{
						value = new StoryFlowAnimationLayerTransition(layerType, this);
						if ((UnityEngine.Object)(_animator) != (UnityEngine.Object)(null))
						{
							num = 0;
							continue;
						}
						goto IL_0083;
					}
					IL_0083:
					num = 3;
					continue;
				}
				break;
			}
			return value;
		}

		private void ClearLayerStates()
		{
			switch (0)
			{
			default:
			{
				Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerTransition>.ValueCollection.Enumerator enumerator = _layerStates.Values.GetEnumerator();
				try
				{
					StoryFlowAnimationLayerTransition storyFlowAnimationLayerTransition = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								StoryFlowAnimationLayerTransition current = enumerator.Current;
								if (current == null)
								{
									storyFlowAnimationLayerTransition = current;
									num = 1;
								}
								else
								{
									storyFlowAnimationLayerTransition = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((StoryFlowAnimationLayerTransition)(storyFlowAnimationLayerTransition)).Clear();
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							case 1:
								break;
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

		private void StoreAnimatorState(Animator targetAnimator)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_storedAnimatorState)
					{
						return;
					}
					break;
				case 1:
					_wasCullingMode = ((Animator)(targetAnimator)).cullingMode;
					_wasApplyRootMotion = ((Animator)(targetAnimator)).applyRootMotion;
					((Animator)(targetAnimator)).cullingMode = (AnimatorCullingMode)(0);
					_storedAnimatorState = (byte)(1) != 0;
					return;
				}
				num = 1;
			}
		}

		private void ApplyAnimatorRootMotionPolicy(Animator targetAnimator)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(targetAnimator) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((Animator)(targetAnimator)).applyRootMotion = (((byte)(1))) != 0;
					return;
				}
				num = 1;
			}
		}

		private void RestoreAnimatorState()
		{
						goto __obf_state_77_default;
			__obf_state_77_3:
				_storedAnimatorState = (byte)(0) != 0;
				return;
			__obf_state_77_1:
				if ((UnityEngine.Object)(_animator) == (UnityEngine.Object)(null))
				{
					goto IL_0038;
				}
				goto __obf_state_77_2;
			__obf_state_77_default:
				if (_storedAnimatorState)
				{
					goto __obf_state_77_1;
				}
				goto IL_0038;
			__obf_state_77_2:
				{
					((Animator)(_animator)).cullingMode = (AnimatorCullingMode)((int)_wasCullingMode);
					((Animator)(_animator)).applyRootMotion = ((_wasApplyRootMotion ? ((byte)1) : ((byte)0))) != 0;
					_storedAnimatorState = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
			IL_0038:
				goto __obf_state_77_3;


		}

		private bool HasTransitioningLayer()
		{
			switch (0)
			{
			default:
			{
				Dictionary<StoryFlowAnimationLayerType, StoryFlowAnimationLayerTransition>.ValueCollection.Enumerator enumerator = _layerStates.Values.GetEnumerator();
				try
				{
					StoryFlowAnimationLayerTransition current = default;
					while (true)
					{
						IL_009a:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (((StoryFlowTransitionPipeline<IList<StoryFlowAnimationClipState>>)(current)).isTransitioning)
								{
									num = 1;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 3;
									continue;
								}
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0033;
							case 1:
								return (byte)(1) != 0;
							}
							goto IL_009a;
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
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		private bool HasActiveLayerWeightTransition()
		{
			switch (0)
			{
			default:
			{
				Dictionary<StoryFlowAnimationLayerType, StoryFlowScalarTransition>.ValueCollection.Enumerator enumerator = _layerWeightTransitions.Values.GetEnumerator();
				try
				{
					StoryFlowScalarTransition current = default;
					while (true)
					{
						IL_0075:
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0033;
							default:
								current = enumerator.Current;
								if (current != null)
								{
									num = 2;
									continue;
								}
								break;
							case 2:
								if (((StoryFlowScalarTransition)(current)).isActive)
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								return (byte)(1) != 0;
							}
							goto IL_0075;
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
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}
	}
}
