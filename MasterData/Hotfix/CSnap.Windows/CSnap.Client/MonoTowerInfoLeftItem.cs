namespace CSnap.Client;

public class MonoTowerInfoLeftItem : UIMonoBase
{
	public UITextMeshPro txtTabName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTabName = GetUIObjectByIndex<UITextMeshPro>(0);
	}
}
