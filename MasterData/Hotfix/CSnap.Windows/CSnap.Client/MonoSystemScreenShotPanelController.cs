namespace CSnap.Client;

public class MonoSystemScreenShotPanelController : UIMonoBase
{
	public UIButton btnFaceBook;

	public UIButton btnInstagram;

	public UIButton btnLine;

	public UIButton btnClose;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnFaceBook = GetUIObjectByIndex<UIButton>(0);
		btnInstagram = GetUIObjectByIndex<UIButton>(1);
		btnLine = GetUIObjectByIndex<UIButton>(2);
		btnClose = GetUIObjectByIndex<UIButton>(3);
	}
}
