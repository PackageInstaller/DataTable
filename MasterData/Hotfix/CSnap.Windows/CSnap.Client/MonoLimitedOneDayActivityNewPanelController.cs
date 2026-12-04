using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLimitedOneDayActivityNewPanelController : UIMonoBase
{
	public Transform transGaussianBlur;

	public UIButton btnSimpleclose;

	public Transform Root;

	public GameObject goContent;

	public UITextMeshPro txtContent;

	public GameObject goRewardItemDay1;

	public GameObject goRewardItemDay2;

	public GameObject goRewardItemDay3;

	public UITextMeshPro txtRebateNum;

	public UITextMeshPro txtRebate;

	public Image imgTitleCN;

	public Image imgTitleEN;

	public UITextMeshPro txtRebateTitle;

	public UIButton btnClose;

	public GameObject goBuy;

	public UIButton btnGoBuy;

	public UITextMeshPro txtGoBuy;

	public Image imgIcon;

	public UITextMeshPro txtOriginalPrice;

	public UIButton btnBought;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transGaussianBlur = GetUIObjectByIndex<Transform>(0);
		btnSimpleclose = GetUIObjectByIndex<UIButton>(1);
		Root = GetUIObjectByIndex<Transform>(2);
		goContent = GetUIObjectByIndex<Transform>(3).gameObject;
		txtContent = GetUIObjectByIndex<UITextMeshPro>(4);
		goRewardItemDay1 = GetUIObjectByIndex<Transform>(5).gameObject;
		goRewardItemDay2 = GetUIObjectByIndex<Transform>(11).gameObject;
		goRewardItemDay3 = GetUIObjectByIndex<Transform>(12).gameObject;
		txtRebateNum = GetUIObjectByIndex<UITextMeshPro>(13);
		txtRebate = GetUIObjectByIndex<UITextMeshPro>(14);
		imgTitleCN = GetUIObjectByIndex<Image>(15);
		imgTitleEN = GetUIObjectByIndex<Image>(16);
		txtRebateTitle = GetUIObjectByIndex<UITextMeshPro>(17);
		btnClose = GetUIObjectByIndex<UIButton>(18);
		goBuy = GetUIObjectByIndex<Transform>(19).gameObject;
		btnGoBuy = GetUIObjectByIndex<UIButton>(20);
		txtGoBuy = GetUIObjectByIndex<UITextMeshPro>(21);
		imgIcon = GetUIObjectByIndex<Image>(22);
		txtOriginalPrice = GetUIObjectByIndex<UITextMeshPro>(23);
		btnBought = GetUIObjectByIndex<UIButton>(24);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(25);
	}
}
