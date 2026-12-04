using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_SMG_Total_MP7 : UIMonoBase
{
	public Transform transSpreadParent;

	public Image imgSpreadTop;

	public Image imgSpreadBot;

	public Image imgSpreadLeft;

	public Image imgSpreadRight;

	public Image imgMid;

	public Image imgSpread;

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

	public Slider sliderBullet;

	public Image imgAmmoFill;

	public Transform transSecPlayerHudItem2D;

	public Image imgSecMid;

	public Transform transSecHitFeedback;

	public Image imgSecHitfeedbackLeftbot;

	public Image imgSecHitfeedbackLefttop;

	public Image imgSecHitfeedbackRightbot;

	public Image imgSecHitfeedbackRighttop;

	public Transform transSecWeaknessFeedback;

	public Image imgSpreadSecond;

	public Slider sliderSecDistanceSlider;

	public Image imgSecDistanceArrow1;

	public Image imgSecDistanceBlock;

	public UITextMeshPro txtSecAmmoNum;

	public UITextMeshPro txtSecAutoFireOn;

	public UITextMeshPro txtSecAutoFireOff;

	public Transform imgSecAutoFireOff;

	public Transform imgSecAutoFireOn;

	public Transform transSecSpreadParent;

	public Image imgSecSpreadTop;

	public Image imgSecSpreadBot;

	public Image imgSecSpreadLeft;

	public Image imgSecSpreadRight;

	public Transform transSecKillFeedback;

	public Transform transSecMidReloadParent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transSpreadParent = GetUIObjectByIndex<Transform>(0);
		imgSpreadTop = GetUIObjectByIndex<Image>(1);
		imgSpreadBot = GetUIObjectByIndex<Image>(2);
		imgSpreadLeft = GetUIObjectByIndex<Image>(3);
		imgSpreadRight = GetUIObjectByIndex<Image>(4);
		imgMid = GetUIObjectByIndex<Image>(5);
		imgSpread = GetUIObjectByIndex<Image>(6);
		transHitFeedback = GetUIObjectByIndex<Transform>(7);
		imgHitfeedbackLeftbot = GetUIObjectByIndex<Image>(8);
		imgHitfeedbackLefttop = GetUIObjectByIndex<Image>(9);
		imgHitfeedbackRightbot = GetUIObjectByIndex<Image>(10);
		imgHitfeedbackRighttop = GetUIObjectByIndex<Image>(11);
		transWeaknessFeedback = GetUIObjectByIndex<Transform>(12);
		imgWeaknessfeedbackLeftbot = GetUIObjectByIndex<Image>(13);
		imgWeaknessfeedbackLefttop = GetUIObjectByIndex<Image>(14);
		imgWeaknessfeedbackRightbot = GetUIObjectByIndex<Image>(15);
		imgWeaknessfeedbackRighttop = GetUIObjectByIndex<Image>(16);
		transKillFeedback = GetUIObjectByIndex<Transform>(17);
		transMidReloadParent = GetUIObjectByIndex<Transform>(18);
		sliderBullet = GetUIObjectByIndex<Slider>(19);
		imgAmmoFill = GetUIObjectByIndex<Image>(20);
		transSecPlayerHudItem2D = GetUIObjectByIndex<Transform>(21);
		imgSecMid = GetUIObjectByIndex<Image>(29);
		transSecHitFeedback = GetUIObjectByIndex<Transform>(30);
		imgSecHitfeedbackLeftbot = GetUIObjectByIndex<Image>(31);
		imgSecHitfeedbackLefttop = GetUIObjectByIndex<Image>(32);
		imgSecHitfeedbackRightbot = GetUIObjectByIndex<Image>(33);
		imgSecHitfeedbackRighttop = GetUIObjectByIndex<Image>(34);
		transSecWeaknessFeedback = GetUIObjectByIndex<Transform>(35);
		imgSpreadSecond = GetUIObjectByIndex<Image>(36);
		sliderSecDistanceSlider = GetUIObjectByIndex<Slider>(37);
		imgSecDistanceArrow1 = GetUIObjectByIndex<Image>(38);
		imgSecDistanceBlock = GetUIObjectByIndex<Image>(39);
		txtSecAmmoNum = GetUIObjectByIndex<UITextMeshPro>(40);
		txtSecAutoFireOn = GetUIObjectByIndex<UITextMeshPro>(41);
		txtSecAutoFireOff = GetUIObjectByIndex<UITextMeshPro>(42);
		imgSecAutoFireOff = GetUIObjectByIndex<Transform>(43);
		imgSecAutoFireOn = GetUIObjectByIndex<Transform>(44);
		transSecSpreadParent = GetUIObjectByIndex<Transform>(45);
		imgSecSpreadTop = GetUIObjectByIndex<Image>(46);
		imgSecSpreadBot = GetUIObjectByIndex<Image>(47);
		imgSecSpreadLeft = GetUIObjectByIndex<Image>(48);
		imgSecSpreadRight = GetUIObjectByIndex<Image>(49);
		transSecKillFeedback = GetUIObjectByIndex<Transform>(50);
		transSecMidReloadParent = GetUIObjectByIndex<Transform>(51);
	}
}
