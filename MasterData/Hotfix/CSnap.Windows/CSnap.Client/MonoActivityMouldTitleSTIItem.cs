using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityMouldTitleSTIItem : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UITextMeshPro txtDesc;

	public UIButton btnHint;

	public Image imgIcon;

	public UITextMeshPro txtTime;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(1);
		btnHint = GetUIObjectByIndex<UIButton>(2);
		imgIcon = GetUIObjectByIndex<Image>(3);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(4);
	}
}
