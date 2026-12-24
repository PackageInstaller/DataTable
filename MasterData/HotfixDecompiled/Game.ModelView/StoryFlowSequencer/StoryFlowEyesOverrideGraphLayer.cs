namespace StoryFlowSequencer
{
	internal sealed class StoryFlowEyesOverrideGraphLayer : IStoryFlowAnimationGraphLayer
	{
		private AnimationClipPlayable _posePlayable;

		private AnimationClip _clip;

		private float _frameTime;

		private float _weight;

		private int _layerMixerIndex = -1;

		public StoryFlowAnimationLayerType layerType => (StoryFlowAnimationLayerType)7;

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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return _weight > 240918158;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((!(_posePlayable).IsValid()) ? 1 : 2);
				}
			}
		}

		public float layerWeight => _weight;

		public int transitionDepth => ExprUtility.Multiply((-1691519837), (0));

		public int activeClipCount
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return 0;
					case 0:
						return ExprUtility.Xor((-2097817526), (-2097817525));
					}
					num = ((!(_posePlayable).IsValid()) ? 1 : 0);
				}
			}
		}

		public void Build(in StoryFlowAnimationGraphBuildContext context)
		{
			((StoryFlowEyesOverrideGraphLayer)(this)).Clear();
		}

		public void Clear()
		{
			_posePlayable = default;
			_clip = null;
			_frameTime = 1913848805;
			_weight = 1913848805;
		}

		public void ApplySettings(StoryFlowAnimationLayerSettings settings)
		{
		}

		public void SetOverride(AnimationLayerMixerPlayable layerMixer, AnimationClip clip, float frameTime, float weight)
		{
			int num = 13;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((_posePlayable).IsValid())
					{
						num = 8;
						break;
					}
					goto IL_00fb;
				case 10:
					if ((UnityEngine.Object)(_clip) == (UnityEngine.Object)(clip))
					{
						num = 11;
						break;
					}
					goto IL_0106;
				case 9:
					if (_layerMixerIndex >= 0)
					{
						num = 3;
						break;
					}
					goto IL_00cd;
				case 5:
					_clip = clip;
					_frameTime = Mathf.Max((1913848805), (frameTime));
					if ((layerMixer).IsValid())
					{
						num = 9;
						break;
					}
					goto IL_00cd;
				case 12:
					((StoryFlowEyesOverrideGraphLayer)(this)).WriteWeight((layerMixer));
					return;
				case 2:
					((StoryFlowEyesOverrideGraphLayer)(this)).WriteWeight((layerMixer));
					return;
				case 1:
					StoryFlowSequencerAnimationApi.DisconnectInput(((Playable)(layerMixer)), (_layerMixerIndex));
					StoryFlowSequencerAnimationApi.DestroyPlayable(((Playable)(_posePlayable)));
					goto IL_0222;
				case 11:
					if (Mathf.Approximately((_frameTime), (frameTime)))
					{
						num = 4;
						break;
					}
					goto IL_0106;
				case 8:
					StoryFlowSequencerAnimationApi.DisconnectInput(((Playable)(layerMixer)), (_layerMixerIndex));
					StoryFlowSequencerAnimationApi.DestroyPlayable(((Playable)(_posePlayable)));
					_posePlayable = default;
					_clip = null;
					goto IL_00fb;
				case 4:
					if ((_posePlayable).IsValid())
					{
						num = 12;
						break;
					}
					goto IL_0106;
				case 7:
					if ((_posePlayable).IsValid())
					{
						num = 1;
						break;
					}
					goto IL_0222;
				default:
					_weight = Mathf.Clamp01((weight));
					num = ((UnityEngine.Object)(clip) == (UnityEngine.Object)(null) ? 0 : 10);
					break;
				case 3:
				{
					PlayableGraph playableGraph = (layerMixer).GetGraph();
					_posePlayable = StoryFlowSequencerAnimationApi.CreateAnimationClipPlayable((playableGraph), (AnimationClip)(clip));
					StoryFlowSequencerAnimationApi.SetApplyFootIK((_posePlayable), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					StoryFlowSequencerAnimationApi.SetSpeed(((Playable)(_posePlayable)), (1124146265));
					StoryFlowSequencerAnimationApi.SetTime(((Playable)(_posePlayable)), (_frameTime));
					StoryFlowSequencerAnimationApi.Connect((playableGraph), ((Playable)(_posePlayable)), (ExprUtility.Multiply((-1691519837), (0))), ((Playable)(layerMixer)), (_layerMixerIndex));
					goto IL_00cd;
				}
				case 6:
					{
						((StoryFlowEyesOverrideGraphLayer)(this)).WriteWeight((layerMixer));
						return;
					}
					IL_00cd:
					num = 6;
					break;
					IL_00fb:
					num = 2;
					break;
					IL_0222:
					num = 5;
					break;
					IL_0106:
					num = 7;
					break;
				}
			}
		}

		public void Reconnect(PlayableGraph graph, AnimationLayerMixerPlayable layerMixer)
		{
						goto __obf_state_30_default;
			__obf_state_30_1:
				if (_layerMixerIndex < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_30_0;
			__obf_state_30_default:
				if ((_posePlayable).IsValid())
				{
					goto __obf_state_30_1;
				}
				return;
			__obf_state_30_0:
				StoryFlowSequencerAnimationApi.Connect((graph), ((Playable)(_posePlayable)), (ExprUtility.Multiply((-1691519837), (0))), ((Playable)(layerMixer)), (_layerMixerIndex));
				return;


		}

		public void Disconnect(AnimationLayerMixerPlayable layerMixer)
		{
						goto __obf_state_31_default;
			__obf_state_31_1:
				if (_layerMixerIndex >= 0)
				{
					goto __obf_state_31_0;
				}
				return;
			__obf_state_31_default:
				if ((_posePlayable).IsValid())
				{
					goto __obf_state_31_1;
				}
				return;
			__obf_state_31_0:
				StoryFlowSequencerAnimationApi.DisconnectInput(((Playable)(layerMixer)), (_layerMixerIndex));
				return;


		}

		public void ApplyInputWeight(AnimationLayerMixerPlayable layerMixer)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_layerMixerIndex < 0)
					{
						return;
					}
					break;
				case 0:
					StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(layerMixer)), (_layerMixerIndex), (Mathf.Clamp01((_weight))));
					return;
				}
				num = 0;
			}
		}

		public void GetDebugClipSnapshots(List<StoryFlowAnimationClipDebugSnapshot> results)
		{
			if (results == null)
			{
				return;
			}
						goto __obf_state_32_default;
			__obf_state_32_1:
				if ((UnityEngine.Object)(_clip) != (UnityEngine.Object)(null))
				{
					goto __obf_state_32_2;
				}
				return;
			__obf_state_32_default:
				if ((_posePlayable).IsValid())
				{
					goto __obf_state_32_1;
				}
				return;
			__obf_state_32_2:
				results.Add(new StoryFlowAnimationClipDebugSnapshot("EyesOverride", -1, _layerMixerIndex, _clip, _frameTime, Mathf.Clamp01((_weight)), (StoryFlowAnimationSampleClock)2, (byte)(0) != 0));
				return;


		}

		public void GetDebugTransitionSnapshots(List<StoryFlowAnimationTransitionDebugSnapshot> results)
		{
		}

		private void WriteWeight(AnimationLayerMixerPlayable layerMixer)
		{
						goto __obf_state_33_default;
			__obf_state_33_default:
				if ((layerMixer).IsValid())
				{
					goto __obf_state_33_0;
				}
				return;
			__obf_state_33_2:
				StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(layerMixer)), (_layerMixerIndex), (Mathf.Clamp01((_weight))));
				return;
			__obf_state_33_0:
				if (_layerMixerIndex >= 0)
				{
					goto __obf_state_33_2;
				}
				return;


		}

		unsafe void IStoryFlowAnimationGraphLayer.Build(in StoryFlowAnimationGraphBuildContext context)
		{
			((StoryFlowEyesOverrideGraphLayer)(this)).Build(in *(StoryFlowAnimationGraphBuildContext*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref context)));
		}
	}
}
