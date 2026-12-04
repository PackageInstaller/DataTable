using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoAccountBtnItem : UIMonoBase
{
	public Image imgQuality;

	public UITextMeshPro txtName;

	public UITextMeshPro txtDesc;

	public UITextMeshPro txtTips;

	public UIButton btnGray;

	public UITextMeshPro txtGray;

	public UITextMeshPro txtEnterW;

	public UIButton btnConfirm;

	public UITextMeshPro txtEnter;

	public GameObject goUse;

	public GameObject goTrial;

	public GameObject goTrialCard;

	public Transform transObtainTxt;

	public GameObject goObtainImg;

	public UITextMeshPro txtExpiredTime;

	public UIButton btnGoGet;

	public UITextMeshPro txtGoGet;

	public UIButton btnTrialConfirm;

	public GameObject goObtainDisable;

	public UITextMeshPro txtObtainDisable;

	public GameObject goGain;

	public GameObject goGainHint;

	public UITextMeshPro txtGainHint;

	public UIButton btnGain;

	public UITextMeshPro txtGain;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgQuality = GetUIObjectByIndex<Image>(0);
		txtName = GetUIObjectByIndex<UITextMeshPro>(1);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(2);
		txtTips = GetUIObjectByIndex<UITextMeshPro>(3);
		btnGray = GetUIObjectByIndex<UIButton>(4);
		txtGray = GetUIObjectByIndex<UITextMeshPro>(5);
		txtEnterW = GetUIObjectByIndex<UITextMeshPro>(7);
		btnConfirm = GetUIObjectByIndex<UIButton>(8);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(9);
		goUse = GetUIObjectByIndex<Transform>(10).gameObject;
		goTrial = GetUIObjectByIndex<Transform>(11).gameObject;
		goTrialCard = GetUIObjectByIndex<Transform>(12).gameObject;
		transObtainTxt = GetUIObjectByIndex<Transform>(13);
		goObtainImg = GetUIObjectByIndex<Transform>(14).gameObject;
		txtExpiredTime = GetUIObjectByIndex<UITextMeshPro>(15);
		btnGoGet = GetUIObjectByIndex<UIButton>(16);
		txtGoGet = GetUIObjectByIndex<UITextMeshPro>(17);
		btnTrialConfirm = GetUIObjectByIndex<UIButton>(18);
		goObtainDisable = GetUIObjectByIndex<Transform>(19).gameObject;
		txtObtainDisable = GetUIObjectByIndex<UITextMeshPro>(20);
		goGain = GetUIObjectByIndex<Transform>(21).gameObject;
		goGainHint = GetUIObjectByIndex<Transform>(22).gameObject;
		txtGainHint = GetUIObjectByIndex<UITextMeshPro>(23);
		btnGain = GetUIObjectByIndex<UIButton>(24);
		txtGain = GetUIObjectByIndex<UITextMeshPro>(25);
	}
}
