namespace VGame.YIUI.PVPMain
{
	public class PVPMainUtil
	{
		public static void ShowFacePopup(EGuideType faceType, System.Action onClosed = null)
		{
			ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
			Scene clientScene = YIUIComponent.ClientScene;
			Evt_UI_NewbieGuide evt_UI_NewbieGuide = new Evt_UI_NewbieGuide
			{
				GuideID = (int)faceType,
				CompleteCallback = onClosed
			};
			TraceRt.ViewEnter((ExprUtility.Multiply((-2012108071), (1660847447))));
			ETTask eTTask = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_UI_NewbieGuide));
			TraceRt.ViewExit();
			((ETTask)(eTTask)).Coroutine();
		}
	}
}
