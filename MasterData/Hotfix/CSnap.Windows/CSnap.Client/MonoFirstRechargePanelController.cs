using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoFirstRechargePanelController : UIMonoBase
{
	public Transform SimpleReturnBgBtnItem;

	public RawImage rawimgTitle;

	public RawImage rawimgTitleAnim;

	public Transform FirstRechargePreviewItem1;

	public Transform FirstRechargePreviewItem2;

	public Transform FirstRechargePreviewItem3;

	public UIButton btnReceive;

	public UITextMeshPro txtEnter;

	public UITextMeshPro txtEnter2;

	public UIButton btnGoRecharge;

	public UITextMeshPro txtTips;

	public UITextMeshPro txtRewardPreview;

	public override void RegisterUI()
	{
		base.RegisterUI();
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(0);
		rawimgTitle = GetUIObjectByIndex<RawImage>(1);
		rawimgTitleAnim = GetUIObjectByIndex<RawImage>(2);
		FirstRechargePreviewItem1 = GetUIObjectByIndex<Transform>(3);
		FirstRechargePreviewItem2 = GetUIObjectByIndex<Transform>(8);
		FirstRechargePreviewItem3 = GetUIObjectByIndex<Transform>(9);
		btnReceive = GetUIObjectByIndex<UIButton>(10);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(11);
		txtEnter2 = GetUIObjectByIndex<UITextMeshPro>(12);
		btnGoRecharge = GetUIObjectByIndex<UIButton>(13);
		txtTips = GetUIObjectByIndex<UITextMeshPro>(14);
		txtRewardPreview = GetUIObjectByIndex<UITextMeshPro>(16);
	}
}
