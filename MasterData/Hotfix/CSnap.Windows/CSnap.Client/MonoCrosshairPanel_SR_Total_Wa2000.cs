using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_SR_Total_Wa2000 : UIMonoBase
{
	public Image imgMid;

	public Transform transHitFeedback;

	public Image imgHitfeedbackLeftbot;

	public Image imgHitfeedbackLefttop;

	public Image imgHitfeedbackRightbot;

	public Image imgHitfeedbackRighttop;

	public Transform transWeaknessFeedback;

	public Image imgWeaknessfeedbackLeftbot;

	public Image imgWeaknessfeedbackLefttop;

	public Image imgWeaknessfeedbackRightbot;

	public Image imgWeaknessfeedbackRighttop;

	public Transform transKillFeedback;

	public Transform transMidReloadParent;

	public Image imgSpreadLeft;

	public Image imgSpreadRight;

	public Transform contentBullet;

	public Transform transChargeRoot;

	public Image imgChargeImgSliderL;

	public Image imgChargeRing;

	public Image imgChargeImgSliderR;

	public Transform transChargeFullFxGroup;

	public Transform transGrpChargeTxt;

	public UITextMeshPro txtChargeNum;

	public Transform transSecAmrCenter;

	public Image imgSecAmr2;

	public Image imgSecAmrFront;

	public Transform transSecHpCenter;

	public Image imgSecHp;

	public Image imgSecHpFront;

	public Transform transSecHpArrowcenter;

	public Image imgSecHpFrontAr;

	public Image imgSecMid;

	public Transform transSecDistanceSlider;

	public Image imgSecDistanceArrow1;

	public Image imgSecDistanceBlock;

	public Transform transSecHitFeedback;

	public Image imgSecHitfeedbackLeftbot;

	public Image imgSecHitfeedbackLefttop;

	public Image imgSecHitfeedbackRightbot;

	public Image imgSecHitfeedbackRighttop;

	public Transform transSecWeaknessFeedback;

	public Transform transSecKillFeedback;

	public Transform transSecMidReloadParent;

	public Transform transSecChargeRoot;

	public Image imgSecChargeImgSliderL;

	public Image imgSecChargeRing;

	public Image imgSecChargeImgSliderR;

	public Transform transSecChargeFullFxGroup;

	public UITextMeshPro txtSecAutoFireOn;

	public UITextMeshPro txtSecAutoFireOff;

	public Image imgSecAutoFireOff;

	public Image imgSecAutoFireOn;

	public UITextMeshPro txtSecAmmoNum;

	public UITextMeshPro txtSecPlayerNum;

	public UITextMeshPro txtSecPlayerPercent;

	public Transform transSecGrpChargeTxt;

	public UITextMeshPro txtSecChargeNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgMid = GetUIObjectByIndex<Image>(0);
		transHitFeedback = GetUIObjectByIndex<Transform>(1);
		imgHitfeedbackLeftbot = GetUIObjectByIndex<Image>(2);
		imgHitfeedbackLefttop = GetUIObjectByIndex<Image>(3);
		imgHitfeedbackRightbot = GetUIObjectByIndex<Image>(4);
		imgHitfeedbackRighttop = GetUIObjectByIndex<Image>(5);
		transWeaknessFeedback = GetUIObjectByIndex<Transform>(6);
		imgWeaknessfeedbackLeftbot = GetUIObjectByIndex<Image>(7);
		imgWeaknessfeedbackLefttop = GetUIObjectByIndex<Image>(8);
		imgWeaknessfeedbackRightbot = GetUIObjectByIndex<Image>(9);
		imgWeaknessfeedbackRighttop = GetUIObjectByIndex<Image>(10);
		transKillFeedback = GetUIObjectByIndex<Transform>(11);
		transMidReloadParent = GetUIObjectByIndex<Transform>(12);
		imgSpreadLeft = GetUIObjectByIndex<Image>(13);
		imgSpreadRight = GetUIObjectByIndex<Image>(14);
		contentBullet = GetUIObjectByIndex<Transform>(15);
		transChargeRoot = GetUIObjectByIndex<Transform>(16);
		imgChargeImgSliderL = GetUIObjectByIndex<Image>(17);
		imgChargeRing = GetUIObjectByIndex<Image>(18);
		imgChargeImgSliderR = GetUIObjectByIndex<Image>(19);
		transChargeFullFxGroup = GetUIObjectByIndex<Transform>(20);
		transGrpChargeTxt = GetUIObjectByIndex<Transform>(21);
		txtChargeNum = GetUIObjectByIndex<UITextMeshPro>(22);
		transSecAmrCenter = GetUIObjectByIndex<Transform>(23);
		imgSecAmr2 = GetUIObjectByIndex<Image>(24);
		imgSecAmrFront = GetUIObjectByIndex<Image>(25);
		transSecHpCenter = GetUIObjectByIndex<Transform>(26);
		imgSecHp = GetUIObjectByIndex<Image>(27);
		imgSecHpFront = GetUIObjectByIndex<Image>(28);
		transSecHpArrowcenter = GetUIObjectByIndex<Transform>(29);
		imgSecHpFrontAr = GetUIObjectByIndex<Image>(30);
		imgSecMid = GetUIObjectByIndex<Image>(31);
		transSecDistanceSlider = GetUIObjectByIndex<Transform>(32);
		imgSecDistanceArrow1 = GetUIObjectByIndex<Image>(33);
		imgSecDistanceBlock = GetUIObjectByIndex<Image>(34);
		transSecHitFeedback = GetUIObjectByIndex<Transform>(35);
		imgSecHitfeedbackLeftbot = GetUIObjectByIndex<Image>(36);
		imgSecHitfeedbackLefttop = GetUIObjectByIndex<Image>(37);
		imgSecHitfeedbackRightbot = GetUIObjectByIndex<Image>(38);
		imgSecHitfeedbackRighttop = GetUIObjectByIndex<Image>(39);
		transSecWeaknessFeedback = GetUIObjectByIndex<Transform>(40);
		transSecKillFeedback = GetUIObjectByIndex<Transform>(41);
		transSecMidReloadParent = GetUIObjectByIndex<Transform>(42);
		transSecChargeRoot = GetUIObjectByIndex<Transform>(43);
		imgSecChargeImgSliderL = GetUIObjectByIndex<Image>(44);
		imgSecChargeRing = GetUIObjectByIndex<Image>(45);
		imgSecChargeImgSliderR = GetUIObjectByIndex<Image>(46);
		transSecChargeFullFxGroup = GetUIObjectByIndex<Transform>(47);
		txtSecAutoFireOn = GetUIObjectByIndex<UITextMeshPro>(48);
		txtSecAutoFireOff = GetUIObjectByIndex<UITextMeshPro>(49);
		imgSecAutoFireOff = GetUIObjectByIndex<Image>(50);
		imgSecAutoFireOn = GetUIObjectByIndex<Image>(51);
		txtSecAmmoNum = GetUIObjectByIndex<UITextMeshPro>(52);
		txtSecPlayerNum = GetUIObjectByIndex<UITextMeshPro>(53);
		txtSecPlayerPercent = GetUIObjectByIndex<UITextMeshPro>(54);
		transSecGrpChargeTxt = GetUIObjectByIndex<Transform>(55);
		txtSecChargeNum = GetUIObjectByIndex<UITextMeshPro>(56);
	}
}
