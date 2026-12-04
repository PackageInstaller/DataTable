using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoGrowthFundItem : UIMonoBase
{
	public GameObject goGetDone;

	public UITextMeshPro txtGetDone;

	public GameObject goGet;

	public UITextMeshPro txtCellBtn;

	public GameObject goLevelDiscontent;

	public UITextMeshPro txtNoAct;

	public UITextMeshPro txtBuyHint;

	public UITextMeshPro txtCondition;

	public UITextMeshPro txtLv;

	public UITextMeshPro txtPlayerLv;

	public UIButton btnReward;

	public UITextMeshPro txtReward;

	public Image imgRewardIcon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goGetDone = GetUIObjectByIndex<Transform>(0).gameObject;
		txtGetDone = GetUIObjectByIndex<UITextMeshPro>(1);
		goGet = GetUIObjectByIndex<Transform>(2).gameObject;
		txtCellBtn = GetUIObjectByIndex<UITextMeshPro>(3);
		goLevelDiscontent = GetUIObjectByIndex<Transform>(4).gameObject;
		txtNoAct = GetUIObjectByIndex<UITextMeshPro>(5);
		txtBuyHint = GetUIObjectByIndex<UITextMeshPro>(6);
		txtCondition = GetUIObjectByIndex<UITextMeshPro>(7);
		txtLv = GetUIObjectByIndex<UITextMeshPro>(8);
		txtPlayerLv = GetUIObjectByIndex<UITextMeshPro>(9);
		btnReward = GetUIObjectByIndex<UIButton>(10);
		txtReward = GetUIObjectByIndex<UITextMeshPro>(11);
		imgRewardIcon = GetUIObjectByIndex<Image>(12);
	}
}
