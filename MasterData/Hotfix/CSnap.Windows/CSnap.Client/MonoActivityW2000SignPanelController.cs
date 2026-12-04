using UnityEngine;

namespace CSnap.Client;

public class MonoActivityW2000SignPanelController : UIMonoBase
{
	public Animation animationActivityComBg;

	public Transform imgBg;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtHint;

	public UIButton btnHint;

	public UITextMeshPro txtTime;

	public UITextMeshPro txtIce;

	public UIScrollView scrollItem;

	public Transform transActivityW2000SignPreviewItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		animationActivityComBg = GetUIObjectByIndex<Animation>(0);
		imgBg = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		txtHint = GetUIObjectByIndex<UITextMeshPro>(3);
		btnHint = GetUIObjectByIndex<UIButton>(4);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(5);
		txtIce = GetUIObjectByIndex<UITextMeshPro>(6);
		scrollItem = GetUIObjectByIndex<UIScrollView>(7);
		transActivityW2000SignPreviewItem = GetUIObjectByIndex<Transform>(8);
	}
}
