namespace VGame.FunctionView.Biz.Audio
{
	[Event(SceneType.Client)]
	public class SpecialAudioEvent : AEvent<Evt_SpecialAudio>
	{
		protected override void Run(Scene scene, Evt_SpecialAudio evt)
		{
			CCommonAudioSignal cCommonAudioSignal = default;
			CAudioMusic cAudioMusic = default;
						goto __obf_state_406_default;
			__obf_state_406_default:
				cCommonAudioSignal = ((TbCommonAudioSignal)(((Tables)(CfgManager.tables)).TbCommonAudioSignal)).Get((CommonState)((int)evt.stageType), (SignalStateType)((int)evt.signalState));
				if (cCommonAudioSignal == null)
				{
					return;
				}
				goto __obf_state_406_1;
			__obf_state_406_1:
				VGameAudioSignalSystem.PlayDefault((AudioSignal)((int)((CCommonAudioSignal)(cCommonAudioSignal)).AudioSignal));
				cAudioMusic = ((TbAudioMusic)(((Tables)(CfgManager.tables)).TbAudioMusic)).Get((0), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (AudioSignal)((int)((CCommonAudioSignal)(cCommonAudioSignal)).AudioSignal));
				if (cAudioMusic != null)
				{
					goto __obf_state_406_0;
				}
				return;
			__obf_state_406_0:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlayBGMList((List<AudioPlayInfo>)(((CAudioMusic)(cAudioMusic)).AudioList), (HashSet<ulong>)(null));
				return;


		}
	}
}
