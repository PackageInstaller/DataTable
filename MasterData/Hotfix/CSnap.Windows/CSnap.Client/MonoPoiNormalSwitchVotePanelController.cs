using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPoiNormalSwitchVotePanelController : UIMonoBase
{
	public Transform connectVoting;

	public Slider sliderCutDownTime;

	public UITextMeshPro txtMapName;

	public UITextMeshPro txtMapDifficultLeft;

	public UITextMeshPro txtMapDeifficultDesc;

	public UITextMeshPro txtMapDifficultRight;

	public UITextMeshPro txtTime;

	public Transform contentModule;

	public UIList_New listModule;

	public UIButton btnConfirm;

	public Image imgConfirmYellow;

	public Image imgConfirmAsh;

	public UITextMeshPro txtConfirm;

	public UITextMeshPro txtConfirmNum;

	public UITextMeshPro txtConfirmNumCur;

	public UITextMeshPro txtConfirmNumSplit;

	public UITextMeshPro txtConfirmNumTotal;

	public UIButton btnCancel;

	public UITextMeshPro txtCancel;

	public override void RegisterUI()
	{
		base.RegisterUI();
		connectVoting = GetUIObjectByIndex<Transform>(0);
		sliderCutDownTime = GetUIObjectByIndex<Slider>(1);
		txtMapName = GetUIObjectByIndex<UITextMeshPro>(2);
		txtMapDifficultLeft = GetUIObjectByIndex<UITextMeshPro>(3);
		txtMapDeifficultDesc = GetUIObjectByIndex<UITextMeshPro>(4);
		txtMapDifficultRight = GetUIObjectByIndex<UITextMeshPro>(5);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(6);
		contentModule = GetUIObjectByIndex<Transform>(7);
		listModule = GetUIObjectByIndex<UIList_New>(8);
		btnConfirm = GetUIObjectByIndex<UIButton>(9);
		imgConfirmYellow = GetUIObjectByIndex<Image>(10);
		imgConfirmAsh = GetUIObjectByIndex<Image>(11);
		txtConfirm = GetUIObjectByIndex<UITextMeshPro>(12);
		txtConfirmNum = GetUIObjectByIndex<UITextMeshPro>(13);
		txtConfirmNumCur = GetUIObjectByIndex<UITextMeshPro>(14);
		txtConfirmNumSplit = GetUIObjectByIndex<UITextMeshPro>(15);
		txtConfirmNumTotal = GetUIObjectByIndex<UITextMeshPro>(16);
		btnCancel = GetUIObjectByIndex<UIButton>(17);
		txtCancel = GetUIObjectByIndex<UITextMeshPro>(18);
	}
}
