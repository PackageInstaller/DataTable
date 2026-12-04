using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_SMG_Total_Ump9_V2 : UIMonoBase
{
	public Image imgMid;

	public Transform transSpreadParent;

	public Image imgSpreadLeft;

	public Image imgSpreadRight;

	public Transform transAimShapeParent;

	public Image imgAimShapeLtop;

	public Image imgAimShapeRtop;

	public Transform transBullet;

	public Image imgBulletFill;

	public Transform transLeftT;

	public Transform transRightT;

	public Transform transEnergyParentfill;

	public Transform transEnergyFill;

	public Image imgSecMid;

	public Transform transSecSpreadParent;

	public Image imgSecSpreadLeft;

	public Image imgSecSpreadRight;

	public Transform transSecAimShapeParent;

	public Image imgSecAimShapeLtop;

	public Image imgSecAimShapeRtop;

	public Transform transSecBullet;

	public Image imgSecBulletFill;

	public Transform transSecLeftT;

	public Transform transSecRightT;

	public Transform transSecEnergyParentfill;

	public Transform transSecEnergyFill;

	public Transform transAllHitFeedback;

	public Transform transNormalHitFeedback;

	public Transform transHeavyHitFeedback;

	public Transform transOtherHitFeedback;

	public Image imgComEnergyFg;

	public UITextMeshPro txtSecAmmoNum;

	public Transform transTipParent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgMid = GetUIObjectByIndex<Image>(0);
		transSpreadParent = GetUIObjectByIndex<Transform>(1);
		imgSpreadLeft = GetUIObjectByIndex<Image>(2);
		imgSpreadRight = GetUIObjectByIndex<Image>(3);
		transAimShapeParent = GetUIObjectByIndex<Transform>(4);
		imgAimShapeLtop = GetUIObjectByIndex<Image>(5);
		imgAimShapeRtop = GetUIObjectByIndex<Image>(6);
		transBullet = GetUIObjectByIndex<Transform>(7);
		imgBulletFill = GetUIObjectByIndex<Image>(8);
		transLeftT = GetUIObjectByIndex<Transform>(9);
		transRightT = GetUIObjectByIndex<Transform>(10);
		transEnergyParentfill = GetUIObjectByIndex<Transform>(11);
		transEnergyFill = GetUIObjectByIndex<Transform>(12);
		imgSecMid = GetUIObjectByIndex<Image>(13);
		transSecSpreadParent = GetUIObjectByIndex<Transform>(14);
		imgSecSpreadLeft = GetUIObjectByIndex<Image>(15);
		imgSecSpreadRight = GetUIObjectByIndex<Image>(16);
		transSecAimShapeParent = GetUIObjectByIndex<Transform>(17);
		imgSecAimShapeLtop = GetUIObjectByIndex<Image>(18);
		imgSecAimShapeRtop = GetUIObjectByIndex<Image>(19);
		transSecBullet = GetUIObjectByIndex<Transform>(20);
		imgSecBulletFill = GetUIObjectByIndex<Image>(21);
		transSecLeftT = GetUIObjectByIndex<Transform>(22);
		transSecRightT = GetUIObjectByIndex<Transform>(23);
		transSecEnergyParentfill = GetUIObjectByIndex<Transform>(24);
		transSecEnergyFill = GetUIObjectByIndex<Transform>(25);
		transAllHitFeedback = GetUIObjectByIndex<Transform>(26);
		transNormalHitFeedback = GetUIObjectByIndex<Transform>(27);
		transHeavyHitFeedback = GetUIObjectByIndex<Transform>(28);
		transOtherHitFeedback = GetUIObjectByIndex<Transform>(29);
		imgComEnergyFg = GetUIObjectByIndex<Image>(30);
		txtSecAmmoNum = GetUIObjectByIndex<UITextMeshPro>(31);
		transTipParent = GetUIObjectByIndex<Transform>(32);
	}
}
