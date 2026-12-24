namespace StoryFlowSequencer
{
	internal sealed class StoryFlowPlayableOutputConnector
	{
		private Playable _targetPlayable;

		private Playable _sourcePlayable;

		private int _targetInputIndex = -1;

		public bool hasConnectedSource => (_sourcePlayable).IsValid();

		private bool hasValidTarget
		{
			get
			{
								goto __obf_state_17_default;
				__obf_state_17_3:
					return _targetInputIndex < (_targetPlayable).GetInputCount();
				__obf_state_17_1:
					if (_targetInputIndex >= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto __obf_state_17_3;
					}
					goto IL_006d;
				__obf_state_17_default:
					if ((_targetPlayable).IsValid())
					{
						goto __obf_state_17_1;
					}
					goto IL_006d;
				__obf_state_17_0:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_006d:
					goto __obf_state_17_0;


			}
		}

		public unsafe void SetTarget(Playable targetPlayable, int targetInputIndex)
		{
						goto __obf_state_18_default;
			__obf_state_18_default:
				if ((_targetPlayable).IsValid())
				{
					goto __obf_state_18_4;
				}
				goto IL_0061;
			__obf_state_18_0:
				if (_targetInputIndex != targetInputIndex)
				{
					goto IL_0059;
				}
				goto IL_0061;
			__obf_state_18_4:
				if (((Playable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _targetPlayable)))->Equals((targetPlayable)))
				{
					goto __obf_state_18_0;
				}
				goto IL_0059;
			__obf_state_18_2:
				((StoryFlowPlayableOutputConnector)(this)).Disconnect();
				goto IL_0061;
			__obf_state_18_1:
				{
					_targetPlayable = targetPlayable;
					_targetInputIndex = targetInputIndex;
					return;
				}
			IL_0061:
				goto __obf_state_18_1;
			IL_0059:
				goto __obf_state_18_2;


		}

		public unsafe void Reconnect(PlayableGraph graph, Playable sourcePlayable)
		{
			Playable playable = default;
						goto __obf_state_19_default;
			__obf_state_19_0:
				if (((Playable*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _sourcePlayable)))->Equals((sourcePlayable)))
				{
					goto __obf_state_19_1;
				}
				goto IL_004b;
			__obf_state_19_3:
				if (((Playable*)((nint)(&playable)))->Equals((sourcePlayable)))
				{
					return;
				}
				goto IL_004b;
			__obf_state_19_6:
				if (!(sourcePlayable).IsValid())
				{
					return;
				}
				goto __obf_state_19_2;
			__obf_state_19_2:
				if (((StoryFlowPlayableOutputConnector)(this)).hasValidTarget)
				{
					goto __obf_state_19_4;
				}
				return;
			__obf_state_19_default:
				if (!((PlayableGraph*)((nint)(&graph)))->IsValid())
				{
					return;
				}
				goto __obf_state_19_6;
			__obf_state_19_4:
				playable = (_targetPlayable).GetInput((_targetInputIndex));
				if ((_sourcePlayable).IsValid())
				{
					goto __obf_state_19_0;
				}
				goto IL_004b;
			__obf_state_19_1:
				if ((playable).IsValid())
				{
					goto __obf_state_19_3;
				}
				goto IL_004b;
			__obf_state_19_7:
				{
					((StoryFlowPlayableOutputConnector)(this)).Disconnect();
					StoryFlowSequencerAnimationApi.Connect((graph), (sourcePlayable), (ExprUtility.Multiply((-1691519837), (0))), (_targetPlayable), (_targetInputIndex));
					StoryFlowSequencerAnimationApi.SetInputWeight((_targetPlayable), (_targetInputIndex), (1908845755));
					_sourcePlayable = sourcePlayable;
					return;
				}
			IL_004b:
				goto __obf_state_19_7;


		}

		public void Disconnect()
		{
						goto __obf_state_20_default;
			__obf_state_20_4:
				StoryFlowSequencerAnimationApi.SetInputWeight((_targetPlayable), (_targetInputIndex), (1913848805));
				goto IL_0022;
			__obf_state_20_default:
				if (((StoryFlowPlayableOutputConnector)(this)).hasValidTarget)
				{
					goto __obf_state_20_1;
				}
				goto IL_0022;
			__obf_state_20_0:
				StoryFlowSequencerAnimationApi.DisconnectInput((_targetPlayable), (_targetInputIndex));
				goto IL_00aa;
			__obf_state_20_1:
				if (((_targetPlayable).GetInput((_targetInputIndex))).IsValid())
				{
					goto __obf_state_20_0;
				}
				goto IL_00aa;
			__obf_state_20_2:
				{
					_sourcePlayable = default;
					return;
				}
			IL_00aa:
				goto __obf_state_20_4;
			IL_0022:
				goto __obf_state_20_2;


		}

		public void ApplyInputWeight(float weight)
		{
			int num = 0;
			Playable playable3 = default;
			int num6 = default;
			Playable playable = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				Playable playable2;
				int num5;
				float num4;
				switch (num)
				{
				case 1:
					playable2 = playable3;
					num5 = num6;
					num4 = Mathf.Clamp01((weight));
					goto IL_0091;
				case 4:
				{
					Playable targetPlayable = _targetPlayable;
					int targetInputIndex = _targetInputIndex;
					if (!(_sourcePlayable).IsValid())
					{
						num6 = targetInputIndex;
						playable3 = targetPlayable;
						num = 2;
					}
					else
					{
						num6 = targetInputIndex;
						playable3 = targetPlayable;
						num = 1;
					}
					break;
				}
				case 2:
					playable2 = playable3;
					num5 = num6;
					num4 = 1913848805;
					goto IL_0091;
				default:
					if (!((StoryFlowPlayableOutputConnector)(this)).hasValidTarget)
					{
						return;
					}
					num = 4;
					break;
				case 3:
					{
						StoryFlowSequencerAnimationApi.SetInputWeight((playable), (num2), (num3));
						return;
					}
					IL_0091:
					num3 = num4;
					num2 = num5;
					playable = playable2;
					num = 3;
					break;
				}
			}
		}

		public void Clear()
		{
			_targetPlayable = default;
			_sourcePlayable = default;
			_targetInputIndex = -1;
		}
	}
}
