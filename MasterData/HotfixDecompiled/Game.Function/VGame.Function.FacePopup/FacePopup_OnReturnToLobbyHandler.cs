namespace VGame.Function.FacePopup
{
	[Event(SceneType.Client)]
	public class FacePopup_OnReturnToLobbyHandler : AEvent<Evt_FacePopup_OnReturnToLobby>
	{
		protected override void Run(Scene scene, Evt_FacePopup_OnReturnToLobby evt)
		{
			Log.LogInfo((string)("[FacePopup] 收到返回主界面事件"));
			((FacePopupComponent)(((Entity)(scene)).FacePopupComp())).OnReturnToLobby();
		}
	}
}
