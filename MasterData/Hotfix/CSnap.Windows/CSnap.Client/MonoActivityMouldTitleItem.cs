using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityMouldTitleItem : UIMonoBase
{
	public UIButton btnHint;

	public Image imgIcon;

	public UITextMeshPro txtTime;

	public UITextMeshPro txtTitle;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnHint = GetUIObjectByIndex<UIButton>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(2);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(3);
	}
}
