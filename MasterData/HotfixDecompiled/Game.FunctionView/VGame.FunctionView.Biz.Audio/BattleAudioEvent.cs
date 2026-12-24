namespace VGame.FunctionView.Biz.Audio
{
	[Event(SceneType.Client)]
	public class BattleAudioEvent : AEvent<Evt_BattleAudio>
	{
		protected override void Run(Scene scene, Evt_BattleAudio evt)
		{
			CAudioMusic cAudioMusic = default;
			CCommonAudioSignal cCommonAudioSignal = default;
			CVoiceSys cVoiceSys = default;
						goto __obf_state_405_default;
			__obf_state_405_0:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlayBGMList((List<AudioPlayInfo>)(((CAudioMusic)(cAudioMusic)).AudioList), (HashSet<ulong>)(null));
				goto IL_0096;
			__obf_state_405_2:
				VGameAudioSignalSystem.PlayDefault((AudioSignal)((int)((CCommonAudioSignal)(cCommonAudioSignal)).AudioSignal));
				cAudioMusic = VGameAudioSignalSystem.GetBattleMusic((evt.dungeonID), (AudioSignal)((int)((CCommonAudioSignal)(cCommonAudioSignal)).AudioSignal));
				if (cAudioMusic != null)
				{
					goto __obf_state_405_0;
				}
				goto IL_0096;
			__obf_state_405_4:
				cVoiceSys = VGameAudioSignalSystem.GetBattleVoice((evt.dungeonID), (AudioSignal)((int)((CCommonAudioSignal)(cCommonAudioSignal)).AudioSignal));
				if (cVoiceSys != null)
				{
					goto __obf_state_405_3;
				}
				return;
			__obf_state_405_default:
				cCommonAudioSignal = ((TbCommonAudioSignal)(((Tables)(CfgManager.tables)).TbCommonAudioSignal)).Get((CommonState)((int)evt.stageType), (SignalStateType)((int)evt.signalState));
				if (cCommonAudioSignal == null)
				{
					return;
				}
				goto __obf_state_405_2;
			__obf_state_405_3:
				{
					((VGameAudioManager)(VGameAudioManager.Instance)).PlayVoiceByOrder((List<AudioSysPlayInfo>)(((CVoiceSys)(cVoiceSys)).AudioSysList));
					return;
				}
			IL_0096:
				goto __obf_state_405_4;


		}
	}
}
