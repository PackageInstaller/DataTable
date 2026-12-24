namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class OnPlayAudioEvent : AEvent<Evt_PlayAudio>
	{
		protected override void Run(Scene scene, Evt_PlayAudio args)
		{
			int num = 1;
			CEventInfo cEventInfo = default;
			VGameSndInstance soundInstance = default;
			DataAnalysisComponent dataAnalysisComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					cEventInfo = ((TbSoundEvent)(((Tables)(CfgManager.tables)).TbSoundEvent)).GetOrDefault((string)(((VGameSndInstance)(soundInstance)).cachedEvtName));
					if (cEventInfo == null)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					if (((TbBankWhiteList)(((Tables)(CfgManager.tables)).TbBankWhiteList)).GetOrDefault((string)(System.IO.Path.GetFileNameWithoutExtension(((CEventInfo)(cEventInfo)).Bank))) == null)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					dataAnalysisComponent = ((Entity)(SceneUtil.FirstClientScene())).DataAnalysisComp();
					num = ((dataAnalysisComponent == null) ? 0 : 3);
					break;
				default:
					soundInstance = args.soundInstance;
					if (soundInstance.SendOssLog)
					{
						num = 5;
						break;
					}
					return;
				case 0:
					AudioUtils.AudioLogError((string)(ZString.Format((string)("[OssReport] Evt_PlayAudio上报 event: {0} 失败：DataAnalysisComponent 为空"), (string)(((VGameSndInstance)(soundInstance)).cachedEvtName))), (((byte)(0))) != 0);
					return;
				case 3:
				{
					string text = ZString.Format((string)("{0}|{1}"), (4), (((CEventInfo)(cEventInfo)).Id));
					((DataAnalysisComponent)(dataAnalysisComponent)).SafeSubmitOssLog((5), (string)(text));
					AudioUtils.AudioLogInfo((string)(ZString.Format((string)("[OssReport] Evt_PlayAudio上报 eventName: {0} ossLog: {1}"), (string)(((VGameSndInstance)(soundInstance)).cachedEvtName), (string)(text))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				}
			}
		}
	}
}
