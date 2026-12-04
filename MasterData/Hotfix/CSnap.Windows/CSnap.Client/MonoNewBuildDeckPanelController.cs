using UnityEngine;

namespace CSnap.Client;

public class MonoNewBuildDeckPanelController : UIMonoBase
{
	public UIButton btnClose;

	public UIButton btnChange;

	public GameObject goChangeActive;

	public GameObject goChangeInactive;

	public Transform contentMain;

	public UIButton btnBd;

	public UIButton btnBag;

	public GameObject goBDRoot;

	public Transform contentBdChoose;

	public UITextMeshPro txtNum;

	public Transform SkillCardDetailItem1;

	public Transform SkillCardDetailItem2;

	public UITextMeshPro txtTip;

	public Transform contentPopup;

	public UIButton btnClosePopup;

	public GameObject goBdCardDetailPopup;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<UIButton>(0);
		btnChange = GetUIObjectByIndex<UIButton>(1);
		goChangeActive = GetUIObjectByIndex<Transform>(2).gameObject;
		goChangeInactive = GetUIObjectByIndex<Transform>(3).gameObject;
		contentMain = GetUIObjectByIndex<Transform>(4);
		btnBd = GetUIObjectByIndex<UIButton>(5);
		btnBag = GetUIObjectByIndex<UIButton>(6);
		goBDRoot = GetUIObjectByIndex<Transform>(7).gameObject;
		contentBdChoose = GetUIObjectByIndex<Transform>(26);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(27);
		SkillCardDetailItem1 = GetUIObjectByIndex<Transform>(28);
		SkillCardDetailItem2 = GetUIObjectByIndex<Transform>(33);
		txtTip = GetUIObjectByIndex<UITextMeshPro>(34);
		contentPopup = GetUIObjectByIndex<Transform>(35);
		btnClosePopup = GetUIObjectByIndex<UIButton>(36);
		goBdCardDetailPopup = GetUIObjectByIndex<Transform>(37).gameObject;
	}
}
