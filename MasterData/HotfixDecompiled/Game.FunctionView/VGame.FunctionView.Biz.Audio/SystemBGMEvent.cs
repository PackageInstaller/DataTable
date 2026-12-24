namespace VGame.FunctionView.Biz.Audio
{
	[Event(SceneType.Client)]
	public class SystemBGMEvent : AEvent<Evt_SystemBGM>
	{
		protected override void Run(Scene scene, Evt_SystemBGM evt)
		{
			CVoiceSys cVoiceSys = default;
			CAudioMusic cAudioMusic = default;
			CCommonAudioSignal cCommonAudioSignal = default;
						goto __obf_state_403_default;
			__obf_state_403_0:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlayVoiceByOrder((List<AudioSysPlayInfo>)(((CVoiceSys)(cVoiceSys)).AudioSysList));
				return;
			__obf_state_403_1:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlayBGMList((List<AudioPlayInfo>)(((CAudioMusic)(cAudioMusic)).AudioList), (HashSet<ulong>)(null));
				goto IL_014f;
			__obf_state_403_default:
				AudioUtils.AudioSignalLogInfo((string)(ZString.Format((string)("[SystemBGMEvent] stageType:{0} signalState:{1} systemType:{2} "), (CommonState)((int)evt.stageType), (SignalStateType)((int)evt.signalState), (ESystemType)(evt.systemID))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				cCommonAudioSignal = ((TbCommonAudioSignal)(((Tables)(CfgManager.tables)).TbCommonAudioSignal)).Get((CommonState)((int)evt.stageType), (SignalStateType)((int)evt.signalState));
				if (cCommonAudioSignal == null)
				{
					return;
				}
				goto __obf_state_403_5;
			__obf_state_403_3:
				cVoiceSys = ((TbVoiceSys)(((Tables)(CfgManager.tables)).TbVoiceSys)).Get((0), (evt.systemID), (0), (ExprUtility.Multiply((-1691519837), (0))), (AudioSignal)((int)((CCommonAudioSignal)(cCommonAudioSignal)).AudioSignal));
				if (cVoiceSys == null)
				{
					goto __obf_state_403_2;
				}
				goto IL_01d1;
			__obf_state_403_2:
				cVoiceSys = ((TbVoiceSys)(((Tables)(CfgManager.tables)).TbVoiceSys)).Get((0), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (AudioSignal)((int)((CCommonAudioSignal)(cCommonAudioSignal)).AudioSignal));
				goto IL_01d1;
			__obf_state_403_5:
				{
					VGameAudioSignalSystem.PlayDefault((AudioSignal)((int)((CCommonAudioSignal)(cCommonAudioSignal)).AudioSignal));
					cAudioMusic = ((TbAudioMusic)(((Tables)(CfgManager.tables)).TbAudioMusic)).Get((0), (evt.systemID), (0), (ExprUtility.Multiply((-1691519837), (0))), (AudioSignal)((int)((CCommonAudioSignal)(cCommonAudioSignal)).AudioSignal));
					if (cAudioMusic != null)
					{
						goto __obf_state_403_1;
					}
					goto IL_014f;
				}
			IL_01d1:
				if (cVoiceSys != null)
				{
					goto __obf_state_403_0;
				}
				return;
			IL_014f:
				goto __obf_state_403_3;


		}
	}
}
