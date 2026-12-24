namespace VGame.Function.FacePopup
{
	[Event(SceneType.Client)]
	public class FacePopup_ClearSysPlayerPrefsHandler : AEvent<Evt_FacePopup_GMClearSysPlayerPrefs>
	{
		protected override void Run(Scene scene, Evt_FacePopup_GMClearSysPlayerPrefs evt)
		{
			((FacePopupComponent)(((Entity)(scene)).FacePopupComp())).GMClearAll();
		}
	}
}
