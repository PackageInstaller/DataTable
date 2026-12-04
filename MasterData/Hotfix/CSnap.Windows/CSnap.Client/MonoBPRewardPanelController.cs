using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBPRewardPanelController : UIMonoBase
{
	public Image imgBPIcon;

	public UITextMeshPro txtBpName;

	public UITextMeshPro txtTime;

	public UIButton btnInfo;

	public Transform BPLeftPreviewRewardItem;

	public UITextMeshPro txtLv;

	public UITextMeshPro txtExpNum;

	public Image imgProgress;

	public UIButton btnBuyLv;

	public Image imgIcon;

	public GameObject goDeluxeBtn;

	public UIButton btnDeluxe;

	public UITextMeshPro txtDeluxeBtn;

	public Transform transProductDiscountItem;

	public UITextMeshPro txtDiscount;

	public UIScrollView scrollRewardList;

	public GameObject goImgLock;

	public UITextMeshPro txtHighBtn;

	public UIButton btnHighBtn;

	public GameObject goRewardDisplay;

	public UITextMeshPro txtPreviewlv;

	public GameObject goNormalRewad;

	public Transform transNormalComItem;

	public GameObject goHighReward1;

	public Transform transHighComItem1;

	public GameObject goHighReward2;

	public Transform transHighComItem2;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBPIcon = GetUIObjectByIndex<Image>(0);
		txtBpName = GetUIObjectByIndex<UITextMeshPro>(1);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(2);
		btnInfo = GetUIObjectByIndex<UIButton>(3);
		BPLeftPreviewRewardItem = GetUIObjectByIndex<Transform>(4);
		txtLv = GetUIObjectByIndex<UITextMeshPro>(21);
		txtExpNum = GetUIObjectByIndex<UITextMeshPro>(22);
		imgProgress = GetUIObjectByIndex<Image>(23);
		btnBuyLv = GetUIObjectByIndex<UIButton>(24);
		imgIcon = UIMonoBase.FindUIObjectPath<Image>(transform, "Root/grp_Content/grp_Level/#btn_BuyLv/Root/#img_Icon");
		goDeluxeBtn = GetUIObjectByIndex<Transform>(25).gameObject;
		btnDeluxe = GetUIObjectByIndex<UIButton>(26);
		txtDeluxeBtn = GetUIObjectByIndex<UITextMeshPro>(27);
		transProductDiscountItem = GetUIObjectByIndex<Transform>(28);
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(29);
		scrollRewardList = GetUIObjectByIndex<UIScrollView>(30);
		goImgLock = GetUIObjectByIndex<Transform>(31).gameObject;
		txtHighBtn = GetUIObjectByIndex<UITextMeshPro>(32);
		btnHighBtn = GetUIObjectByIndex<UIButton>(33);
		goRewardDisplay = GetUIObjectByIndex<Transform>(34).gameObject;
		txtPreviewlv = GetUIObjectByIndex<UITextMeshPro>(35);
		goNormalRewad = GetUIObjectByIndex<Transform>(36).gameObject;
		transNormalComItem = GetUIObjectByIndex<Transform>(37);
		goHighReward1 = GetUIObjectByIndex<Transform>(50).gameObject;
		transHighComItem1 = GetUIObjectByIndex<Transform>(51);
		goHighReward2 = GetUIObjectByIndex<Transform>(52).gameObject;
		transHighComItem2 = GetUIObjectByIndex<Transform>(53);
	}
}
