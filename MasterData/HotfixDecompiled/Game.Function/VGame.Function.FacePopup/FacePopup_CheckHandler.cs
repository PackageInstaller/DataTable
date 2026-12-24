namespace VGame.Function.FacePopup
{
	[Event(SceneType.Client)]
	public class FacePopup_CheckHandler : AEvent<Evt_FacePopup_Check>
	{
		protected override void Run(Scene scene, Evt_FacePopup_Check evt)
		{
			Log.LogInfo((string)("[FacePopup] 收到指定系统功能绑定触发事件: PopupId={0}"), (EGuideType)((int)evt.featureId));
			EventSystem eventSystem = Singleton<EventSystem>.Instance;
			Evt_UI_NewbieGuide evt_UI_NewbieGuide = new Evt_UI_NewbieGuide
			{
				GuideID = (int)evt.featureId,
				CompleteCallback = evt.closeCallback,
				ForceTrigger = evt.forceTrigger
			};
			TraceRt.ViewEnter((422176053));
			ETTask eTTask = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_UI_NewbieGuide));
			TraceRt.ViewExit();
			((ETTask)(eTTask)).Coroutine();
		}
	}
}
