namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class OnBreakAudioEvent : AEvent<Evt_BreakAudio>
	{
		protected override void Run(Scene scene, Evt_BreakAudio args)
		{
			int num = 1;
			DataAnalysisComponent dataAnalysisComponent = default;
			CEventInfo cEventInfo = default;
			VGameSndInstance soundInstance = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					dataAnalysisComponent = ((Entity)(SceneUtil.FirstClientScene())).DataAnalysisComp();
					num = ((dataAnalysisComponent != null) ? 0 : 2);
					break;
				case 4:
					if (((TbBankWhiteList)(((Tables)(CfgManager.tables)).TbBankWhiteList)).GetOrDefault((string)(System.IO.Path.GetFileNameWithoutExtension(((CEventInfo)(cEventInfo)).Bank))) == null)
					{
						return;
					}
					num = 3;
					break;
				case 5:
					cEventInfo = ((TbSoundEvent)(((Tables)(CfgManager.tables)).TbSoundEvent)).GetOrDefault((string)(((VGameSndInstance)(soundInstance)).cachedEvtName));
					if (cEventInfo != null)
					{
						num = 4;
						break;
					}
					return;
				default:
					soundInstance = args.soundInstance;
					if (soundInstance.SendOssLog)
					{
						num = 5;
						break;
					}
					return;
				case 2:
					AudioUtils.AudioLogError((string)(ZString.Format((string)("[OssReport] Evt_BreakAudio上报 event: {0} 失败：DataAnalysisComponent 为空"), (string)(((VGameSndInstance)(soundInstance)).cachedEvtName))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 0:
				{
					string text = ZString.Format((string)("{0}|{1}"), (5), (((CEventInfo)(cEventInfo)).Id));
					((DataAnalysisComponent)(dataAnalysisComponent)).SafeSubmitOssLog((5), (string)(text));
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("[OssReport] Evt_BreakAudio上报  eventName: {0} ossLog: {1}"), (string)(((VGameSndInstance)(soundInstance)).cachedEvtName), (string)(text))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				}
			}
		}
	}
}
