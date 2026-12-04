using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_P_Total_M1895 : UIMonoBase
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

	public UIList listBullet;

	public Transform transMidReloadParent;

	public Transform transKillFeedback;

	public Image imgSecMid;

	public Transform transSecSpreadParent;

	public Transform imgSecSpreadLeft;

	public Transform imgSecSpreadTop;

	public Transform imgSecSpreadRight;

	public Transform imgSecSpreadBot;

	public Transform transSecHitFeedback;

	public Image imgSecHitfeedbackLeftbot;

	public Image imgSecHitfeedbackLefttop;

	public Image imgSecHitfeedbackRightbot;

	public Image imgSecHitfeedbackRighttop;

	public Transform transSecWeaknessFeedback;

	public Transform transSecMidReloadParent;

	public Slider sliderSecDistanceSlider;

	public Image imgSecDistanceArrow1;

	public Image imgSecDistanceBlock;

	public UITextMeshPro txtSecAmmoNum;

	public UITextMeshPro txtSecAutoFireOn;

	public UITextMeshPro txtSecAutoFireOff;

	public Transform imgSecAutoFireOff;

	public Transform imgSecAutoFireOn;

	public Transform transSecPlayerHudItem2D;

	public Transform transSecKillFeedback;

	public Transform tranLockPanel;

	public Transform tranLockItem;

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
		listBullet = GetUIObjectByIndex<UIList>(17);
		transMidReloadParent = GetUIObjectByIndex<Transform>(18);
		transKillFeedback = GetUIObjectByIndex<Transform>(19);
		imgSecMid = GetUIObjectByIndex<Image>(20);
		transSecSpreadParent = GetUIObjectByIndex<Transform>(21);
		imgSecSpreadLeft = GetUIObjectByIndex<Transform>(22);
		imgSecSpreadTop = GetUIObjectByIndex<Transform>(23);
		imgSecSpreadRight = GetUIObjectByIndex<Transform>(24);
		imgSecSpreadBot = GetUIObjectByIndex<Transform>(25);
		transSecHitFeedback = GetUIObjectByIndex<Transform>(26);
		imgSecHitfeedbackLeftbot = GetUIObjectByIndex<Image>(27);
		imgSecHitfeedbackLefttop = GetUIObjectByIndex<Image>(28);
		imgSecHitfeedbackRightbot = GetUIObjectByIndex<Image>(29);
		imgSecHitfeedbackRighttop = GetUIObjectByIndex<Image>(30);
		transSecWeaknessFeedback = GetUIObjectByIndex<Transform>(31);
		transSecMidReloadParent = GetUIObjectByIndex<Transform>(32);
		sliderSecDistanceSlider = GetUIObjectByIndex<Slider>(33);
		imgSecDistanceArrow1 = GetUIObjectByIndex<Image>(34);
		imgSecDistanceBlock = GetUIObjectByIndex<Image>(35);
		txtSecAmmoNum = GetUIObjectByIndex<UITextMeshPro>(36);
		txtSecAutoFireOn = GetUIObjectByIndex<UITextMeshPro>(37);
		txtSecAutoFireOff = GetUIObjectByIndex<UITextMeshPro>(38);
		imgSecAutoFireOff = GetUIObjectByIndex<Transform>(39);
		imgSecAutoFireOn = GetUIObjectByIndex<Transform>(40);
		transSecPlayerHudItem2D = GetUIObjectByIndex<Transform>(41);
		transSecKillFeedback = GetUIObjectByIndex<Transform>(49);
		tranLockPanel = GetUIObjectByIndex<Transform>(50);
		tranLockItem = GetUIObjectByIndex<Transform>(51);
	}
}
