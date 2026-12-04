using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_SG_Total_Spas12 : UIMonoBase
{
	public Transform transSpreadParent;

	public Image imgFrontSightSpas12Off1;

	public Image imgFrontSightSpas12Off12;

	public Image imgFrontSightSpas12Off13;

	public Image imgFrontSightSpas12Off14;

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

	public Transform transMidReloadParent;

	public Image imgFrontSightSpas12Off2;

	public Image imgFrontSightSpas12Off22;

	public Image imgFrontSightSpas12Off5;

	public Image imgFrontSightSpas12Off52;

	public Image imgComFrontSightLine8;

	public Image imgComFrontSightLine82;

	public Image imgFrontSightSpas12Off3;

	public Image imgFrontSightSpas12Off4;

	public Transform contentBullet;

	public Transform transKillFeedback;

	public Transform transSecPlayerHudItem2D;

	public Transform transSecSpreadParent;

	public Image imgFrontSightSpas12On1;

	public Image imgFrontSightSpas12On12;

	public Image imgFrontSightSpas12On13;

	public Image imgFrontSightSpas12On14;

	public Image imgFrontSightSpas12On2;

	public Image imgComFrontSight1;

	public Image imgFrontSightSpas12On5;

	public Image imgFrontSightSpas12On4;

	public Image imgFrontSightSpas12On42;

	public Image imgFrontSightSpas12On6;

	public Image imgFrontSightSpas12On62;

	public Image imgFrontSightSpas12On7;

	public Image imgFrontSightSpas12On8;

	public Image imgFrontSightSpas12On82;

	public Image imgFrontSightSpas12On3;

	public Image imgFrontSightSpas12On32;

	public Image imgFrontSightSpas12On33;

	public Image imgFrontSightSpas12On34;

	public Image imgComFrontSightLine6;

	public Image imgComFrontSightLine62;

	public Image imgComFrontSightLine63;

	public Image imgComFrontSightLine64;

	public Image imgSecAutoFireOff;

	public Image imgSecAutoFireOn;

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

	public Image imgComFrontSightDec;

	public Slider sliderSecDistanceSlider;

	public Image imgSecDistanceArrow1;

	public Image imgSecDistanceBlock;

	public Transform transSecKillFeedback;

	public Transform transSecMidReloadParent;

	public UITextMeshPro txtSecAmmoNum;

	public UITextMeshPro txtSecAutoFireOn;

	public UITextMeshPro txtSecAutoFireOff;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transSpreadParent = GetUIObjectByIndex<Transform>(0);
		imgFrontSightSpas12Off1 = GetUIObjectByIndex<Image>(1);
		imgFrontSightSpas12Off12 = GetUIObjectByIndex<Image>(2);
		imgFrontSightSpas12Off13 = GetUIObjectByIndex<Image>(3);
		imgFrontSightSpas12Off14 = GetUIObjectByIndex<Image>(4);
		transHitFeedback = GetUIObjectByIndex<Transform>(5);
		imgHitfeedbackLeftbot = GetUIObjectByIndex<Image>(6);
		imgHitfeedbackLefttop = GetUIObjectByIndex<Image>(7);
		imgHitfeedbackRightbot = GetUIObjectByIndex<Image>(8);
		imgHitfeedbackRighttop = GetUIObjectByIndex<Image>(9);
		transWeaknessFeedback = GetUIObjectByIndex<Transform>(10);
		imgWeaknessfeedbackLeftbotNormal = GetUIObjectByIndex<Image>(11);
		imgWeaknessfeedbackLefttopNormal = GetUIObjectByIndex<Image>(12);
		imgWeaknessfeedbackRightbotNormal = GetUIObjectByIndex<Image>(13);
		imgWeaknessfeedbackRighttopNormal = GetUIObjectByIndex<Image>(14);
		transMidReloadParent = GetUIObjectByIndex<Transform>(15);
		imgFrontSightSpas12Off2 = GetUIObjectByIndex<Image>(16);
		imgFrontSightSpas12Off22 = GetUIObjectByIndex<Image>(17);
		imgFrontSightSpas12Off5 = GetUIObjectByIndex<Image>(18);
		imgFrontSightSpas12Off52 = GetUIObjectByIndex<Image>(19);
		imgComFrontSightLine8 = GetUIObjectByIndex<Image>(20);
		imgComFrontSightLine82 = GetUIObjectByIndex<Image>(21);
		imgFrontSightSpas12Off3 = GetUIObjectByIndex<Image>(22);
		imgFrontSightSpas12Off4 = GetUIObjectByIndex<Image>(23);
		contentBullet = GetUIObjectByIndex<Transform>(24);
		transKillFeedback = GetUIObjectByIndex<Transform>(25);
		transSecPlayerHudItem2D = GetUIObjectByIndex<Transform>(26);
		transSecSpreadParent = GetUIObjectByIndex<Transform>(34);
		imgFrontSightSpas12On1 = GetUIObjectByIndex<Image>(35);
		imgFrontSightSpas12On12 = GetUIObjectByIndex<Image>(36);
		imgFrontSightSpas12On13 = GetUIObjectByIndex<Image>(37);
		imgFrontSightSpas12On14 = GetUIObjectByIndex<Image>(38);
		imgFrontSightSpas12On2 = GetUIObjectByIndex<Image>(39);
		imgComFrontSight1 = GetUIObjectByIndex<Image>(40);
		imgFrontSightSpas12On5 = GetUIObjectByIndex<Image>(41);
		imgFrontSightSpas12On4 = GetUIObjectByIndex<Image>(42);
		imgFrontSightSpas12On42 = GetUIObjectByIndex<Image>(43);
		imgFrontSightSpas12On6 = GetUIObjectByIndex<Image>(44);
		imgFrontSightSpas12On62 = GetUIObjectByIndex<Image>(45);
		imgFrontSightSpas12On7 = GetUIObjectByIndex<Image>(46);
		imgFrontSightSpas12On8 = GetUIObjectByIndex<Image>(47);
		imgFrontSightSpas12On82 = GetUIObjectByIndex<Image>(48);
		imgFrontSightSpas12On3 = GetUIObjectByIndex<Image>(49);
		imgFrontSightSpas12On32 = GetUIObjectByIndex<Image>(50);
		imgFrontSightSpas12On33 = GetUIObjectByIndex<Image>(51);
		imgFrontSightSpas12On34 = GetUIObjectByIndex<Image>(52);
		imgComFrontSightLine6 = GetUIObjectByIndex<Image>(53);
		imgComFrontSightLine62 = GetUIObjectByIndex<Image>(54);
		imgComFrontSightLine63 = GetUIObjectByIndex<Image>(55);
		imgComFrontSightLine64 = GetUIObjectByIndex<Image>(56);
		imgSecAutoFireOff = GetUIObjectByIndex<Image>(57);
		imgSecAutoFireOn = GetUIObjectByIndex<Image>(58);
		transSecHitFeedback = GetUIObjectByIndex<Transform>(59);
		imgSecHitfeedbackLeftbot = GetUIObjectByIndex<Image>(60);
		imgSecHitfeedbackLefttop = GetUIObjectByIndex<Image>(61);
		imgSecHitfeedbackRightbot = GetUIObjectByIndex<Image>(62);
		imgSecHitfeedbackRighttop = GetUIObjectByIndex<Image>(63);
		transSecWeaknessFeedback = GetUIObjectByIndex<Transform>(64);
		imgWeaknessfeedbackLeftbotSec = GetUIObjectByIndex<Image>(65);
		imgWeaknessfeedbackLefttopSec = GetUIObjectByIndex<Image>(66);
		imgWeaknessfeedbackRightbotSec = GetUIObjectByIndex<Image>(67);
		imgWeaknessfeedbackRighttopSec = GetUIObjectByIndex<Image>(68);
		imgComFrontSightDec = GetUIObjectByIndex<Image>(69);
		sliderSecDistanceSlider = GetUIObjectByIndex<Slider>(70);
		imgSecDistanceArrow1 = GetUIObjectByIndex<Image>(71);
		imgSecDistanceBlock = GetUIObjectByIndex<Image>(72);
		transSecKillFeedback = GetUIObjectByIndex<Transform>(73);
		transSecMidReloadParent = GetUIObjectByIndex<Transform>(74);
		txtSecAmmoNum = GetUIObjectByIndex<UITextMeshPro>(75);
		txtSecAutoFireOn = GetUIObjectByIndex<UITextMeshPro>(76);
		txtSecAutoFireOff = GetUIObjectByIndex<UITextMeshPro>(77);
	}
}
