using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBPShowPopPanelController : UIMonoBase
{
	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtHint;

	public UIScrollView scrollReward;

	public UITextMeshPro txtReward01;

	public UITextMeshPro txtRewardLv01;

	public UITextMeshPro txtReward02;

	public UITextMeshPro txtRewardLv02;

	public UIButton btnActivate;

	public UITextMeshPro txtActivate;

	public UIButton btnClose;

	public Image imgSeason;

	public UITextMeshPro txtBattlePass;

	public UITextMeshPro txtTime;

	public override void RegisterUI()
	{
		base.RegisterUI();
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(0);
		txtHint = GetUIObjectByIndex<UITextMeshPro>(1);
		scrollReward = GetUIObjectByIndex<UIScrollView>(2);
		txtReward01 = GetUIObjectByIndex<UITextMeshPro>(3);
		txtRewardLv01 = GetUIObjectByIndex<UITextMeshPro>(4);
		txtReward02 = GetUIObjectByIndex<UITextMeshPro>(5);
		txtRewardLv02 = GetUIObjectByIndex<UITextMeshPro>(6);
		btnActivate = GetUIObjectByIndex<UIButton>(7);
		txtActivate = GetUIObjectByIndex<UITextMeshPro>(8);
		btnClose = GetUIObjectByIndex<UIButton>(9);
		imgSeason = GetUIObjectByIndex<Image>(10);
		txtBattlePass = GetUIObjectByIndex<UITextMeshPro>(11);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(12);
	}
}
