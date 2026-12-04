using UnityEngine;

namespace CSnap.Client;

public class MonoActivitySevenDaySignPanelController : UIMonoBase
{
	public Animation animationActivityComBg;

	public Transform imgBg;

	public UIButton btnHint;

	public UITextMeshPro txtTime;

	public UITextMeshPro txtSkinName;

	public UIScrollView scrollItem;

	public Transform transSevenDaySignPreviewItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		animationActivityComBg = GetUIObjectByIndex<Animation>(0);
		imgBg = GetUIObjectByIndex<Transform>(1);
		btnHint = GetUIObjectByIndex<UIButton>(2);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(3);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(4);
		scrollItem = GetUIObjectByIndex<UIScrollView>(5);
		transSevenDaySignPreviewItem = GetUIObjectByIndex<Transform>(6);
	}
}
