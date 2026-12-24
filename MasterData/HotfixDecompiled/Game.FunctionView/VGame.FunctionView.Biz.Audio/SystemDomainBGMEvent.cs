namespace VGame.FunctionView.Biz.Audio
{
	[Event(SceneType.Client)]
	public class SystemDomainBGMEvent : AEvent<Evt_SystemDomainBGM>
	{
		private const int NextExactScore = 2;

		private const int PrevExactScore = 1;

		protected override void Run(Scene scene, Evt_SystemDomainBGM evt)
		{
			int num = 0;
			CSystemDomainAudioMusic cSystemDomainAudioMusic = default;
			CSystemDomainAudioMusic cSystemDomainAudioMusic2 = default;
			BattleStateComponent battleStateComponent = default;
			while (true)
			{
				CSystemDomainAudioMusic cSystemDomainAudioMusic3;
				switch (num)
				{
				case 4:
					cSystemDomainAudioMusic = cSystemDomainAudioMusic2;
					if (cSystemDomainAudioMusic == null)
					{
						return;
					}
					num = 7;
					break;
				case 2:
					cSystemDomainAudioMusic3 = SystemDomainBGMEvent.FindSystemDomainMusic((ESystemDomainType)((int)evt.PrevDomain), (ESystemDomainType)((int)evt.NextDomain), (AudioSignal)((int)evt.Signal));
					goto IL_0198;
				case 1:
					cSystemDomainAudioMusic3 = ((TbSystemDomainAudioMusic)(((Tables)(CfgManager.tables)).TbSystemDomainAudioMusic)).Get((ESystemDomainType)((int)evt.PrevDomain), (ESystemDomainType)((int)evt.NextDomain), (AudioSignal)((int)evt.Signal));
					if (cSystemDomainAudioMusic3 == null)
					{
						cSystemDomainAudioMusic2 = cSystemDomainAudioMusic3;
						num = 2;
						break;
					}
					goto IL_0198;
				default:
					if (evt.Signal == (AudioSignal)600001)
					{
						num = 5;
						break;
					}
					goto IL_0110;
				case 3:
					battleStateComponent = BattleAPI.GetCurrentBattleState((Scene)(scene));
					if (battleStateComponent != null)
					{
						num = 6;
						break;
					}
					goto IL_0110;
				case 5:
					if (evt.ExitingSceneType == (ESceneType)ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 3;
						break;
					}
					goto IL_0110;
				case 6:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					Evt_BattleAudio evt_BattleAudio = new Evt_BattleAudio
					{
						dungeonID = ((BattleStateComponent)(battleStateComponent)).BattleId,
						stageType = (CommonState)(24),
						signalState = (SignalStateType)(0)
					};
					TraceRt.ViewEnter((474513372));
					((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_BattleAudio));
					TraceRt.ViewExit();
					goto IL_0110;
				}
				case 7:
					{
						((VGameAudioManager)(VGameAudioManager.Instance)).PlayBGMList((List<AudioPlayInfo>)(((CSystemDomainAudioMusic)(cSystemDomainAudioMusic)).AudioList), (HashSet<ulong>)(null));
						Log.LogInfo((string)("[System][Domain] 系统切换播放 BGM 成功，上一个系统：{0}，下一个系统：{1}，信号时机：{2}，实际匹配的上一个系统：{3}，实际匹配的下一个系统：{4}"), (ESystemDomainType)((int)evt.PrevDomain), (ESystemDomainType)((int)evt.NextDomain), (AudioSignal)((int)evt.Signal), (ESystemDomainType)((int)((CSystemDomainAudioMusic)(cSystemDomainAudioMusic)).PrevSystemDomain), (ESystemDomainType)((int)((CSystemDomainAudioMusic)(cSystemDomainAudioMusic)).NextSystemDomain));
						return;
					}
					IL_0198:
					cSystemDomainAudioMusic2 = cSystemDomainAudioMusic3;
					num = 4;
					break;
					IL_0110:
					num = 1;
					break;
				}
			}
		}

		private unsafe static CSystemDomainAudioMusic FindSystemDomainMusic(ESystemDomainType prevDomain, ESystemDomainType nextDomain, AudioSignal signal)
		{
			switch (0)
			{
			default:
			{
				CSystemDomainAudioMusic result = null;
				int num = -1;
				List<CSystemDomainAudioMusic>.Enumerator enumerator = ((TbSystemDomainAudioMusic)(((Tables)(CfgManager.tables)).TbSystemDomainAudioMusic)).DataList.GetEnumerator();
				try
				{
					CSystemDomainAudioMusic current = default;
					int num5 = default;
					int num4 = default;
					int num3 = default;
					while (true)
					{
						IL_00a6:
						int num2 = 5;
						while (true)
						{
							switch (num2)
							{
							case 2:
								if (TryGetDomainMatchScore((ESystemDomainType)((int)((CSystemDomainAudioMusic)(current)).PrevSystemDomain), (ESystemDomainType)((int)prevDomain), (ExprUtility.Xor((-2097817526), (-2097817525))), out *(int*)((UIntPtr)(&num5))))
								{
									num2 = 3;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (((CSystemDomainAudioMusic)(current)).AudioSignal == signal)
								{
									num2 = 0;
									continue;
								}
								break;
							case 4:
								num = num4;
								result = current;
								if (num != 3)
								{
									break;
								}
								goto end_IL_0055;
							case 5:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0055;
								}
								num2 = 1;
								continue;
							case 3:
								num4 = num3 + num5;
								if (num4 > num)
								{
									num2 = 4;
									continue;
								}
								break;
							case 0:
								if (TryGetDomainMatchScore((ESystemDomainType)((int)((CSystemDomainAudioMusic)(current)).NextSystemDomain), (ESystemDomainType)((int)nextDomain), (2), out *(int*)((UIntPtr)(&num3))))
								{
									num2 = 2;
									continue;
								}
								break;
							}
							goto IL_00a6;
							continue;
							end_IL_0055:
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
				return result;
			}
			}
		}
	}
}
