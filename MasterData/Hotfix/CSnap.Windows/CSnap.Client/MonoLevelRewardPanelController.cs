using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLevelRewardPanelController : UIMonoBase
{
	public Image imgItemIcon;

	public Image imgQuality;

	public UITextMeshPro txtItemName;

	public UIButton btnDetail;

	public UITextMeshPro txtItemDesc;

	public UIList_New listFunc;

	public UITextMeshPro txtLevel;

	public Slider sliderRewardExp;

	public UITextMeshPro txtCurExp;

	public UITextMeshPro txtSlpash;

	public UITextMeshPro txtRequireEXP;

	public UISelectScrollView scrollReward;

	public GameObject goRewardStage;

	public Transform LevelRewardItemView;

	public UIButton btnGainall;

	public UITextMeshPro txtEnter;

	public UIButton btnGrowthFund;

	public Image imgRewardIcon;

	public UITextMeshPro txtRebateNum;

	public Transform transRewardPreview;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgItemIcon = GetUIObjectByIndex<Image>(0);
		imgQuality = GetUIObjectByIndex<Image>(4);
		txtItemName = GetUIObjectByIndex<UITextMeshPro>(5);
		btnDetail = GetUIObjectByIndex<UIButton>(6);
		txtItemDesc = GetUIObjectByIndex<UITextMeshPro>(7);
		listFunc = GetUIObjectByIndex<UIList_New>(8);
		txtLevel = GetUIObjectByIndex<UITextMeshPro>(9);
		sliderRewardExp = GetUIObjectByIndex<Slider>(10);
		txtCurExp = GetUIObjectByIndex<UITextMeshPro>(11);
		txtSlpash = GetUIObjectByIndex<UITextMeshPro>(12);
		txtRequireEXP = GetUIObjectByIndex<UITextMeshPro>(13);
		scrollReward = GetUIObjectByIndex<UISelectScrollView>(14);
		goRewardStage = GetUIObjectByIndex<Transform>(42).gameObject;
		LevelRewardItemView = GetUIObjectByIndex<Transform>(43);
		btnGainall = GetUIObjectByIndex<UIButton>(44);
		txtEnter = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/#btn_gainall/Root/#txt_Enter");
		btnGrowthFund = GetUIObjectByIndex<UIButton>(45);
		imgRewardIcon = GetUIObjectByIndex<Image>(46);
		txtRebateNum = GetUIObjectByIndex<UITextMeshPro>(47);
		transRewardPreview = GetUIObjectByIndex<Transform>(48);
	}
}
