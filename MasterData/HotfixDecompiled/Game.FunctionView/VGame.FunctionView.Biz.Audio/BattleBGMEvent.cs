namespace VGame.FunctionView.Biz.Audio
{
	[Event(SceneType.Client)]
	public class BattleBGMEvent : AEvent<Evt_BattleBGM>
	{
		protected override void Run(Scene scene, Evt_BattleBGM evt)
		{
			switch (0)
			{
			default:
			{
				List<EBPTag>.Enumerator enumerator = evt.stageTypeList.GetEnumerator();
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
						EBPTag current = enumerator.Current;
						BattleBGMEvent.Play((evt.dungeonID), (EBPTag)((int)current), (SignalStateType)((int)evt.signalState));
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

		private static void Play(int dungeonID, EBPTag stageType, SignalStateType signalState)
		{
			CAudioMusic cAudioMusic = default;
			CBattleAudioSignal cBattleAudioSignal = default;
						goto __obf_state_404_default;
			__obf_state_404_2:
				cAudioMusic = VGameAudioSignalSystem.GetBattleMusic((dungeonID), (AudioSignal)((int)((CBattleAudioSignal)(cBattleAudioSignal)).AudioSignal));
				if (cAudioMusic != null)
				{
					goto __obf_state_404_1;
				}
				return;
			__obf_state_404_default:
				cBattleAudioSignal = ((TbBattleAudioSignal)(((Tables)(CfgManager.tables)).TbBattleAudioSignal)).Get((EBPTag)((int)stageType), (SignalStateType)((int)signalState));
				if (cBattleAudioSignal != null)
				{
					goto __obf_state_404_2;
				}
				return;
			__obf_state_404_1:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlayBGMList((List<AudioPlayInfo>)(((CAudioMusic)(cAudioMusic)).AudioList), (HashSet<ulong>)(null));
				return;


		}
	}
}
