using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryCapsuleToysItem : UIMonoBase
{
	public Transform PatLightTail;

	public GameObject goAssetShowItem;

	public RawImage rawimgTitle;

	public UITextMeshPro txtTime;

	public UIButton btnExchange;

	public UITextMeshPro txtExchangeNum;

	public UIButton btnRewardPreView;

	public GameObject goHaveDone;

	public GameObject goGotoShow;

	public UITextMeshPro txtRewardName;

	public UIButton btnGunPreView;

	public GameObject goGunHaveDone;

	public GameObject goGunShow;

	public UITextMeshPro txtGunName;

	public Image imgFill;

	public UITextMeshPro txtTotalTicket;

	public Transform uiListConsume;

	public UIButton btnReward;

	public UIButton btnDesc;

	public UIToggleEx toggleSkip;

	public override void RegisterUI()
	{
		base.RegisterUI();
		PatLightTail = GetUIObjectByIndex<Transform>(0);
		goAssetShowItem = GetUIObjectByIndex<Transform>(1).gameObject;
		rawimgTitle = GetUIObjectByIndex<RawImage>(8);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(9);
		btnExchange = GetUIObjectByIndex<UIButton>(10);
		txtExchangeNum = GetUIObjectByIndex<UITextMeshPro>(11);
		btnRewardPreView = GetUIObjectByIndex<UIButton>(12);
		goHaveDone = GetUIObjectByIndex<Transform>(13).gameObject;
		goGotoShow = GetUIObjectByIndex<Transform>(14).gameObject;
		txtRewardName = GetUIObjectByIndex<UITextMeshPro>(15);
		btnGunPreView = GetUIObjectByIndex<UIButton>(16);
		goGunHaveDone = GetUIObjectByIndex<Transform>(17).gameObject;
		goGunShow = GetUIObjectByIndex<Transform>(18).gameObject;
		txtGunName = GetUIObjectByIndex<UITextMeshPro>(19);
		imgFill = GetUIObjectByIndex<Image>(20);
		txtTotalTicket = GetUIObjectByIndex<UITextMeshPro>(21);
		uiListConsume = GetUIObjectByIndex<Transform>(22);
		btnReward = GetUIObjectByIndex<UIButton>(27);
		btnDesc = GetUIObjectByIndex<UIButton>(28);
		toggleSkip = GetUIObjectByIndex<UIToggleEx>(29);
	}
}
