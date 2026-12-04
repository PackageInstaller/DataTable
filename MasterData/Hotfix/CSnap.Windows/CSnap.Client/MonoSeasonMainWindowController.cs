using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSeasonMainWindowController : UIMonoBase
{
	public ComTitleBar ComTitleBar;

	public UITextMeshPro txtTime;

	public UITextMeshPro txtTime2;

	public Image imgProgress;

	public Image imgProgressSel;

	public RawImage rawimgRankIcon;

	public Image imgRankNum;

	public UITextMeshPro txtCurPoints;

	public UITextMeshPro txtSplash;

	public UITextMeshPro txtRequirePoints;

	public UITextMeshPro txtRank;

	public UITextMeshPro txtRankDesc;

	public UIButton btnRankMap;

	public GameObject goBottom;

	public UIButton btnRank;

	public Image imgRewardfull;

	public Transform transRootComplete;

	public Image imgArrowComplete;

	public GameObject goNormalBg;

	public GameObject goSelectBg;

	public Slider sliderReward;

	public GameObject goRewardLayout;

	public UITextMeshPro txtDes;

	public UITextMeshPro txtScore;

	public UITextMeshPro txtScoreNum;

	public GameObject goNoRewardLayout;

	public Transform grpItem;

	public Transform ComItem;

	public GameObject goComFrmRedDotItem;

	public UIButton btnReward;

	public UIButton btnGoBattle;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(0);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(11);
		txtTime2 = GetUIObjectByIndex<UITextMeshPro>(12);
		imgProgress = GetUIObjectByIndex<Image>(13);
		imgProgressSel = GetUIObjectByIndex<Image>(14);
		rawimgRankIcon = GetUIObjectByIndex<RawImage>(15);
		imgRankNum = GetUIObjectByIndex<Image>(16);
		txtCurPoints = GetUIObjectByIndex<UITextMeshPro>(17);
		txtSplash = GetUIObjectByIndex<UITextMeshPro>(18);
		txtRequirePoints = GetUIObjectByIndex<UITextMeshPro>(19);
		txtRank = GetUIObjectByIndex<UITextMeshPro>(20);
		txtRankDesc = GetUIObjectByIndex<UITextMeshPro>(21);
		btnRankMap = GetUIObjectByIndex<UIButton>(22);
		goBottom = GetUIObjectByIndex<Transform>(23).gameObject;
		btnRank = GetUIObjectByIndex<UIButton>(24);
		imgRewardfull = GetUIObjectByIndex<Image>(25);
		transRootComplete = GetUIObjectByIndex<Transform>(26);
		imgArrowComplete = GetUIObjectByIndex<Image>(27);
		goNormalBg = GetUIObjectByIndex<Transform>(28).gameObject;
		goSelectBg = GetUIObjectByIndex<Transform>(29).gameObject;
		sliderReward = GetUIObjectByIndex<Slider>(30);
		goRewardLayout = GetUIObjectByIndex<Transform>(31).gameObject;
		txtDes = GetUIObjectByIndex<UITextMeshPro>(32);
		txtScore = GetUIObjectByIndex<UITextMeshPro>(33);
		txtScoreNum = GetUIObjectByIndex<UITextMeshPro>(34);
		goNoRewardLayout = GetUIObjectByIndex<Transform>(35).gameObject;
		grpItem = GetUIObjectByIndex<Transform>(36);
		ComItem = GetUIObjectByIndex<Transform>(37);
		goComFrmRedDotItem = GetUIObjectByIndex<Transform>(55).gameObject;
		btnReward = GetUIObjectByIndex<UIButton>(56);
		btnGoBattle = GetUIObjectByIndex<UIButton>(57);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(58);
	}
}
