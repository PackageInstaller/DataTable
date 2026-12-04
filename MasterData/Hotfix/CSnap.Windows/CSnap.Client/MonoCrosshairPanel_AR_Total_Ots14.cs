using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_AR_Total_Ots14 : UIMonoBase
{
	public Image imgMid;

	public Transform transSpreadParent;

	public Image imgSpreadTop;

	public Image imgSpreadBot;

	public Image imgSpreadLeft;

	public Image imgSpreadRight;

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

	public Transform transMidReloadParent;

	public Transform transKillFeedback;

	public Slider sliderBullet;

	public Image imgBulletFill;

	public Transform transSecPlayerHudItem2D;

	public Image imgSecMid;

	public Transform transSecSpreadParent;

	public Image imgSecSpreadTop;

	public Image imgSecSpreadBot;

	public Image imgSecSpreadLeft;

	public Image imgSecSpreadRight;

	public Image imgSecAutoFireOff;

	public Image imgSecAutoFireOn;

	public Slider sliderSecDistanceSlider;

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

	public UITextMeshPro txtSecAmmoNum;

	public UITextMeshPro txtSecAutoFireOn;

	public UITextMeshPro txtSecAutoFireOff;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgMid = GetUIObjectByIndex<Image>(0);
		transSpreadParent = GetUIObjectByIndex<Transform>(1);
		imgSpreadTop = GetUIObjectByIndex<Image>(2);
		imgSpreadBot = GetUIObjectByIndex<Image>(3);
		imgSpreadLeft = GetUIObjectByIndex<Image>(4);
		imgSpreadRight = GetUIObjectByIndex<Image>(5);
		transHitFeedback = GetUIObjectByIndex<Transform>(6);
		imgHitfeedbackLeftbot = GetUIObjectByIndex<Image>(7);
		imgHitfeedbackLefttop = GetUIObjectByIndex<Image>(8);
		imgHitfeedbackRightbot = GetUIObjectByIndex<Image>(9);
		imgHitfeedbackRighttop = GetUIObjectByIndex<Image>(10);
		transWeaknessFeedback = GetUIObjectByIndex<Transform>(11);
		imgWeaknessfeedbackLeftbot = GetUIObjectByIndex<Image>(12);
		imgWeaknessfeedbackLefttop = GetUIObjectByIndex<Image>(13);
		imgWeaknessfeedbackRightbot = GetUIObjectByIndex<Image>(14);
		imgWeaknessfeedbackRighttop = GetUIObjectByIndex<Image>(15);
		transMidReloadParent = GetUIObjectByIndex<Transform>(16);
		transKillFeedback = GetUIObjectByIndex<Transform>(17);
		sliderBullet = GetUIObjectByIndex<Slider>(18);
		imgBulletFill = GetUIObjectByIndex<Image>(19);
		transSecPlayerHudItem2D = GetUIObjectByIndex<Transform>(20);
		imgSecMid = GetUIObjectByIndex<Image>(28);
		transSecSpreadParent = GetUIObjectByIndex<Transform>(29);
		imgSecSpreadTop = GetUIObjectByIndex<Image>(30);
		imgSecSpreadBot = GetUIObjectByIndex<Image>(31);
		imgSecSpreadLeft = GetUIObjectByIndex<Image>(32);
		imgSecSpreadRight = GetUIObjectByIndex<Image>(33);
		imgSecAutoFireOff = GetUIObjectByIndex<Image>(34);
		imgSecAutoFireOn = GetUIObjectByIndex<Image>(35);
		sliderSecDistanceSlider = GetUIObjectByIndex<Slider>(36);
		imgSecDistanceArrow1 = GetUIObjectByIndex<Image>(37);
		imgSecDistanceBlock = GetUIObjectByIndex<Image>(38);
		transSecHitFeedback = GetUIObjectByIndex<Transform>(39);
		imgSecHitfeedbackLeftbot = GetUIObjectByIndex<Image>(40);
		imgSecHitfeedbackLefttop = GetUIObjectByIndex<Image>(41);
		imgSecHitfeedbackRightbot = GetUIObjectByIndex<Image>(42);
		imgSecHitfeedbackRighttop = GetUIObjectByIndex<Image>(43);
		transSecWeaknessFeedback = GetUIObjectByIndex<Transform>(44);
		transSecKillFeedback = GetUIObjectByIndex<Transform>(45);
		transSecMidReloadParent = GetUIObjectByIndex<Transform>(46);
		txtSecAmmoNum = GetUIObjectByIndex<UITextMeshPro>(47);
		txtSecAutoFireOn = GetUIObjectByIndex<UITextMeshPro>(48);
		txtSecAutoFireOff = GetUIObjectByIndex<UITextMeshPro>(49);
	}
}
