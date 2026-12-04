using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSkinColorDetailWindowController : UIMonoBase
{
	public GameObject goTrialInfo;

	public UITextMeshPro txtTrialTime;

	public UITextMeshPro txtSkinTitle;

	public Image imgQuality;

	public Transform efxNewSkin;

	public GameObject goNewSkinName;

	public UITextMeshPro txtSkinName;

	public UIButton btnCheck;

	public GameObject goSkinKillDesc;

	public UITextMeshPro txtKillDesc;

	public GameObject goSwitch;

	public Transform transTag;

	public GameObject goSkinColorLargeItem;

	public UIScrollView scrollView;

	public UIButton btnConfirm;

	public UITextMeshPro txtEnter;

	public Image imgIcon;

	public UIButton btnEquip;

	public Transform transGiveUp;

	public UITextMeshPro txtReplaceDec;

	public Image imgConsumeIcon;

	public UITextMeshPro txtNumber;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goTrialInfo = GetUIObjectByIndex<Transform>(0).gameObject;
		txtTrialTime = GetUIObjectByIndex<UITextMeshPro>(1);
		txtSkinTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		imgQuality = GetUIObjectByIndex<Image>(3);
		efxNewSkin = GetUIObjectByIndex<Transform>(4);
		goNewSkinName = GetUIObjectByIndex<Transform>(5).gameObject;
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(6);
		btnCheck = GetUIObjectByIndex<UIButton>(7);
		goSkinKillDesc = GetUIObjectByIndex<Transform>(8).gameObject;
		txtKillDesc = GetUIObjectByIndex<UITextMeshPro>(9);
		goSwitch = GetUIObjectByIndex<Transform>(10).gameObject;
		transTag = GetUIObjectByIndex<Transform>(11);
		goSkinColorLargeItem = GetUIObjectByIndex<Transform>(12).gameObject;
		scrollView = GetUIObjectByIndex<UIScrollView>(22);
		btnConfirm = GetUIObjectByIndex<UIButton>(23);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(24);
		imgIcon = GetUIObjectByIndex<Image>(25);
		btnEquip = GetUIObjectByIndex<UIButton>(26);
		transGiveUp = GetUIObjectByIndex<Transform>(27);
		txtReplaceDec = GetUIObjectByIndex<UITextMeshPro>(28);
		imgConsumeIcon = GetUIObjectByIndex<Image>(29);
		txtNumber = GetUIObjectByIndex<UITextMeshPro>(30);
	}
}
