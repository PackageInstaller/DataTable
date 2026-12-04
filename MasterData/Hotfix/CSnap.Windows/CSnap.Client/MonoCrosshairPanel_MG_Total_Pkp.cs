using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_MG_Total_Pkp : UIMonoBase
{
	public Transform transSpreadParent;

	public Image imgFrontSightPkpOff3Normal;

	public Image imgFrontSightPkpOnBarNormal;

	public Image imgFrontSightPkpOnSpinUpBarNormal;

	public Transform transProhibitNormal;

	public Image imgFrontSightPkpProhibitNormal;

	public Transform transHitFeedback;

	public Image imgHitfeedbackLeftbot;

	public Image imgHitfeedbackLefttop;

	public Image imgHitfeedbackRightbot;

	public Image imgHitfeedbackRighttop;

	public Transform transWeaknessFeedback;

	public Image imgWeaknessfeedbackLeftbotNormal;

	public Image imgWeaknessfeedbackLefttopNormal;

	public Image imgWeaknessfeedbackRightbotNormal;

	public Image imgWeaknessfeedbackRighttopNormal;

	public Transform transKillFeedback;

	public Transform transSecPlayerHudItem2D;

	public Transform transSecSpreadParent;

	public Image imgFrontSightPkpOff3Second;

	public Image imgFrontSightPkpOnBarSecond;

	public Image imgFrontSightPkpOnSpinUpBarSecond;

	public Image imgFrontSightPkpOn6;

	public Image imgFrontSightPkpOn4;

	public Image imgFrontSightPkpOn7;

	public Image imgComFrontSightLine4;

	public Image imgFrontSightPkpOn1;

	public Image imgComFrontSightLine42;

	public Slider sliderSecDistanceSlider;

	public Image imgSecDistanceArrow1;

	public Image imgSecDistanceBlock;

	public Transform transSecHitFeedback;

	public Image imgSecHitfeedbackLeftbot;

	public Image imgSecHitfeedbackLefttop;

	public Image imgSecHitfeedbackRightbot;

	public Image imgSecHitfeedbackRighttop;

	public Transform transSecWeaknessFeedback;

	public Image imgWeaknessfeedbackLeftbotSec;

	public Image imgWeaknessfeedbackLefttopSec;

	public Image imgWeaknessfeedbackRightbotSec;

	public Image imgWeaknessfeedbackRighttopSec;

	public Transform transProhibitSec;

	public Image imgFrontSightPkpProhibitSec;

	public Image imgFrontSightPkpOn81;

	public Image imgFrontSightPkpOn82;

	public Image imgFrontSightPkpOn83;

	public Image imgFrontSightPkpOn84;

	public Image imgComFrontSightLine3;

	public Image imgFrontSightPkpOn2;

	public Image imgFrontSightPkpOn3;

	public Image imgFrontSightPkpOn5;

	public Image imgFrontSightPkpOn52;

	public Transform transSecKillFeedback;

	public Image imgSecAutoFireOff;

	public Image imgSecAutoFireOn;

	public UITextMeshPro txtSecAutoFireOn;

	public UITextMeshPro txtSecAutoFireOff;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transSpreadParent = GetUIObjectByIndex<Transform>(0);
		imgFrontSightPkpOff3Normal = GetUIObjectByIndex<Image>(1);
		imgFrontSightPkpOnBarNormal = GetUIObjectByIndex<Image>(2);
		imgFrontSightPkpOnSpinUpBarNormal = GetUIObjectByIndex<Image>(3);
		transProhibitNormal = GetUIObjectByIndex<Transform>(4);
		imgFrontSightPkpProhibitNormal = GetUIObjectByIndex<Image>(5);
		transHitFeedback = GetUIObjectByIndex<Transform>(6);
		imgHitfeedbackLeftbot = GetUIObjectByIndex<Image>(7);
		imgHitfeedbackLefttop = GetUIObjectByIndex<Image>(8);
		imgHitfeedbackRightbot = GetUIObjectByIndex<Image>(9);
		imgHitfeedbackRighttop = GetUIObjectByIndex<Image>(10);
		transWeaknessFeedback = GetUIObjectByIndex<Transform>(11);
		imgWeaknessfeedbackLeftbotNormal = GetUIObjectByIndex<Image>(12);
		imgWeaknessfeedbackLefttopNormal = GetUIObjectByIndex<Image>(13);
		imgWeaknessfeedbackRightbotNormal = GetUIObjectByIndex<Image>(14);
		imgWeaknessfeedbackRighttopNormal = GetUIObjectByIndex<Image>(15);
		transKillFeedback = GetUIObjectByIndex<Transform>(16);
		transSecPlayerHudItem2D = GetUIObjectByIndex<Transform>(17);
		transSecSpreadParent = GetUIObjectByIndex<Transform>(25);
		imgFrontSightPkpOff3Second = GetUIObjectByIndex<Image>(26);
		imgFrontSightPkpOnBarSecond = GetUIObjectByIndex<Image>(27);
		imgFrontSightPkpOnSpinUpBarSecond = GetUIObjectByIndex<Image>(28);
		imgFrontSightPkpOn6 = GetUIObjectByIndex<Image>(29);
		imgFrontSightPkpOn4 = GetUIObjectByIndex<Image>(30);
		imgFrontSightPkpOn7 = GetUIObjectByIndex<Image>(31);
		imgComFrontSightLine4 = GetUIObjectByIndex<Image>(32);
		imgFrontSightPkpOn1 = GetUIObjectByIndex<Image>(33);
		imgComFrontSightLine42 = GetUIObjectByIndex<Image>(34);
		sliderSecDistanceSlider = GetUIObjectByIndex<Slider>(35);
		imgSecDistanceArrow1 = GetUIObjectByIndex<Image>(36);
		imgSecDistanceBlock = GetUIObjectByIndex<Image>(37);
		transSecHitFeedback = GetUIObjectByIndex<Transform>(38);
		imgSecHitfeedbackLeftbot = GetUIObjectByIndex<Image>(39);
		imgSecHitfeedbackLefttop = GetUIObjectByIndex<Image>(40);
		imgSecHitfeedbackRightbot = GetUIObjectByIndex<Image>(41);
		imgSecHitfeedbackRighttop = GetUIObjectByIndex<Image>(42);
		transSecWeaknessFeedback = GetUIObjectByIndex<Transform>(43);
		imgWeaknessfeedbackLeftbotSec = GetUIObjectByIndex<Image>(44);
		imgWeaknessfeedbackLefttopSec = GetUIObjectByIndex<Image>(45);
		imgWeaknessfeedbackRightbotSec = GetUIObjectByIndex<Image>(46);
		imgWeaknessfeedbackRighttopSec = GetUIObjectByIndex<Image>(47);
		transProhibitSec = GetUIObjectByIndex<Transform>(48);
		imgFrontSightPkpProhibitSec = GetUIObjectByIndex<Image>(49);
		imgFrontSightPkpOn81 = GetUIObjectByIndex<Image>(50);
		imgFrontSightPkpOn82 = GetUIObjectByIndex<Image>(51);
		imgFrontSightPkpOn83 = GetUIObjectByIndex<Image>(52);
		imgFrontSightPkpOn84 = GetUIObjectByIndex<Image>(53);
		imgComFrontSightLine3 = GetUIObjectByIndex<Image>(54);
		imgFrontSightPkpOn2 = GetUIObjectByIndex<Image>(55);
		imgFrontSightPkpOn3 = GetUIObjectByIndex<Image>(56);
		imgFrontSightPkpOn5 = GetUIObjectByIndex<Image>(57);
		imgFrontSightPkpOn52 = GetUIObjectByIndex<Image>(58);
		transSecKillFeedback = GetUIObjectByIndex<Transform>(59);
		imgSecAutoFireOff = GetUIObjectByIndex<Image>(60);
		imgSecAutoFireOn = GetUIObjectByIndex<Image>(61);
		txtSecAutoFireOn = GetUIObjectByIndex<UITextMeshPro>(62);
		txtSecAutoFireOff = GetUIObjectByIndex<UITextMeshPro>(63);
	}
}
