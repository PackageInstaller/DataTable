namespace CSnap.Client;

public class MonoSeasonStartItem : UIMonoBase
{
	public UIButton btnClose;

	public UITextMeshPro txtTime;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<UIButton>(0);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
