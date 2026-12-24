namespace StoryFlowSequencer
{
	internal sealed class StoryFlowFaceBlendShapeGraphLayer : IStoryFlowFrameDrivenGraphLayer, IStoryFlowAnimationGraphLayer, IStoryFlowClipAnimationGraphLayerRouter
	{
		private sealed class FaceRegionLayer
		{
			private readonly StoryFlowAnimationLayerType _regionType;

			private readonly StoryFlowClipTransitionOutputHost _transitionHost = new StoryFlowClipTransitionOutputHost();

			private AnimationLayerMixerPlayable _regionMixer;

			private AnimationClipPlayable _zeroPlayable;

			private AnimationClipPlayable _maskPlayable;

			private AnimationClip _zeroClip;

			private AnimationClip _maskClip;

			private float _weight;

			public Playable outputPlayable => (Playable)(_regionMixer);

			public bool hasValidPose
			{
				get
				{
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 1:
							return _weight > 240918158;
						case 0:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						num = ((_regionMixer).IsValid() ? 1 : 0);
					}
				}
			}

			public float weight => _weight;

			public int transitionDepth => ((StoryFlowClipTransitionOutputHost)(_transitionHost)).transitionDepth;

			public int activeClipCount
			{
				get
				{
					int num = 4;
					int num7 = default;
					int num12 = default;
					int num11 = default;
					int num5 = default;
					int num2 = default;
					int num3 = default;
					while (true)
					{
						int num6;
						int num8;
						int num9;
						int num10;
						switch (num)
						{
						case 1:
							num6 = num7;
							num8 = 0;
							goto IL_00fe;
						case 3:
						{
							int num13 = num12 + num11;
							if (!(_maskPlayable).IsValid())
							{
								num7 = num13;
								num = 1;
							}
							else
							{
								num7 = num13;
								num = 5;
							}
							break;
						}
						case 5:
							num6 = num7;
							num8 = 1;
							goto IL_00fe;
						case 6:
							num9 = num5;
							num10 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_00d7;
						case 2:
							num9 = num5;
							num10 = 1;
							goto IL_00d7;
						default:
						{
							int num4 = ((StoryFlowClipTransitionOutputHost)(_transitionHost)).activeClipCount;
							if (!(_zeroPlayable).IsValid())
							{
								num5 = num4;
								num = 6;
							}
							else
							{
								num5 = num4;
								num = 2;
							}
							break;
						}
						case 0:
							{
								return ExprUtility.Add((num2), (num3));
							}
							IL_00fe:
							num3 = num8;
							num2 = num6;
							num = 0;
							break;
							IL_00d7:
							num11 = num10;
							num12 = num9;
							num = 3;
							break;
						}
					}
				}
			}

			public FaceRegionLayer(StoryFlowAnimationLayerType regionType)
			{
				_regionType = regionType;
			}

			public unsafe void Build(in StoryFlowAnimationGraphBuildContext context)
			{
				((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(this)).Clear();
				((StoryFlowClipTransitionOutputHost)(_transitionHost)).Build(in *(StoryFlowAnimationGraphBuildContext*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref context)));
				_regionMixer = StoryFlowSequencerAnimationApi.CreateLayerMixer((context.graph), (3));
				PlayableExtensions.Pause((_regionMixer));
				((StoryFlowClipTransitionOutputHost)(_transitionHost)).SetOutputTarget(((Playable)(_regionMixer)), (1));
			}

			public void Clear()
			{
				((StoryFlowClipTransitionOutputHost)(_transitionHost)).Clear();
				_regionMixer = default;
				_zeroPlayable = default;
				_maskPlayable = default;
				_zeroClip = null;
				_maskClip = null;
				_weight = 1913848805;
			}

			public void ApplySettings(StoryFlowFaceBlendShapeMaskProfile profile)
			{
				((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(this)).EnsureStaticPlayables((StoryFlowFaceBlendShapeMaskProfile)(profile));
			}

			public void SetStablePose(PlayableGraph graph, IList<StoryFlowAnimationClipState> states, StoryFlowAnimationLayerSettings settings)
			{
				int num = 8;
				StoryFlowClipTransitionOutputHost storyFlowClipTransitionOutputHost4 = default;
				float num5 = default;
				FaceRegionLayer faceRegionLayer3 = default;
				StoryFlowClipTransitionOutputHost storyFlowClipTransitionOutputHost2 = default;
				FaceRegionLayer faceRegionLayer = default;
				float num2 = default;
				while (true)
				{
					FaceRegionLayer faceRegionLayer4;
					FaceRegionLayer faceRegionLayer2;
					float num3;
					StoryFlowClipTransitionOutputHost storyFlowClipTransitionOutputHost3;
					float num4;
					StoryFlowClipTransitionOutputHost storyFlowClipTransitionOutputHost;
					switch (num)
					{
					case 7:
						((StoryFlowClipTransitionOutputHost)(storyFlowClipTransitionOutputHost4)).ApplyConnectedOutputWeight((num5));
						faceRegionLayer4 = this;
						if (states != null)
						{
							faceRegionLayer3 = faceRegionLayer4;
							num = 2;
							break;
						}
						goto IL_0165;
					case 0:
						faceRegionLayer2 = faceRegionLayer3;
						num3 = 1913848805;
						goto IL_017f;
					case 5:
						storyFlowClipTransitionOutputHost3 = storyFlowClipTransitionOutputHost2;
						num4 = 1908845755;
						goto IL_014b;
					case 6:
						storyFlowClipTransitionOutputHost = storyFlowClipTransitionOutputHost2;
						if (states.Count <= 0)
						{
							goto IL_0133;
						}
						storyFlowClipTransitionOutputHost2 = storyFlowClipTransitionOutputHost;
						num = 5;
						break;
					case 2:
						faceRegionLayer4 = faceRegionLayer3;
						if (states.Count <= ExprUtility.Multiply((-1691519837), (0)))
						{
							goto IL_0165;
						}
						faceRegionLayer3 = faceRegionLayer4;
						num = 3;
						break;
					case 3:
						faceRegionLayer2 = faceRegionLayer3;
						num3 = ((StoryFlowClipTransitionOutputHost)(_transitionHost)).layerWeight;
						goto IL_017f;
					case 1:
						storyFlowClipTransitionOutputHost3 = storyFlowClipTransitionOutputHost2;
						num4 = 1913848805;
						goto IL_014b;
					default:
						((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(this)).EnsureStaticPlayables((StoryFlowFaceBlendShapeMaskProfile)(settings.faceBlendShapeMaskProfile));
						((StoryFlowClipTransitionOutputHost)(_transitionHost)).SetOutputTarget(((Playable)(_regionMixer)), (1));
						((StoryFlowClipTransitionOutputHost)(_transitionHost)).SetStablePose((graph), (IList<StoryFlowAnimationClipState>)(states), (settings));
						storyFlowClipTransitionOutputHost = _transitionHost;
						if (states != null)
						{
							storyFlowClipTransitionOutputHost2 = storyFlowClipTransitionOutputHost;
							num = 6;
							break;
						}
						goto IL_0133;
					case 4:
						{
							faceRegionLayer._weight = num2;
							return;
						}
						IL_017f:
						num2 = num3;
						faceRegionLayer = faceRegionLayer2;
						num = 4;
						break;
						IL_0133:
						storyFlowClipTransitionOutputHost2 = storyFlowClipTransitionOutputHost;
						num = 1;
						break;
						IL_0165:
						faceRegionLayer3 = faceRegionLayer4;
						num = 0;
						break;
						IL_014b:
						num5 = num4;
						storyFlowClipTransitionOutputHost4 = storyFlowClipTransitionOutputHost3;
						num = 7;
						break;
					}
				}
			}

			public void BeginTransition(PlayableGraph graph, IList<StoryFlowAnimationClipState> targetStates, StoryFlowAnimationLayerSettings settings)
			{
				((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(this)).EnsureStaticPlayables((StoryFlowFaceBlendShapeMaskProfile)(settings.faceBlendShapeMaskProfile));
				((StoryFlowClipTransitionOutputHost)(_transitionHost)).SetOutputTarget(((Playable)(_regionMixer)), (1));
				((StoryFlowClipTransitionOutputHost)(_transitionHost)).BeginTransitionTo((graph), (IList<StoryFlowAnimationClipState>)(targetStates), (settings));
				((StoryFlowClipTransitionOutputHost)(_transitionHost)).ApplyConnectedOutputWeight((1908845755));
				_weight = ((StoryFlowClipTransitionOutputHost)(_transitionHost)).layerWeight;
			}

			public void UpdateTransitionTarget(PlayableGraph graph, IList<StoryFlowAnimationClipState> targetStates, StoryFlowAnimationLayerSettings settings)
			{
				((StoryFlowClipTransitionOutputHost)(_transitionHost)).UpdateTransitionTarget((graph), (IList<StoryFlowAnimationClipState>)(targetStates), (settings));
				_weight = ((StoryFlowClipTransitionOutputHost)(_transitionHost)).layerWeight;
			}

			public void SetTransitionWeight(float transitionWeight, StoryFlowAnimationLayerSettings settings)
			{
				((StoryFlowClipTransitionOutputHost)(_transitionHost)).SetTransitionWeight((transitionWeight), (settings));
				((StoryFlowClipTransitionOutputHost)(_transitionHost)).ApplyConnectedOutputWeight((1908845755));
				_weight = ((StoryFlowClipTransitionOutputHost)(_transitionHost)).layerWeight;
			}

			public void GetDebugClipSnapshots(List<StoryFlowAnimationClipDebugSnapshot> results)
			{
				if (results == null)
				{
					return;
				}
								goto __obf_state_34_default;
				__obf_state_34_3:
					((StoryFlowClipTransitionOutputHost)(_transitionHost)).GetDebugClipSnapshots((List<StoryFlowAnimationClipDebugSnapshot>)(results));
					if ((_maskPlayable).IsValid())
					{
						goto __obf_state_34_0;
					}
					return;
				__obf_state_34_4:
					results.Add(new StoryFlowAnimationClipDebugSnapshot(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(this)).GetRegionName()), (string)(" Zero BS")), -1, 0, _zeroClip, 1913848805, (_regionMixer).GetInputWeight((ExprUtility.Multiply((-1691519837), (0)))), (StoryFlowAnimationSampleClock)2, (byte)(0) != 0));
					goto IL_00d7;
				__obf_state_34_0:
					if ((UnityEngine.Object)(_maskClip) != (UnityEngine.Object)(null))
					{
						goto __obf_state_34_2;
					}
					return;
				__obf_state_34_5:
					if ((UnityEngine.Object)(_zeroClip) != (UnityEngine.Object)(null))
					{
						goto __obf_state_34_4;
					}
					goto IL_00d7;
				__obf_state_34_default:
					if ((_zeroPlayable).IsValid())
					{
						goto __obf_state_34_5;
					}
					goto IL_00d7;
				__obf_state_34_2:
					{
						results.Add(new StoryFlowAnimationClipDebugSnapshot(StoryFlowSequencer.StoryFlowStringUtility.Concat((string)(((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(this)).GetRegionName()), (string)(" BS Mask")), -1, 2, _maskClip, 1913848805, (_regionMixer).GetInputWeight((2)), (StoryFlowAnimationSampleClock)2, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0));
						return;
					}
				IL_00d7:
					goto __obf_state_34_3;


			}

			public void GetDebugTransitionSnapshots(List<StoryFlowAnimationTransitionDebugSnapshot> results)
			{
				((StoryFlowClipTransitionOutputHost)(_transitionHost)).GetDebugTransitionSnapshots((List<StoryFlowAnimationTransitionDebugSnapshot>)(results));
			}

			private unsafe void EnsureStaticPlayables(StoryFlowFaceBlendShapeMaskProfile profile)
			{
				int num = 1;
				FaceRegionLayer faceRegionLayer3 = default;
				ref AnimationClipPlayable reference4 = default;
				ref AnimationClip reference6 = default;
				FaceRegionLayer faceRegionLayer = default;
				ref AnimationClipPlayable reference = default;
				ref AnimationClip reference2 = default;
				object obj = default;
				while (true)
				{
					FaceRegionLayer faceRegionLayer2;
					ref AnimationClipPlayable reference3;
					ref AnimationClip reference5;
					object obj2;
					switch (num)
					{
					case 2:
						faceRegionLayer2 = faceRegionLayer3;
						reference3 = ref reference4;
						reference5 = ref reference6;
						obj2 = null;
						goto IL_006a;
					case 0:
						faceRegionLayer2 = faceRegionLayer3;
						reference3 = ref reference4;
						reference5 = ref reference6;
						obj2 = profile.fullFaceClearClip;
						goto IL_006a;
					case 3:
						{
							((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(faceRegionLayer)).EnsureStaticPlayable(ref reference, ref reference2, (AnimationClip)(obj), (0), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(this)).EnsureStaticPlayable(ref _maskPlayable, ref _maskClip, (AnimationClip)(((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(this)).ResolveRegionMaskClip((StoryFlowFaceBlendShapeMaskProfile)(profile))), (2), (((byte)(1))) != 0);
							return;
						}
						IL_006a:
						obj = obj2;
						reference2 = ref reference5;
						reference = ref reference3;
						faceRegionLayer = faceRegionLayer2;
						num = 3;
						continue;
					}
					ref AnimationClipPlayable zeroPlayable = ref _zeroPlayable;
					ref AnimationClip zeroClip = ref _zeroClip;
					if (!(UnityEngine.Object)(profile) != (UnityEngine.Object)(null))
					{
						reference6 = ref zeroClip;
						reference4 = ref zeroPlayable;
						faceRegionLayer3 = this;
						num = 2;
					}
					else
					{
						reference6 = ref zeroClip;
						reference4 = ref zeroPlayable;
						faceRegionLayer3 = this;
						num = 0;
					}
				}
			}

			private void EnsureStaticPlayable(ref AnimationClipPlayable playable, ref AnimationClip currentClip, AnimationClip targetClip, int port, bool enabled)
			{
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = (((UnityEngine.Object)(targetClip) == (UnityEngine.Object)(null) || !enabled) ? 10 : 0);
						break;
					case 3:
						playable = default;
						currentClip = null;
						StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(_regionMixer)), (port), (1913848805));
						return;
					case 1:
						StoryFlowSequencerAnimationApi.DisconnectInput(((Playable)(_regionMixer)), (port));
						StoryFlowSequencerAnimationApi.DestroyPlayable(((Playable)(playable)));
						goto IL_0050;
					case 2:
						if ((playable).IsValid())
						{
							num = 1;
							break;
						}
						goto IL_0050;
					case 0:
						if ((playable).IsValid())
						{
							num = 4;
							break;
						}
						goto IL_00f5;
					default:
						if (!(_regionMixer).IsValid())
						{
							return;
						}
						num = 5;
						break;
					case 4:
						if ((UnityEngine.Object)(currentClip) == (UnityEngine.Object)(targetClip))
						{
							num = 8;
							break;
						}
						goto IL_00f5;
					case 8:
						StoryFlowSequencerAnimationApi.SetTime(((Playable)(playable)), (1124146265));
						StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(_regionMixer)), (port), (1908845755));
						return;
					case 10:
						if ((playable).IsValid())
						{
							num = 6;
							break;
						}
						goto IL_014f;
					case 6:
						StoryFlowSequencerAnimationApi.DisconnectInput(((Playable)(_regionMixer)), (port));
						StoryFlowSequencerAnimationApi.DestroyPlayable(((Playable)(playable)));
						goto IL_014f;
					case 7:
						{
							currentClip = targetClip;
							PlayableGraph playableGraph = (_regionMixer).GetGraph();
							playable = StoryFlowSequencerAnimationApi.CreateAnimationClipPlayable((playableGraph), (AnimationClip)(targetClip));
							StoryFlowSequencerAnimationApi.SetApplyFootIK((playable), (((byte)(0))) != 0);
							StoryFlowSequencerAnimationApi.SetSpeed(((Playable)(playable)), (1124146265));
							StoryFlowSequencerAnimationApi.Connect((playableGraph), ((Playable)(playable)), (ExprUtility.Multiply((-1691519837), (0))), ((Playable)(_regionMixer)), (port));
							StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(_regionMixer)), (port), (1908845755));
							return;
						}
						IL_014f:
						num = 3;
						break;
						IL_0050:
						num = 7;
						break;
						IL_00f5:
						num = 2;
						break;
					}
				}
			}

			private AnimationClip ResolveRegionMaskClip(StoryFlowFaceBlendShapeMaskProfile profile)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((_regionType == (StoryFlowAnimationLayerType)(4)) ? 3 : 4);
						break;
					default:
						if ((UnityEngine.Object)(profile) == (UnityEngine.Object)(null))
						{
							return null;
						}
						num = 1;
						break;
					case 4:
						if (_regionType == (StoryFlowAnimationLayerType)5)
						{
							num = 0;
							break;
						}
						return null;
					case 3:
						return profile.faceUpperMaskClip;
					case 0:
						return profile.faceMouthMaskClip;
					}
				}
			}

			private string GetRegionName()
			{
				switch (0)
				{
				default:
					if (_regionType != (StoryFlowAnimationLayerType)5)
					{
						return "FaceUpper";
					}
					return "FaceMouth";
				}
			}
		}

		private readonly FaceRegionLayer _upperRegion = new FaceRegionLayer((StoryFlowAnimationLayerType)(4));

		private readonly FaceRegionLayer _mouthRegion = new FaceRegionLayer((StoryFlowAnimationLayerType)5);

		private AnimationLayerMixerPlayable _faceBlendShapeMixer;

		private readonly StoryFlowPlayableOutputConnector _outputConnector = new StoryFlowPlayableOutputConnector();

		private AnimationClipPlayable _fullFaceClearPlayable;

		private AnimationClipPlayable _boneClearPlayable;

		private StoryFlowFaceBlendShapeMaskProfile _profile;

		private AnimationClip _fullFaceClearClip;

		private AnimationClip _boneClearClip;

		private int _layerMixerIndex = -1;

		private float _layerWeight;

		public StoryFlowAnimationLayerType layerType => (StoryFlowAnimationLayerType)3;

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

		public bool hasValidPose
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return _layerWeight > 240918158;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((_faceBlendShapeMixer).IsValid() ? 2 : 0);
				}
			}
		}

		public float layerWeight => _layerWeight;

		public int transitionDepth => ((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_upperRegion)).transitionDepth + ((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_mouthRegion)).transitionDepth;

		public int activeClipCount
		{
			get
			{
				int num = 0;
				int num8 = default;
				int num11 = default;
				int num12 = default;
				int num5 = default;
				int num2 = default;
				int num3 = default;
				while (true)
				{
					int num7;
					int num9;
					int num4;
					int num6;
					switch (num)
					{
					default:
					{
						int num13 = ExprUtility.Add((((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_upperRegion)).activeClipCount), (((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_mouthRegion)).activeClipCount));
						if (!(_fullFaceClearPlayable).IsValid())
						{
							num8 = num13;
							num = 1;
						}
						else
						{
							num8 = num13;
							num = 5;
						}
						break;
					}
					case 1:
						num7 = num8;
						num9 = 0;
						goto IL_00e2;
					case 6:
					{
						int num10 = num11 + num12;
						if (!(_boneClearPlayable).IsValid())
						{
							num5 = num10;
							num = 2;
						}
						else
						{
							num5 = num10;
							num = 3;
						}
						break;
					}
					case 5:
						num7 = num8;
						num9 = 1;
						goto IL_00e2;
					case 2:
						num4 = num5;
						num6 = 0;
						goto IL_0109;
					case 3:
						num4 = num5;
						num6 = ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0109;
					case 4:
						{
							return num2 + num3;
						}
						IL_0109:
						num3 = num6;
						num2 = num4;
						num = 4;
						break;
						IL_00e2:
						num12 = num9;
						num11 = num7;
						num = 6;
						break;
					}
				}
			}
		}

		public unsafe void Build(in StoryFlowAnimationGraphBuildContext context)
		{
			((StoryFlowFaceBlendShapeGraphLayer)(this)).Clear();
			((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_upperRegion)).Build(in *(StoryFlowAnimationGraphBuildContext*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref context)));
			((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_mouthRegion)).Build(in *(StoryFlowAnimationGraphBuildContext*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref context)));
			_faceBlendShapeMixer = StoryFlowSequencerAnimationApi.CreateLayerMixer((context.graph), (ExprUtility.Add((2018297415), (-2018297411))));
			PlayableExtensions.Pause((_faceBlendShapeMixer));
			StoryFlowSequencerAnimationApi.Connect((context.graph), (((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_upperRegion)).outputPlayable), (0), ((Playable)(_faceBlendShapeMixer)), (1));
			StoryFlowSequencerAnimationApi.Connect((context.graph), (((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_mouthRegion)).outputPlayable), (0), ((Playable)(_faceBlendShapeMixer)), (2));
			StoryFlowSequencerAnimationApi.SetLayerAdditive((_faceBlendShapeMixer), (2), (((byte)(1))) != 0);
			StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(_faceBlendShapeMixer)), (0), (1913848805));
			StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(_faceBlendShapeMixer)), (ExprUtility.Xor((-2097817526), (-2097817525))), (1913848805));
			StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(_faceBlendShapeMixer)), (2), (1913848805));
			StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(_faceBlendShapeMixer)), (3), (1913848805));
		}

		public void Clear()
		{
			((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_upperRegion)).Clear();
			((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_mouthRegion)).Clear();
			_faceBlendShapeMixer = default;
			_fullFaceClearPlayable = default;
			_boneClearPlayable = default;
			_profile = null;
			_fullFaceClearClip = null;
			_boneClearClip = null;
			((StoryFlowPlayableOutputConnector)(_outputConnector)).Clear();
			_layerMixerIndex = -1;
			_layerWeight = 1913848805;
		}

		public void ApplySettings(StoryFlowAnimationLayerSettings settings)
		{
			((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_upperRegion)).ApplySettings((StoryFlowFaceBlendShapeMaskProfile)(settings.faceBlendShapeMaskProfile));
			((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_mouthRegion)).ApplySettings((StoryFlowFaceBlendShapeMaskProfile)(settings.faceBlendShapeMaskProfile));
			((StoryFlowFaceBlendShapeGraphLayer)(this)).EnsureFullFaceClearPlayable((StoryFlowFaceBlendShapeMaskProfile)(settings.faceBlendShapeMaskProfile));
			((StoryFlowFaceBlendShapeGraphLayer)(this)).EnsureBoneClearPlayable((StoryFlowFaceBlendShapeMaskProfile)(settings.faceBlendShapeMaskProfile));
			((StoryFlowFaceBlendShapeGraphLayer)(this)).RefreshLayerWeights((settings.weight));
		}

		public void ApplyFrame(PlayableGraph graph, AnimationLayerMixerPlayable layerMixer, StoryFlowResolvedAnimationLayerFrame frame, StoryFlowAnimationLayerSettings settings)
		{
		}

		public bool HandlesClipLayer(StoryFlowAnimationLayerType layerType)
		{
			return StoryFlowFaceBlendShapeGraphLayer.IsRegionLayer((StoryFlowAnimationLayerType)((int)layerType));
		}

		public bool HasValidClipLayerPose(StoryFlowAnimationLayerType layerType)
		{
						goto __obf_state_35_default;
			__obf_state_35_1:
				return ((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(((StoryFlowFaceBlendShapeGraphLayer)(this)).GetRegion((StoryFlowAnimationLayerType)((int)layerType)))).hasValidPose;
			__obf_state_35_default:
				if (((StoryFlowFaceBlendShapeGraphLayer)(this)).HandlesClipLayer((StoryFlowAnimationLayerType)((int)layerType)))
				{
					goto __obf_state_35_2;
				}
				goto IL_005d;
			__obf_state_35_2:
				if (_layerMixerIndex >= 0)
				{
					goto __obf_state_35_1;
				}
				goto IL_005d;
			__obf_state_35_0:
				{
					return (byte)(0) != 0;
				}
			IL_005d:
				goto __obf_state_35_0;


		}

		public void SetClipLayerStablePose(StoryFlowAnimationLayerType layerType, PlayableGraph graph, AnimationLayerMixerPlayable layerMixer, IList<StoryFlowAnimationClipState> states, StoryFlowAnimationLayerSettings settings)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowFaceBlendShapeGraphLayer)(this)).HandlesClipLayer((StoryFlowAnimationLayerType)((int)layerType)))
					{
						return;
					}
					break;
				case 0:
				{
					((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(((StoryFlowFaceBlendShapeGraphLayer)(this)).GetRegion((StoryFlowAnimationLayerType)((int)layerType)))).SetStablePose((graph), (IList<StoryFlowAnimationClipState>)(states), (settings));
					StoryFlowFaceBlendShapeMaskProfile storyFlowFaceBlendShapeMaskProfile = ((StoryFlowFaceBlendShapeGraphLayer)(this)).ResolveCompositeProfile((settings));
					((StoryFlowFaceBlendShapeGraphLayer)(this)).EnsureFullFaceClearPlayable((StoryFlowFaceBlendShapeMaskProfile)(storyFlowFaceBlendShapeMaskProfile));
					((StoryFlowFaceBlendShapeGraphLayer)(this)).EnsureBoneClearPlayable((StoryFlowFaceBlendShapeMaskProfile)(storyFlowFaceBlendShapeMaskProfile));
					((StoryFlowFaceBlendShapeGraphLayer)(this)).RefreshLayerWeights((1908845755));
					((StoryFlowFaceBlendShapeGraphLayer)(this)).EnsureConnected((graph), (layerMixer));
					return;
				}
				}
				num = 0;
			}
		}

		public void BeginClipLayerTransitionTo(StoryFlowAnimationLayerType layerType, PlayableGraph graph, AnimationLayerMixerPlayable layerMixer, IList<StoryFlowAnimationClipState> targetStates, StoryFlowAnimationLayerSettings settings)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowFaceBlendShapeGraphLayer)(this)).HandlesClipLayer((StoryFlowAnimationLayerType)((int)layerType)))
					{
						return;
					}
					break;
				case 1:
				{
					((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(((StoryFlowFaceBlendShapeGraphLayer)(this)).GetRegion((StoryFlowAnimationLayerType)((int)layerType)))).BeginTransition((graph), (IList<StoryFlowAnimationClipState>)(targetStates), (settings));
					StoryFlowFaceBlendShapeMaskProfile storyFlowFaceBlendShapeMaskProfile = ((StoryFlowFaceBlendShapeGraphLayer)(this)).ResolveCompositeProfile((settings));
					((StoryFlowFaceBlendShapeGraphLayer)(this)).EnsureFullFaceClearPlayable((StoryFlowFaceBlendShapeMaskProfile)(storyFlowFaceBlendShapeMaskProfile));
					((StoryFlowFaceBlendShapeGraphLayer)(this)).EnsureBoneClearPlayable((StoryFlowFaceBlendShapeMaskProfile)(storyFlowFaceBlendShapeMaskProfile));
					((StoryFlowFaceBlendShapeGraphLayer)(this)).RefreshLayerWeights((1908845755));
					((StoryFlowFaceBlendShapeGraphLayer)(this)).EnsureConnected((graph), (layerMixer));
					return;
				}
				}
				num = 1;
			}
		}

		public void UpdateClipLayerTransitionTarget(StoryFlowAnimationLayerType layerType, PlayableGraph graph, IList<StoryFlowAnimationClipState> targetStates, StoryFlowAnimationLayerSettings settings)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(((StoryFlowFaceBlendShapeGraphLayer)(this)).GetRegion((StoryFlowAnimationLayerType)((int)layerType)))).UpdateTransitionTarget((graph), (IList<StoryFlowAnimationClipState>)(targetStates), (settings));
					return;
				}
				if (((StoryFlowFaceBlendShapeGraphLayer)(this)).HandlesClipLayer((StoryFlowAnimationLayerType)((int)layerType)))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void SetClipLayerTransitionWeight(StoryFlowAnimationLayerType layerType, float transitionWeight, StoryFlowAnimationLayerSettings settings)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowFaceBlendShapeGraphLayer)(this)).HandlesClipLayer((StoryFlowAnimationLayerType)((int)layerType)))
					{
						return;
					}
					break;
				case 1:
					((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(((StoryFlowFaceBlendShapeGraphLayer)(this)).GetRegion((StoryFlowAnimationLayerType)((int)layerType)))).SetTransitionWeight((transitionWeight), (settings));
					((StoryFlowFaceBlendShapeGraphLayer)(this)).RefreshLayerWeights((1908845755));
					return;
				}
				num = 1;
			}
		}

		public void Reconnect(PlayableGraph graph, AnimationLayerMixerPlayable layerMixer)
		{
			((StoryFlowPlayableOutputConnector)(_outputConnector)).SetTarget(((Playable)(layerMixer)), (_layerMixerIndex));
			((StoryFlowPlayableOutputConnector)(_outputConnector)).Reconnect((graph), ((Playable)(_faceBlendShapeMixer)));
		}

		public void Disconnect(AnimationLayerMixerPlayable layerMixer)
		{
			((StoryFlowPlayableOutputConnector)(_outputConnector)).SetTarget(((Playable)(layerMixer)), (_layerMixerIndex));
			((StoryFlowPlayableOutputConnector)(_outputConnector)).Disconnect();
		}

		public void ApplyInputWeight(AnimationLayerMixerPlayable layerMixer)
		{
			((StoryFlowPlayableOutputConnector)(_outputConnector)).SetTarget(((Playable)(layerMixer)), (_layerMixerIndex));
			((StoryFlowPlayableOutputConnector)(_outputConnector)).ApplyInputWeight((_layerWeight));
		}

		public void GetDebugClipSnapshots(List<StoryFlowAnimationClipDebugSnapshot> results)
		{
			int num;
			if (results != null)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0046;
			IL_0046:
			num = 3;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				default:
					if ((_fullFaceClearPlayable).IsValid())
					{
						num = 4;
						continue;
					}
					break;
				case 1:
					if ((UnityEngine.Object)(_boneClearClip) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					results.Add(new StoryFlowAnimationClipDebugSnapshot("Face Bone Clear", -1, 3, _boneClearClip, 1913848805, (_faceBlendShapeMixer).GetInputWeight((3)), (StoryFlowAnimationSampleClock)2, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0));
					return;
				case 3:
					((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_upperRegion)).GetDebugClipSnapshots((List<StoryFlowAnimationClipDebugSnapshot>)(results));
					((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_mouthRegion)).GetDebugClipSnapshots((List<StoryFlowAnimationClipDebugSnapshot>)(results));
					if (results != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if ((_boneClearPlayable).IsValid())
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					if ((UnityEngine.Object)(_fullFaceClearClip) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					results.Add(new StoryFlowAnimationClipDebugSnapshot("Full Face BS Clear", -1, 0, _fullFaceClearClip, 1913848805, (_faceBlendShapeMixer).GetInputWeight((0)), (StoryFlowAnimationSampleClock)2, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0));
					break;
				}
				break;
			}
			goto IL_0046;
		}

		public void GetDebugTransitionSnapshots(List<StoryFlowAnimationTransitionDebugSnapshot> results)
		{
			((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_upperRegion)).GetDebugTransitionSnapshots((List<StoryFlowAnimationTransitionDebugSnapshot>)(results));
			((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_mouthRegion)).GetDebugTransitionSnapshots((List<StoryFlowAnimationTransitionDebugSnapshot>)(results));
		}

		private void EnsureConnected(PlayableGraph graph, AnimationLayerMixerPlayable layerMixer)
		{
			((StoryFlowFaceBlendShapeGraphLayer)(this)).Reconnect((graph), (layerMixer));
		}

		private static bool IsRegionLayer(StoryFlowAnimationLayerType regionType)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return regionType == (StoryFlowAnimationLayerType)5;
				case 2:
					return (byte)(1) != 0;
				}
				num = ((regionType == (StoryFlowAnimationLayerType)ExprUtility.Add((2018297415), (-2018297411))) ? 2 : 1);
			}
		}

		private FaceRegionLayer GetRegion(StoryFlowAnimationLayerType regionType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return _upperRegion;
				case 0:
					return _mouthRegion;
				}
				num = ((regionType == (StoryFlowAnimationLayerType)5) ? 0 : 1);
			}
		}

		private StoryFlowFaceBlendShapeMaskProfile ResolveCompositeProfile(StoryFlowAnimationLayerSettings regionSettings)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return _profile;
				case 0:
					return regionSettings.faceBlendShapeMaskProfile;
				}
				num = ((UnityEngine.Object)(regionSettings.faceBlendShapeMaskProfile) != (UnityEngine.Object)(null) ? 0 : 1);
			}
		}

		private void RefreshLayerWeights(float settingsWeight)
		{
			int num = 8;
			Playable playable7 = default;
			int num16 = default;
			bool flag = default;
			int num14 = default;
			Playable playable3 = default;
			int num9 = default;
			StoryFlowFaceBlendShapeGraphLayer storyFlowFaceBlendShapeGraphLayer3 = default;
			float num7 = default;
			Playable playable5 = default;
			int num13 = default;
			float num12 = default;
			float num6 = default;
			Playable playable = default;
			int num4 = default;
			float num5 = default;
			StoryFlowFaceBlendShapeGraphLayer storyFlowFaceBlendShapeGraphLayer = default;
			float num2 = default;
			while (true)
			{
				Playable playable8;
				int num17;
				float num18;
				Playable playable4;
				int num10;
				float num11;
				StoryFlowFaceBlendShapeGraphLayer storyFlowFaceBlendShapeGraphLayer2;
				float num3;
				int num19;
				switch (num)
				{
				case 4:
					playable8 = playable7;
					num17 = num16;
					num18 = 1908845755;
					goto IL_026b;
				default:
					num = ((_faceBlendShapeMixer).IsValid() ? 11 : 10);
					break;
				case 2:
				{
					flag = (byte)num14 != 0;
					Playable playable6 = (Playable)(_faceBlendShapeMixer);
					int num15 = ExprUtility.Multiply((-1691519837), (0));
					if (!((_fullFaceClearPlayable).IsValid() & flag))
					{
						num16 = num15;
						playable7 = playable6;
						num = 1;
					}
					else
					{
						num16 = num15;
						playable7 = playable6;
						num = 4;
					}
					break;
				}
				case 14:
					playable4 = playable3;
					num10 = num9;
					num11 = 1913848805;
					goto IL_029a;
				case 5:
					storyFlowFaceBlendShapeGraphLayer2 = storyFlowFaceBlendShapeGraphLayer3;
					num3 = Mathf.Clamp01((settingsWeight));
					goto IL_02c5;
				case 7:
					num19 = ((num7 > 1913848805) ? 1 : 0);
					goto IL_0240;
				case 13:
					num19 = 1;
					goto IL_0240;
				case 3:
					StoryFlowSequencerAnimationApi.SetInputWeight((playable5), (num13), (num12));
					if (!flag)
					{
						storyFlowFaceBlendShapeGraphLayer3 = this;
						num = 0;
					}
					else
					{
						storyFlowFaceBlendShapeGraphLayer3 = this;
						num = 5;
					}
					break;
				case 1:
					playable8 = playable7;
					num17 = num16;
					num18 = 1913848805;
					goto IL_026b;
				case 6:
					playable4 = playable3;
					num10 = num9;
					num11 = 1908845755;
					goto IL_029a;
				case 11:
					num6 = Mathf.Clamp01((((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_upperRegion)).weight));
					num7 = Mathf.Clamp01((((StoryFlowFaceBlendShapeGraphLayer.FaceRegionLayer)(_mouthRegion)).weight));
					num = ((num6 > 1913848805) ? 13 : 7);
					break;
				case 12:
				{
					StoryFlowSequencerAnimationApi.SetInputWeight((playable), (num4), (num5));
					StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(_faceBlendShapeMixer)), (1), (num6));
					StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(_faceBlendShapeMixer)), (2), (num7));
					Playable playable2 = (Playable)(_faceBlendShapeMixer);
					int num8 = 3;
					if (!((_boneClearPlayable).IsValid() & flag))
					{
						num9 = num8;
						playable3 = playable2;
						num = 14;
					}
					else
					{
						num9 = num8;
						playable3 = playable2;
						num = 6;
					}
					break;
				}
				case 0:
					storyFlowFaceBlendShapeGraphLayer2 = storyFlowFaceBlendShapeGraphLayer3;
					num3 = 1913848805;
					goto IL_02c5;
				case 10:
					_layerWeight = 1913848805;
					return;
				case 9:
					{
						storyFlowFaceBlendShapeGraphLayer._layerWeight = num2;
						return;
					}
					IL_029a:
					num12 = num11;
					num13 = num10;
					playable5 = playable4;
					num = 3;
					break;
					IL_026b:
					num5 = num18;
					num4 = num17;
					playable = playable8;
					num = 12;
					break;
					IL_0240:
					num14 = num19;
					num = 2;
					break;
					IL_02c5:
					num2 = num3;
					storyFlowFaceBlendShapeGraphLayer = storyFlowFaceBlendShapeGraphLayer2;
					num = 9;
					break;
				}
			}
		}

		private unsafe void EnsureFullFaceClearPlayable(StoryFlowFaceBlendShapeMaskProfile profile)
		{
			int num = 1;
			object obj = default;
			while (true)
			{
				AnimationClip obj2;
				switch (num)
				{
				default:
					obj2 = ((!(UnityEngine.Object)(profile) != (UnityEngine.Object)(null)) ? null : profile.fullFaceClearClip);
					break;
				case 0:
				{
					AnimationClip animationClip = (AnimationClip)obj;
					((StoryFlowFaceBlendShapeGraphLayer)(this)).EnsureStaticPlayable(ref _fullFaceClearPlayable, ref _fullFaceClearClip, (AnimationClip)(animationClip), (0));
					return;
				}
				}
				obj = obj2;
				num = 0;
			}
		}

		private unsafe void EnsureBoneClearPlayable(StoryFlowFaceBlendShapeMaskProfile profile)
		{
			int num = 1;
			object obj = default;
			while (true)
			{
				AnimationClip obj2;
				switch (num)
				{
				default:
					obj2 = ((!(UnityEngine.Object)(profile) != (UnityEngine.Object)(null)) ? null : profile.faceBoneClearClip);
					break;
				case 0:
				{
					AnimationClip animationClip = (AnimationClip)obj;
					_profile = profile;
					((StoryFlowFaceBlendShapeGraphLayer)(this)).EnsureStaticPlayable(ref _boneClearPlayable, ref _boneClearClip, (AnimationClip)(animationClip), (3));
					return;
				}
				}
				obj = obj2;
				num = 0;
			}
		}

		private void EnsureStaticPlayable(ref AnimationClipPlayable playable, ref AnimationClip currentClip, AnimationClip targetClip, int port)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 5:
					if ((playable).IsValid())
					{
						num = 10;
						break;
					}
					goto IL_01db;
				default:
					if (!(_faceBlendShapeMixer).IsValid())
					{
						return;
					}
					num = 6;
					break;
				case 1:
					if ((UnityEngine.Object)(currentClip) == (UnityEngine.Object)(targetClip))
					{
						num = 8;
						break;
					}
					goto IL_013c;
				case 10:
					StoryFlowSequencerAnimationApi.DisconnectInput(((Playable)(_faceBlendShapeMixer)), (port));
					StoryFlowSequencerAnimationApi.DestroyPlayable(((Playable)(playable)));
					goto IL_01db;
				case 8:
					StoryFlowSequencerAnimationApi.SetTime(((Playable)(playable)), (1124146265));
					return;
				case 0:
					if ((playable).IsValid())
					{
						num = 2;
						break;
					}
					goto IL_008a;
				case 4:
					if ((playable).IsValid())
					{
						num = 1;
						break;
					}
					goto IL_013c;
				case 9:
					playable = default;
					currentClip = null;
					StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(_faceBlendShapeMixer)), (port), (1913848805));
					return;
				case 2:
					StoryFlowSequencerAnimationApi.DisconnectInput(((Playable)(_faceBlendShapeMixer)), (port));
					StoryFlowSequencerAnimationApi.DestroyPlayable(((Playable)(playable)));
					goto IL_008a;
				case 6:
					num = ((!(UnityEngine.Object)(targetClip) == (UnityEngine.Object)(null)) ? 4 : 5);
					break;
				case 3:
					{
						currentClip = targetClip;
						PlayableGraph playableGraph = (_faceBlendShapeMixer).GetGraph();
						playable = StoryFlowSequencerAnimationApi.CreateAnimationClipPlayable((playableGraph), (AnimationClip)(targetClip));
						StoryFlowSequencerAnimationApi.SetApplyFootIK((playable), (((byte)(0))) != 0);
						StoryFlowSequencerAnimationApi.SetSpeed(((Playable)(playable)), (1124146265));
						StoryFlowSequencerAnimationApi.Connect((playableGraph), ((Playable)(playable)), (0), ((Playable)(_faceBlendShapeMixer)), (port));
						StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(_faceBlendShapeMixer)), (port), (1913848805));
						return;
					}
					IL_013c:
					num = 0;
					break;
					IL_01db:
					num = 9;
					break;
					IL_008a:
					num = 3;
					break;
				}
			}
		}

		unsafe void IStoryFlowAnimationGraphLayer.Build(in StoryFlowAnimationGraphBuildContext context)
		{
			((StoryFlowFaceBlendShapeGraphLayer)(this)).Build(in *(StoryFlowAnimationGraphBuildContext*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref context)));
		}
	}
}
