using UnityEngine.UI;

namespace CSnap.Client;

public class MonoUserBuffDescItem : UIMonoBase
{
	public Image imgIcon;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgIcon = GetUIObjectByIndex<Image>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}
