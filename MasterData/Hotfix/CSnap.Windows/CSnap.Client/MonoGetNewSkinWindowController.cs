using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoGetNewSkinWindowController : UIMonoBase
{
	public Transform groupEffect;

	public UITextMeshPro txtGetNewCharacter;

	public GameObject goTrialInfo;

	public UITextMeshPro txtTrialTime;

	public UITextMeshPro txtSkinName;

	public GameObject goRoleName;

	public UITextMeshPro txtRoleName;

	public GameObject goSkinDesc;

	public UITextMeshPro txtSkinDes;

	public GameObject goSkinKillDesc;

	public UITextMeshPro txtKillDesc;

	public UIButton btnShare;

	public Image imgDec;

	public UITextMeshPro txtShare;

	public UIButton btnConfirm;

	public UITextMeshPro txtConfirm;

	public UIButton btnFunctionName;

	public UITextMeshPro txtFunctionName;

	public UIList_New listRewardList;

	public UIButton btnSkipAll;

	public GameObject goFxW;

	public GameObject goFxGreen;

	public GameObject goFxB;

	public GameObject goFxP;

	public GameObject goFxGolden;

	public Transform SubpackageProgress;

	public override void RegisterUI()
	{
		base.RegisterUI();
		groupEffect = GetUIObjectByIndex<Transform>(0);
		txtGetNewCharacter = GetUIObjectByIndex<UITextMeshPro>(1);
		goTrialInfo = GetUIObjectByIndex<Transform>(2).gameObject;
		txtTrialTime = GetUIObjectByIndex<UITextMeshPro>(3);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(4);
		goRoleName = GetUIObjectByIndex<Transform>(5).gameObject;
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(6);
		goSkinDesc = GetUIObjectByIndex<Transform>(7).gameObject;
		txtSkinDes = GetUIObjectByIndex<UITextMeshPro>(8);
		goSkinKillDesc = GetUIObjectByIndex<Transform>(9).gameObject;
		txtKillDesc = GetUIObjectByIndex<UITextMeshPro>(10);
		btnShare = GetUIObjectByIndex<UIButton>(11);
		imgDec = GetUIObjectByIndex<Image>(12);
		txtShare = GetUIObjectByIndex<UITextMeshPro>(13);
		btnConfirm = GetUIObjectByIndex<UIButton>(14);
		txtConfirm = GetUIObjectByIndex<UITextMeshPro>(15);
		btnFunctionName = GetUIObjectByIndex<UIButton>(16);
		txtFunctionName = GetUIObjectByIndex<UITextMeshPro>(17);
		listRewardList = GetUIObjectByIndex<UIList_New>(18);
		btnSkipAll = GetUIObjectByIndex<UIButton>(41);
		goFxW = GetUIObjectByIndex<Transform>(42).gameObject;
		goFxGreen = GetUIObjectByIndex<Transform>(43).gameObject;
		goFxB = GetUIObjectByIndex<Transform>(44).gameObject;
		goFxP = GetUIObjectByIndex<Transform>(45).gameObject;
		goFxGolden = GetUIObjectByIndex<Transform>(46).gameObject;
		SubpackageProgress = GetUIObjectByIndex<Transform>(47);
	}
}
