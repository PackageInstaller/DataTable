namespace VGame.FunctionView.Biz.Audio
{
	[Event(SceneType.Client)]
	public class CultivationScriptBGMEvent : AEvent<Evt_CultivationScriptBGM>
	{
		protected override void Run(Scene scene, Evt_CultivationScriptBGM evt)
		{
			int num = 9;
			CAudioMusic cAudioMusic = default;
			AudioSignal audioSignal = default;
			CStoryAudioSignal cStoryAudioSignal = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					cAudioMusic = ((TbAudioMusic)(((Tables)(CfgManager.tables)).TbAudioMusic)).Get((0), (ExprUtility.Multiply((-1691519837), (0))), (evt.scriptID), (0), (AudioSignal)((int)audioSignal));
					num = ((cAudioMusic == null) ? 3 : 7);
					break;
				case 2:
					audioSignal = ((CStoryAudioSignal)(cStoryAudioSignal)).AudioSignal;
					goto IL_00db;
				case 6:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlayBGMList((List<AudioPlayInfo>)(((CAudioMusic)(cAudioMusic)).AudioList), (HashSet<ulong>)(null));
					return;
				case 5:
					audioSignal = (AudioSignal)ExprUtility.Multiply((-1691519837), (0));
					goto IL_00db;
				default:
					AudioUtils.AudioSignalLogInfo((string)(ZString.Format((string)("[CultivationScriptBGMEvent] scriptID:{0} scheduleID:{1} stageType:{2} signalState:{3} "), (evt.scriptID), (evt.scheduleID), (cfg.Cultivation.EScheduleStageType)((int)evt.stageType), (SignalStateType)((int)evt.signalState))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = ((evt.stageType != (cfg.Cultivation.EScheduleStageType)-1) ? 0 : 5);
					break;
				case 1:
					VGameAudioSignalSystem.PlayDefault((AudioSignal)((int)audioSignal));
					cAudioMusic = ((TbAudioMusic)(((Tables)(CfgManager.tables)).TbAudioMusic)).Get((0), (0), (evt.scriptID), (evt.scheduleID), (AudioSignal)((int)audioSignal));
					num = ((cAudioMusic != null) ? 8 : 4);
					break;
				case 7:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlayBGMList((List<AudioPlayInfo>)(((CAudioMusic)(cAudioMusic)).AudioList), (HashSet<ulong>)(null));
					return;
				case 8:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlayBGMList((List<AudioPlayInfo>)(((CAudioMusic)(cAudioMusic)).AudioList), (HashSet<ulong>)(null));
					return;
				case 0:
					cStoryAudioSignal = ((TbStoryAudioSignal)(((Tables)(CfgManager.tables)).TbStoryAudioSignal)).Get((cfg.Cultivation.EScheduleStageType)((int)evt.stageType), (SignalStateType)((int)evt.signalState));
					if (cStoryAudioSignal == null)
					{
						return;
					}
					num = 2;
					break;
				case 3:
					{
						cAudioMusic = ((TbAudioMusic)(((Tables)(CfgManager.tables)).TbAudioMusic)).Get((ExprUtility.Multiply((-1691519837), (0))), (0), (0), (0), (AudioSignal)((int)audioSignal));
						if (cAudioMusic != null)
						{
							num = 6;
							break;
						}
						return;
					}
					IL_00db:
					num = 1;
					break;
				}
			}
		}
	}
}
