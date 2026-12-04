using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBuildWindowController : UIMonoBase
{
	public Button btnreturn;

	public UITextMeshPro txtTitle;

	public UIScrollView scrollBuff;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnreturn = GetUIObjectByIndex<Button>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		scrollBuff = GetUIObjectByIndex<UIScrollView>(2);
	}
}
