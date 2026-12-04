using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoConfirmPopupCommonPanelController : UIMonoBase
{
	public Transform Root;

	public UIButton btnBg;

	public UITextMeshPro txtTitle;

	public GameObject goReward;

	public UITextMeshPro txtRewardDesc;

	public UIScrollView scrollViewHead;

	public Transform contentLayoutGroup;

	public GameObject goTextContent;

	public UITextMeshPro txtContent;

	public Image imgContentIcon;

	public UITextMeshPro txtContent2;

	public UIToggle toggleTips;

	public Image imgToggleBg;

	public Image imgGraphic;

	public UITextMeshPro txtTips;

	public UIButton btnCancel;

	public UIButton btnCommon;

	public UIButton btnConfirm;

	public UITextMeshPro txtConfirmEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		btnBg = GetUIObjectByIndex<UIButton>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		goReward = GetUIObjectByIndex<Transform>(3).gameObject;
		txtRewardDesc = GetUIObjectByIndex<UITextMeshPro>(4);
		scrollViewHead = GetUIObjectByIndex<UIScrollView>(5);
		contentLayoutGroup = GetUIObjectByIndex<Transform>(6);
		goTextContent = GetUIObjectByIndex<Transform>(7).gameObject;
		txtContent = GetUIObjectByIndex<UITextMeshPro>(8);
		imgContentIcon = GetUIObjectByIndex<Image>(9);
		txtContent2 = GetUIObjectByIndex<UITextMeshPro>(10);
		toggleTips = GetUIObjectByIndex<UIToggle>(11);
		imgToggleBg = GetUIObjectByIndex<Image>(12);
		imgGraphic = GetUIObjectByIndex<Image>(13);
		txtTips = GetUIObjectByIndex<UITextMeshPro>(14);
		btnCancel = GetUIObjectByIndex<UIButton>(15);
		btnCommon = GetUIObjectByIndex<UIButton>(18);
		btnConfirm = GetUIObjectByIndex<UIButton>(19);
		txtConfirmEnter = GetUIObjectByIndex<UITextMeshPro>(20);
	}
}
