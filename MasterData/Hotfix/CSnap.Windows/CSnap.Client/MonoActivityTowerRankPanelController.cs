using UnityEngine;

namespace CSnap.Client;

public class MonoActivityTowerRankPanelController : UIMonoBase
{
	public Animation animationActivityComBg;

	public Transform imgBg;

	public GameObject goRankList;

	public UITextMeshPro txtTitle;

	public UIButton btnHint;

	public Transform Root;

	public UITextMeshPro txtTimeLeft;

	public Transform grpTxt;

	public UITextMeshPro txtSelfRank;

	public GameObject goCurScore;

	public UITextMeshPro txtSelfScore;

	public GameObject goCurReward;

	public UITextMeshPro txtSelfReward;

	public UIScrollView scrollRewardList;

	public UIButton btnRank;

	public UIButton btnReward;

	public UIButton btnComBtnV2ItemY;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		animationActivityComBg = GetUIObjectByIndex<Animation>(0);
		imgBg = GetUIObjectByIndex<Transform>(1);
		goRankList = GetUIObjectByIndex<Transform>(2).gameObject;
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(16);
		btnHint = GetUIObjectByIndex<UIButton>(17);
		Root = UIMonoBase.FindUIObjectPath<Transform>(transform, "Root/grp_Content/grp_Left/grp_Right/grp_Title/#btn_hint/#Root");
		txtTimeLeft = GetUIObjectByIndex<UITextMeshPro>(18);
		grpTxt = GetUIObjectByIndex<Transform>(19);
		txtSelfRank = GetUIObjectByIndex<UITextMeshPro>(20);
		goCurScore = GetUIObjectByIndex<Transform>(21).gameObject;
		txtSelfScore = GetUIObjectByIndex<UITextMeshPro>(22);
		goCurReward = GetUIObjectByIndex<Transform>(23).gameObject;
		txtSelfReward = GetUIObjectByIndex<UITextMeshPro>(24);
		scrollRewardList = GetUIObjectByIndex<UIScrollView>(25);
		btnRank = GetUIObjectByIndex<UIButton>(26);
		btnReward = UIMonoBase.FindUIObjectPath<UIButton>(transform, "Root/grp_Content/grp_Left/grp_Right/#btn_Reward");
		btnComBtnV2ItemY = GetUIObjectByIndex<UIButton>(27);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(28);
	}
}
