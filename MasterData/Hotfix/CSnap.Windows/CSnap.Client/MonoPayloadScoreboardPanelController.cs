using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPayloadScoreboardPanelController : UIMonoBase
{
	public Transform BattlePvpTeamHeadItem;

	public Image imgPonint;

	public Slider sliderLeftTeam;

	public Image imgLeftTeamSliderDown;

	public Image imgLeftTeamSlider;

	public Transform transMaskL;

	public Slider sliderLeftShadow;

	public Transform transLeftTagShadow;

	public Slider sliderLeftCheckPoint;

	public Transform transLeftCheckPointRoot;

	public Slider sliderRightTeam;

	public Image imgRightTeamSliderDown;

	public Image imgRightTeamSlider;

	public Transform transMaskR;

	public Slider sliderRightShadow;

	public Transform transRightTagShadow;

	public Slider sliderRightCheckPoint;

	public Transform transRightCheckPointRoot;

	public Transform transBot;

	public Image imgNumBg1;

	public UITextMeshPro txtNum1;

	public Image imgNumBg2;

	public UITextMeshPro txtNum2;

	public Slider sliderBotIcon;

	public Image imgBotIcon;

	public Slider sliderLeftbotIcon;

	public Image imgLeftbotIcon;

	public Slider sliderRightbotIcon;

	public Image imgRightbotIcon;

	public Slider sliderLeftScoreEntity;

	public Image imgLeftTagSelf;

	public Transform transLeftTagEffSelf;

	public Image imgLeftTagEnemy;

	public Transform transLeftTagEffEnemy;

	public Slider sliderRightScoreEntity;

	public Image imgRightTagEnemy;

	public Transform transRightTagEffEnemy;

	public Image imgRightTagSelf;

	public Transform transRightTagEffSelf;

	public Image imgLeftCheckPoint;

	public Transform pointGlowL03;

	public Transform pointGlowL01;

	public Transform pointGlowL02;

	public Image imgRightCheckPoint;

	public Image imgLeftTarget;

	public Image imgRightTarget;

	public Image imgLeftDisBg;

	public Image imgLeftDisTag;

	public UITextMeshPro txtLeftDisHead;

	public UITextMeshPro txtLeftDisTail;

	public UITextMeshPro txtLeftDisM;

	public Image imgRightDisBg;

	public Image imgRightDisTag;

	public UITextMeshPro txtRightDisHead;

	public UITextMeshPro txtRightDisTail;

	public UITextMeshPro txtRightDisM;

	public Transform transDesc;

	public GameObject goTime;

	public UITextMeshPro txtTimeLeft;

	public Slider sliderOverTime;

	public UITextMeshPro txtOverTime;

	public Image imgOverTimeUp;

	public Transform FxGroup;

	public UITextMeshPro txtWaitOpen;

	public Animation aniBothTeamIn;

	public Transform transForceEnd;

	public UITextMeshPro txtForceEnd;

	public Transform transScoreItem;

	public Image imgNml;

	public Image imgSel;

	public UIButton btnDetail;

	public override void RegisterUI()
	{
		base.RegisterUI();
		BattlePvpTeamHeadItem = GetUIObjectByIndex<Transform>(0);
		imgPonint = GetUIObjectByIndex<Image>(10);
		sliderLeftTeam = GetUIObjectByIndex<Slider>(11);
		imgLeftTeamSliderDown = GetUIObjectByIndex<Image>(12);
		imgLeftTeamSlider = GetUIObjectByIndex<Image>(13);
		transMaskL = GetUIObjectByIndex<Transform>(14);
		sliderLeftShadow = GetUIObjectByIndex<Slider>(15);
		transLeftTagShadow = GetUIObjectByIndex<Transform>(16);
		sliderLeftCheckPoint = GetUIObjectByIndex<Slider>(17);
		transLeftCheckPointRoot = GetUIObjectByIndex<Transform>(18);
		sliderRightTeam = GetUIObjectByIndex<Slider>(19);
		imgRightTeamSliderDown = GetUIObjectByIndex<Image>(20);
		imgRightTeamSlider = GetUIObjectByIndex<Image>(21);
		transMaskR = GetUIObjectByIndex<Transform>(22);
		sliderRightShadow = GetUIObjectByIndex<Slider>(23);
		transRightTagShadow = GetUIObjectByIndex<Transform>(24);
		sliderRightCheckPoint = GetUIObjectByIndex<Slider>(25);
		transRightCheckPointRoot = GetUIObjectByIndex<Transform>(26);
		transBot = GetUIObjectByIndex<Transform>(27);
		imgNumBg1 = GetUIObjectByIndex<Image>(28);
		txtNum1 = GetUIObjectByIndex<UITextMeshPro>(29);
		imgNumBg2 = GetUIObjectByIndex<Image>(30);
		txtNum2 = GetUIObjectByIndex<UITextMeshPro>(31);
		sliderBotIcon = GetUIObjectByIndex<Slider>(32);
		imgBotIcon = GetUIObjectByIndex<Image>(33);
		sliderLeftbotIcon = GetUIObjectByIndex<Slider>(34);
		imgLeftbotIcon = GetUIObjectByIndex<Image>(35);
		sliderRightbotIcon = GetUIObjectByIndex<Slider>(36);
		imgRightbotIcon = GetUIObjectByIndex<Image>(37);
		sliderLeftScoreEntity = GetUIObjectByIndex<Slider>(38);
		imgLeftTagSelf = GetUIObjectByIndex<Image>(39);
		transLeftTagEffSelf = GetUIObjectByIndex<Transform>(40);
		imgLeftTagEnemy = GetUIObjectByIndex<Image>(41);
		transLeftTagEffEnemy = GetUIObjectByIndex<Transform>(42);
		sliderRightScoreEntity = GetUIObjectByIndex<Slider>(43);
		imgRightTagEnemy = GetUIObjectByIndex<Image>(44);
		transRightTagEffEnemy = GetUIObjectByIndex<Transform>(45);
		imgRightTagSelf = GetUIObjectByIndex<Image>(46);
		transRightTagEffSelf = GetUIObjectByIndex<Transform>(47);
		imgLeftCheckPoint = GetUIObjectByIndex<Image>(48);
		pointGlowL03 = GetUIObjectByIndex<Transform>(49);
		pointGlowL01 = GetUIObjectByIndex<Transform>(50);
		pointGlowL02 = GetUIObjectByIndex<Transform>(51);
		imgRightCheckPoint = GetUIObjectByIndex<Image>(52);
		imgLeftTarget = GetUIObjectByIndex<Image>(53);
		imgRightTarget = GetUIObjectByIndex<Image>(54);
		imgLeftDisBg = GetUIObjectByIndex<Image>(55);
		imgLeftDisTag = GetUIObjectByIndex<Image>(56);
		txtLeftDisHead = GetUIObjectByIndex<UITextMeshPro>(57);
		txtLeftDisTail = GetUIObjectByIndex<UITextMeshPro>(58);
		txtLeftDisM = GetUIObjectByIndex<UITextMeshPro>(59);
		imgRightDisBg = GetUIObjectByIndex<Image>(60);
		imgRightDisTag = GetUIObjectByIndex<Image>(61);
		txtRightDisHead = GetUIObjectByIndex<UITextMeshPro>(62);
		txtRightDisTail = GetUIObjectByIndex<UITextMeshPro>(63);
		txtRightDisM = GetUIObjectByIndex<UITextMeshPro>(64);
		transDesc = GetUIObjectByIndex<Transform>(65);
		goTime = GetUIObjectByIndex<Transform>(66).gameObject;
		txtTimeLeft = GetUIObjectByIndex<UITextMeshPro>(67);
		sliderOverTime = GetUIObjectByIndex<Slider>(68);
		txtOverTime = GetUIObjectByIndex<UITextMeshPro>(69);
		imgOverTimeUp = GetUIObjectByIndex<Image>(70);
		FxGroup = GetUIObjectByIndex<Transform>(71);
		txtWaitOpen = GetUIObjectByIndex<UITextMeshPro>(72);
		aniBothTeamIn = GetUIObjectByIndex<Animation>(73);
		transForceEnd = GetUIObjectByIndex<Transform>(74);
		txtForceEnd = GetUIObjectByIndex<UITextMeshPro>(75);
		transScoreItem = GetUIObjectByIndex<Transform>(76);
		imgNml = GetUIObjectByIndex<Image>(77);
		imgSel = GetUIObjectByIndex<Image>(78);
		btnDetail = GetUIObjectByIndex<UIButton>(79);
	}
}
