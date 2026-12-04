using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_MG_Total_Mg4_V2 : UIMonoBase
{
	public Image imgFrontSightPkpProhibitNormal;

	public Image imgFrontSightPkpOnSpinUpBarNormal;

	public Transform transSpreadParent;

	public Image imgSpreadLtop;

	public Image imgSpreadRbot;

	public Image imgSpreadLbot;

	public Image imgSpreadRtop;

	public Transform transAimShapeParent;

	public Image imgAimShapeTop;

	public Image imgAimShapeBot;

	public Image imgAimShapeLeft;

	public Image imgAimShapeRight;

	public Transform transBullet;

	public Image imgBulletFill;

	public Image imgSecFrontSightPkpProhibitNormal;

	public Image imgSecFrontSightPkpOnSpinUpBarSecond;

	public Transform transSecSpreadParent;

	public Image imgSecSpreadLtop;

	public Image imgSecSpreadRbot;

	public Image imgSecSpreadLbot;

	public Image imgSecSpreadRtop;

	public Transform transSecAimShapeParent;

	public Image imgSecAimShapeTop;

	public Image imgSecAimShapeBot;

	public Image imgSecAimShapeLeft;

	public Image imgSecAimShapeRight;

	public Transform transAllHitFeedback;

	public Transform transNormalHitFeedback;

	public Transform transHeavyHitFeedback;

	public Transform transOtherHitFeedback;

	public UITextMeshPro txtSecAmmoNum;

	public Transform transTipParent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgFrontSightPkpProhibitNormal = GetUIObjectByIndex<Image>(0);
		imgFrontSightPkpOnSpinUpBarNormal = GetUIObjectByIndex<Image>(1);
		transSpreadParent = GetUIObjectByIndex<Transform>(2);
		imgSpreadLtop = GetUIObjectByIndex<Image>(3);
		imgSpreadRbot = GetUIObjectByIndex<Image>(4);
		imgSpreadLbot = GetUIObjectByIndex<Image>(5);
		imgSpreadRtop = GetUIObjectByIndex<Image>(6);
		transAimShapeParent = GetUIObjectByIndex<Transform>(7);
		imgAimShapeTop = GetUIObjectByIndex<Image>(8);
		imgAimShapeBot = GetUIObjectByIndex<Image>(9);
		imgAimShapeLeft = GetUIObjectByIndex<Image>(10);
		imgAimShapeRight = GetUIObjectByIndex<Image>(11);
		transBullet = GetUIObjectByIndex<Transform>(12);
		imgBulletFill = GetUIObjectByIndex<Image>(13);
		imgSecFrontSightPkpProhibitNormal = GetUIObjectByIndex<Image>(14);
		imgSecFrontSightPkpOnSpinUpBarSecond = GetUIObjectByIndex<Image>(15);
		transSecSpreadParent = GetUIObjectByIndex<Transform>(16);
		imgSecSpreadLtop = GetUIObjectByIndex<Image>(17);
		imgSecSpreadRbot = GetUIObjectByIndex<Image>(18);
		imgSecSpreadLbot = GetUIObjectByIndex<Image>(19);
		imgSecSpreadRtop = GetUIObjectByIndex<Image>(20);
		transSecAimShapeParent = GetUIObjectByIndex<Transform>(21);
		imgSecAimShapeTop = GetUIObjectByIndex<Image>(22);
		imgSecAimShapeBot = GetUIObjectByIndex<Image>(23);
		imgSecAimShapeLeft = GetUIObjectByIndex<Image>(24);
		imgSecAimShapeRight = GetUIObjectByIndex<Image>(25);
		transAllHitFeedback = GetUIObjectByIndex<Transform>(26);
		transNormalHitFeedback = GetUIObjectByIndex<Transform>(27);
		transHeavyHitFeedback = GetUIObjectByIndex<Transform>(28);
		transOtherHitFeedback = GetUIObjectByIndex<Transform>(29);
		txtSecAmmoNum = GetUIObjectByIndex<UITextMeshPro>(30);
		transTipParent = GetUIObjectByIndex<Transform>(31);
	}
}
