using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPoiTowerBossVotePanelController : UIMonoBase
{
	public UITextMeshPro txtDec;

	public UIButton btnConfirm;

	public UITextMeshPro txtConfirm;

	public UIList listConfirm;

	public Transform transNoPlayerLineConfirm;

	public UIButton btnCancel;

	public UITextMeshPro txtCancel;

	public UIList listCancel;

	public Transform transNoPlayerLineCancel;

	public UITextMeshPro txtReward;

	public ScrollRect scrollReward;

	public Transform contentRewardItems;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtDec = GetUIObjectByIndex<UITextMeshPro>(0);
		btnConfirm = GetUIObjectByIndex<UIButton>(1);
		txtConfirm = GetUIObjectByIndex<UITextMeshPro>(2);
		listConfirm = GetUIObjectByIndex<UIList>(3);
		transNoPlayerLineConfirm = GetUIObjectByIndex<Transform>(4);
		btnCancel = GetUIObjectByIndex<UIButton>(5);
		txtCancel = GetUIObjectByIndex<UITextMeshPro>(6);
		listCancel = GetUIObjectByIndex<UIList>(7);
		transNoPlayerLineCancel = GetUIObjectByIndex<Transform>(8);
		txtReward = GetUIObjectByIndex<UITextMeshPro>(9);
		scrollReward = GetUIObjectByIndex<ScrollRect>(10);
		contentRewardItems = GetUIObjectByIndex<Transform>(11);
	}
}
