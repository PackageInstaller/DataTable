namespace VGame.FunctionView.Biz.Audio
{
	[Event(SceneType.Client)]
	public class LoadAudioEvent : AEvent<Evt_LoadAudio>
	{
		protected override void Run(Scene scene, Evt_LoadAudio evt)
		{
			CCommonAudioSignal cCommonAudioSignal = default;
			CAudioMusic cAudioMusic = default;
						goto __obf_state_407_default;
			__obf_state_407_1:
				VGameAudioSignalSystem.PlayDefault((AudioSignal)((int)((CCommonAudioSignal)(cCommonAudioSignal)).AudioSignal));
				cAudioMusic = ((TbAudioMusic)(((Tables)(CfgManager.tables)).TbAudioMusic)).Get((evt.dungeonID), (evt.systemID), (evt.storyID), (evt.scheduleID), (AudioSignal)((int)((CCommonAudioSignal)(cCommonAudioSignal)).AudioSignal));
				if (cAudioMusic != null)
				{
					goto __obf_state_407_0;
				}
				return;
			__obf_state_407_default:
				cCommonAudioSignal = ((TbCommonAudioSignal)(((Tables)(CfgManager.tables)).TbCommonAudioSignal)).Get((CommonState)(ExprUtility.Add((2138361805), (-2138361779))), (SignalStateType)(ExprUtility.Multiply((-1691519837), (0))));
				if (cCommonAudioSignal == null)
				{
					return;
				}
				goto __obf_state_407_1;
			__obf_state_407_0:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlayBGMList((List<AudioPlayInfo>)(((CAudioMusic)(cAudioMusic)).AudioList), (HashSet<ulong>)(null));
				return;


		}
	}
}
