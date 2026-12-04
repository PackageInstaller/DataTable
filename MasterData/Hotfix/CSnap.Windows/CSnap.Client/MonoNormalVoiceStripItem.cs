using UnityEngine;

namespace CSnap.Client;

public class MonoNormalVoiceStripItem : UIMonoBase
{
	public GameObject goNormalRoot;

	public UITextMeshPro txtNum2;

	public UITextMeshPro txtFunctionName2;

	public GameObject goGrpPlay;

	public GameObject goPlayIcon;

	public GameObject goLockIcon;

	public GameObject goDec2;

	public GameObject goVoiceDec;

	public GameObject goSkinDec;

	public GameObject goWeaponDec;

	public Transform transTag;

	public GameObject goNew;

	public GameObject goIsOnRoot;

	public UITextMeshPro txtNum1;

	public UITextMeshPro txtFunctionName1;

	public GameObject goDec1;

	public GameObject goSkinDec1;

	public GameObject goWeaponDec1;

	public GameObject goGrpPlaying;

	public GameObject goPlayIcon1;

	public GameObject goLockIcon1;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNormalRoot = GetUIObjectByIndex<Transform>(0).gameObject;
		txtNum2 = GetUIObjectByIndex<UITextMeshPro>(1);
		txtFunctionName2 = GetUIObjectByIndex<UITextMeshPro>(2);
		goGrpPlay = GetUIObjectByIndex<Transform>(3).gameObject;
		goPlayIcon = GetUIObjectByIndex<Transform>(4).gameObject;
		goLockIcon = GetUIObjectByIndex<Transform>(5).gameObject;
		goDec2 = GetUIObjectByIndex<Transform>(6).gameObject;
		goVoiceDec = GetUIObjectByIndex<Transform>(7).gameObject;
		goSkinDec = GetUIObjectByIndex<Transform>(8).gameObject;
		goWeaponDec = GetUIObjectByIndex<Transform>(9).gameObject;
		transTag = GetUIObjectByIndex<Transform>(10);
		goNew = GetUIObjectByIndex<Transform>(11).gameObject;
		goIsOnRoot = GetUIObjectByIndex<Transform>(12).gameObject;
		txtNum1 = GetUIObjectByIndex<UITextMeshPro>(13);
		txtFunctionName1 = GetUIObjectByIndex<UITextMeshPro>(14);
		goDec1 = GetUIObjectByIndex<Transform>(15).gameObject;
		goSkinDec1 = GetUIObjectByIndex<Transform>(16).gameObject;
		goWeaponDec1 = GetUIObjectByIndex<Transform>(17).gameObject;
		goGrpPlaying = GetUIObjectByIndex<Transform>(18).gameObject;
		goPlayIcon1 = GetUIObjectByIndex<Transform>(19).gameObject;
		goLockIcon1 = GetUIObjectByIndex<Transform>(20).gameObject;
	}
}
