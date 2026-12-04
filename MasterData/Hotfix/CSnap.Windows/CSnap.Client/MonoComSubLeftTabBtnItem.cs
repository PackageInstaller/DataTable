using Model;

namespace CSnap.Client;

public class MonoComSubLeftTabBtnItem : UIMonoBase
{
	public UITextMeshPro txtTabNameNoSel;

	public UITextMeshPro txtTabName;

	public RedDotItem reddotItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTabNameNoSel = GetUIObjectByIndex<UITextMeshPro>(0);
		txtTabName = GetUIObjectByIndex<UITextMeshPro>(1);
		reddotItem = GetUIObjectByIndex<RedDotItem>(2);
	}
}
