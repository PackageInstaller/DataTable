using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_SMG_Total_Mp7_V2 : UIMonoBase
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

	public Image imgSecMid;

	public Transform transSecSpreadParent;

	public Image imgSecSpreadLeft;

	public Image imgSecSpreadRight;

	public Transform transSecAimShapeParent;

	public Image imgSecAimShapeLtop;

	public Image imgSecAimShapeRtop;

	public Transform transAllHitFeedback;

	public Transform transNormalHitFeedback;

	public Transform transHeavyHitFeedback;

	public Transform transOtherHitFeedback;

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
		imgSecMid = GetUIObjectByIndex<Image>(9);
		transSecSpreadParent = GetUIObjectByIndex<Transform>(10);
		imgSecSpreadLeft = GetUIObjectByIndex<Image>(11);
		imgSecSpreadRight = GetUIObjectByIndex<Image>(12);
		transSecAimShapeParent = GetUIObjectByIndex<Transform>(13);
		imgSecAimShapeLtop = GetUIObjectByIndex<Image>(14);
		imgSecAimShapeRtop = GetUIObjectByIndex<Image>(15);
		transAllHitFeedback = GetUIObjectByIndex<Transform>(16);
		transNormalHitFeedback = GetUIObjectByIndex<Transform>(17);
		transHeavyHitFeedback = GetUIObjectByIndex<Transform>(18);
		transOtherHitFeedback = GetUIObjectByIndex<Transform>(19);
		txtSecAmmoNum = GetUIObjectByIndex<UITextMeshPro>(20);
		transTipParent = GetUIObjectByIndex<Transform>(21);
	}
}
