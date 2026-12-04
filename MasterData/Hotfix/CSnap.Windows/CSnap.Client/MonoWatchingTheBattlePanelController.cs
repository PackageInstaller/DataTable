using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoWatchingTheBattlePanelController : UIMonoBase
{
	public Transform contentRightBottom;

	public Image imgConsumeIcon;

	public UITextMeshPro txtConsumeCurNum;

	public UITextMeshPro txtConsumeSplit;

	public UITextMeshPro txtConsumeTotalNum;

	public UIButton btnResurrection;

	public Transform aniBtn;

	public UITextMeshPro txtTimeSelfRescue;

	public Image imgRescueYellow;

	public Image imgRescueRed;

	public Slider sliderTimeSelfRescue;

	public UITextMeshPro txtResurrection;

	public UIButton btnHelp;

	public Image imgHelpGray;

	public Image imgHelpYellow;

	public UITextMeshPro txtHelp;

	public UITextMeshPro txtHelpLeft;

	public UITextMeshPro txtTimeHelp;

	public UITextMeshPro txtTimeSec;

	public UITextMeshPro txtHelpRight;

	public Animation animationUiFxBtnLight;

	public UITextMeshPro txtName;

	public Image imgIcon;

	public Image imgNumberBg;

	public Image imgLine;

	public UITextMeshPro txtNumber;

	public Image imgPlayerIcon;

	public Image imgGray;

	public UIButton btnChange;

	public UIButton btnSignOut;

	public Transform transAllDeadCountDownPanel;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtRescueDesc;

	public UITextMeshPro txtProgressDesc1;

	public Slider sliderProgressAllDead1;

	public Image imgCostIcon;

	public UITextMeshPro txtCostUse;

	public UITextMeshPro txtCostTotal;

	public UIButton btnCancel;

	public UITextMeshPro txtCancel;

	public UIButton btnConfirm;

	public UITextMeshPro txtEnter;

	public Transform transSingleCountDownPanel;

	public UITextMeshPro txtProgressDesc2;

	public Slider sliderProgressAllDead2;

	public override void RegisterUI()
	{
		base.RegisterUI();
		contentRightBottom = GetUIObjectByIndex<Transform>(0);
		imgConsumeIcon = GetUIObjectByIndex<Image>(1);
		txtConsumeCurNum = GetUIObjectByIndex<UITextMeshPro>(2);
		txtConsumeSplit = GetUIObjectByIndex<UITextMeshPro>(3);
		txtConsumeTotalNum = GetUIObjectByIndex<UITextMeshPro>(4);
		btnResurrection = GetUIObjectByIndex<UIButton>(5);
		aniBtn = GetUIObjectByIndex<Transform>(6);
		txtTimeSelfRescue = GetUIObjectByIndex<UITextMeshPro>(7);
		imgRescueYellow = GetUIObjectByIndex<Image>(8);
		imgRescueRed = GetUIObjectByIndex<Image>(9);
		sliderTimeSelfRescue = GetUIObjectByIndex<Slider>(10);
		txtResurrection = GetUIObjectByIndex<UITextMeshPro>(11);
		btnHelp = GetUIObjectByIndex<UIButton>(12);
		imgHelpGray = GetUIObjectByIndex<Image>(13);
		imgHelpYellow = GetUIObjectByIndex<Image>(14);
		txtHelp = GetUIObjectByIndex<UITextMeshPro>(15);
		txtHelpLeft = GetUIObjectByIndex<UITextMeshPro>(16);
		txtTimeHelp = GetUIObjectByIndex<UITextMeshPro>(17);
		txtTimeSec = GetUIObjectByIndex<UITextMeshPro>(18);
		txtHelpRight = GetUIObjectByIndex<UITextMeshPro>(19);
		animationUiFxBtnLight = GetUIObjectByIndex<Animation>(20);
		txtName = GetUIObjectByIndex<UITextMeshPro>(21);
		imgIcon = GetUIObjectByIndex<Image>(22);
		imgNumberBg = GetUIObjectByIndex<Image>(23);
		imgLine = GetUIObjectByIndex<Image>(24);
		txtNumber = GetUIObjectByIndex<UITextMeshPro>(25);
		imgPlayerIcon = GetUIObjectByIndex<Image>(26);
		imgGray = GetUIObjectByIndex<Image>(27);
		btnChange = GetUIObjectByIndex<UIButton>(28);
		btnSignOut = GetUIObjectByIndex<UIButton>(29);
		transAllDeadCountDownPanel = GetUIObjectByIndex<Transform>(30);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(31);
		txtRescueDesc = GetUIObjectByIndex<UITextMeshPro>(32);
		txtProgressDesc1 = GetUIObjectByIndex<UITextMeshPro>(33);
		sliderProgressAllDead1 = GetUIObjectByIndex<Slider>(34);
		imgCostIcon = GetUIObjectByIndex<Image>(35);
		txtCostUse = GetUIObjectByIndex<UITextMeshPro>(36);
		txtCostTotal = GetUIObjectByIndex<UITextMeshPro>(37);
		btnCancel = GetUIObjectByIndex<UIButton>(38);
		txtCancel = GetUIObjectByIndex<UITextMeshPro>(39);
		btnConfirm = GetUIObjectByIndex<UIButton>(40);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(41);
		transSingleCountDownPanel = GetUIObjectByIndex<Transform>(42);
		txtProgressDesc2 = GetUIObjectByIndex<UITextMeshPro>(43);
		sliderProgressAllDead2 = GetUIObjectByIndex<Slider>(44);
	}
}
