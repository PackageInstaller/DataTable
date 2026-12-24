namespace VGame.Function.FacePopup
{
	[Event(SceneType.Client)]
	public class FacePopup_ResetTodayHandler : AEvent<Evt_FacePopup_ResetToday>
	{
		protected override void Run(Scene scene, Evt_FacePopup_ResetToday evt)
		{
			Log.LogInfo((string)("[FacePopup] 收到重置今日记录事件"));
			((FacePopupComponent)(((Entity)(scene)).FacePopupComp())).GMResetShownToday();
		}
	}
}
