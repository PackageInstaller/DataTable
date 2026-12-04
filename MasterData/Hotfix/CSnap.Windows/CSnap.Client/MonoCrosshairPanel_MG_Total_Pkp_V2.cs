using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_MG_Total_Pkp_V2 : UIMonoBase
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
		imgSecFrontSightPkpProhibitNormal = GetUIObjectByIndex<Image>(12);
		imgSecFrontSightPkpOnSpinUpBarSecond = GetUIObjectByIndex<Image>(13);
		transSecSpreadParent = GetUIObjectByIndex<Transform>(14);
		imgSecSpreadLtop = GetUIObjectByIndex<Image>(15);
		imgSecSpreadRbot = GetUIObjectByIndex<Image>(16);
		imgSecSpreadLbot = GetUIObjectByIndex<Image>(17);
		imgSecSpreadRtop = GetUIObjectByIndex<Image>(18);
		transSecAimShapeParent = GetUIObjectByIndex<Transform>(19);
		imgSecAimShapeTop = GetUIObjectByIndex<Image>(20);
		imgSecAimShapeBot = GetUIObjectByIndex<Image>(21);
		imgSecAimShapeLeft = GetUIObjectByIndex<Image>(22);
		imgSecAimShapeRight = GetUIObjectByIndex<Image>(23);
		transAllHitFeedback = GetUIObjectByIndex<Transform>(24);
		transNormalHitFeedback = GetUIObjectByIndex<Transform>(25);
		transHeavyHitFeedback = GetUIObjectByIndex<Transform>(26);
		transOtherHitFeedback = GetUIObjectByIndex<Transform>(27);
		transTipParent = GetUIObjectByIndex<Transform>(28);
	}
}
