namespace StoryFlowSequencer
{
	public sealed class StoryFlowMirrorSlotPostProcessor : IStoryFlowPoseSlotPostProcessor
	{
		private sealed class SlotMirrorState
		{
			public AnimationScriptPlayable playable;

			public StoryFlowMirrorPoseJob job;

			public bool mirrorEnabled;
		}

		private readonly SlotMirrorState[] _slotStates;

		private readonly StoryFlowMirrorPoseCache _cache;

		public bool isAvailable
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((StoryFlowMirrorPoseCache)(_cache)).isValid;
					case 1:
						return (byte)(0) != 0;
					}
					num = ((_cache != null) ? 2 : 1);
				}
			}
		}

		public StoryFlowMirrorSlotPostProcessor(StoryFlowMirrorPoseCache cache)
		{
			int num2 = default;
						goto __obf_state_13_default;
			__obf_state_13_0:
				_slotStates[num2] = new SlotMirrorState();
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0040;
			__obf_state_13_2:
				if (num2 < _slotStates.Length)
				{
					goto __obf_state_13_0;
				}
				return;
			__obf_state_13_default:
				{
					_slotStates = new SlotMirrorState[4];
					base..ctor();
					_cache = cache;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0040;
				}
			IL_0040:
				goto __obf_state_13_2;


		}

		public unsafe Playable CreateSlotPostProcessor(PlayableGraph graph, int slotPort)
		{
			SlotMirrorState slotMirrorState = default;
						goto __obf_state_14_default;
			__obf_state_14_1:
				return Playable.Null;
			__obf_state_14_3:
				if (!((StoryFlowMirrorSlotPostProcessor)(this)).TryGetSlotState((slotPort), out *(StoryFlowMirrorSlotPostProcessor.SlotMirrorState*)((UIntPtr)(&slotMirrorState))))
				{
					goto IL_004a;
				}
				goto __obf_state_14_0;
			__obf_state_14_default:
				if (((StoryFlowMirrorSlotPostProcessor)(this)).isAvailable)
				{
					goto __obf_state_14_3;
				}
				goto IL_004a;
			__obf_state_14_0:
				{
					slotMirrorState.job = ((StoryFlowMirrorPoseCache)(_cache)).CreateJob(((slotMirrorState.mirrorEnabled ? ((byte)1) : ((byte)0))) != 0);
					slotMirrorState.playable = StoryFlowSequencerAnimationApi.CreateScriptPlayable((graph), (slotMirrorState.job), (1));
					StoryFlowSequencerAnimationApi.SetProcessInputs((slotMirrorState.playable), (((byte)(1))) != 0);
					StoryFlowSequencerAnimationApi.SetInputWeight(((Playable)(slotMirrorState.playable)), (0), (1908845755));
					return (Playable)(slotMirrorState.playable);
				}
			IL_004a:
				goto __obf_state_14_1;


		}

		public unsafe void ApplySlotState(int slotPort, in StoryFlowAnimationClipState state)
		{
			SlotMirrorState slotMirrorState = default;
						goto __obf_state_15_default;
			__obf_state_15_1:
				if (!(slotMirrorState.playable).IsValid())
				{
					return;
				}
				goto __obf_state_15_3;
			__obf_state_15_3:
				if (slotMirrorState.mirrorEnabled == state.mirror)
				{
					return;
				}
				goto __obf_state_15_0;
			__obf_state_15_default:
				if (((StoryFlowMirrorSlotPostProcessor)(this)).TryGetSlotState((slotPort), out *(StoryFlowMirrorSlotPostProcessor.SlotMirrorState*)((UIntPtr)(&slotMirrorState))))
				{
					goto __obf_state_15_1;
				}
				return;
			__obf_state_15_0:
				slotMirrorState.mirrorEnabled = state.mirror;
				slotMirrorState.job.mirrorEnabled = state.mirror;
				StoryFlowSequencerAnimationApi.SetJobData((slotMirrorState.playable), (slotMirrorState.job));
				return;


		}

		public void OnSlotPlayableRebuilt(int slotPort)
		{
		}

		public unsafe void DestroySlotPostProcessor(int slotPort)
		{
			int num = 0;
			SlotMirrorState slotMirrorState = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((StoryFlowMirrorSlotPostProcessor)(this)).TryGetSlotState((slotPort), out *(StoryFlowMirrorSlotPostProcessor.SlotMirrorState*)((UIntPtr)(&slotMirrorState))))
					{
						return;
					}
					break;
				case 1:
					((StoryFlowMirrorPoseJob*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref slotMirrorState.job)))->DisposeBuffers();
					slotMirrorState.playable = default;
					slotMirrorState.job = default;
					slotMirrorState.mirrorEnabled = (byte)(0) != 0;
					return;
				}
				num = 1;
			}
		}

		private bool TryGetSlotState(int slotPort, out SlotMirrorState slotState)
		{
						goto __obf_state_16_default;
			__obf_state_16_2:
				if (slotPort >= _slotStates.Length)
				{
					goto IL_002b;
				}
				goto __obf_state_16_3;
			__obf_state_16_0:
				slotState = null;
				return (byte)(0) != 0;
			__obf_state_16_default:
				if (slotPort >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_16_2;
				}
				goto IL_002b;
			__obf_state_16_3:
				{
					slotState = _slotStates[slotPort];
					return slotState != null;
				}
			IL_002b:
				goto __obf_state_16_0;


		}

		unsafe void IStoryFlowPoseSlotPostProcessor.ApplySlotState(int slotPort, in StoryFlowAnimationClipState state)
		{
			((StoryFlowMirrorSlotPostProcessor)(this)).ApplySlotState((slotPort), in *(StoryFlowAnimationClipState*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref state)));
		}
	}
}
