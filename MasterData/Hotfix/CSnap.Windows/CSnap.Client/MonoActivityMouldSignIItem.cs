using UnityEngine;

namespace CSnap.Client;

public class MonoActivityMouldSignIItem : UIMonoBase
{
	public Transform transPreviewMask;

	public UIScrollView scrollItem;

	public Transform transSevenDaySignPreviewItem;

	public UITextMeshPro txtSkinName;

	public UITextMeshPro txtSubTitle;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transPreviewMask = GetUIObjectByIndex<Transform>(0);
		scrollItem = GetUIObjectByIndex<UIScrollView>(1);
		transSevenDaySignPreviewItem = GetUIObjectByIndex<Transform>(2);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(12);
		txtSubTitle = GetUIObjectByIndex<UITextMeshPro>(13);
	}
}
