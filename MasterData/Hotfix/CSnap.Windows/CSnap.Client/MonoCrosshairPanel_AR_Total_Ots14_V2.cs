using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_AR_Total_Ots14_V2 : UIMonoBase
{
	public Image imgMid;

	public Transform transSpreadParent;

	public Image imgSpreadTop;

	public Image imgSpreadBot;

	public Image imgSpreadLeft;

	public Image imgSpreadRight;

	public Transform transAimShapeParent;

	public Image imgAimShapeLtop;

	public Image imgAimShapeRtop;

	public Image imgAimShapeLbottom;

	public Image imgAimShapeRbottom;

	public Transform transBullet;

	public Image imgBulletFill;

	public Image imgSecMid;

	public Transform transSecSpreadParent;

	public Image imgSecSpreadTop;

	public Image imgSecSpreadBot;

	public Image imgSecSpreadLeft;

	public Image imgSecSpreadRight;

	public Transform transSecAimShapeParent;

	public Image imgSecAimShapeLtop;

	public Image imgSecAimShapeRtop;

	public Image imgSecAimShapeLbottom;

	public Image imgSecAimShapeRbottom;

	public Transform transAllHitFeedback;

	public Transform transNormalHitFeedback;

	public Transform transHeavyHitFeedback;

	public Transform transOtherHitFeedback;

	public Transform transTipParent;

	public UITextMeshPro txtSecAmmoNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgMid = GetUIObjectByIndex<Image>(0);
		transSpreadParent = GetUIObjectByIndex<Transform>(1);
		imgSpreadTop = GetUIObjectByIndex<Image>(2);
		imgSpreadBot = GetUIObjectByIndex<Image>(3);
		imgSpreadLeft = GetUIObjectByIndex<Image>(4);
		imgSpreadRight = GetUIObjectByIndex<Image>(5);
		transAimShapeParent = GetUIObjectByIndex<Transform>(6);
		imgAimShapeLtop = GetUIObjectByIndex<Image>(7);
		imgAimShapeRtop = GetUIObjectByIndex<Image>(8);
		imgAimShapeLbottom = GetUIObjectByIndex<Image>(9);
		imgAimShapeRbottom = GetUIObjectByIndex<Image>(10);
		transBullet = GetUIObjectByIndex<Transform>(11);
		imgBulletFill = GetUIObjectByIndex<Image>(12);
		imgSecMid = GetUIObjectByIndex<Image>(13);
		transSecSpreadParent = GetUIObjectByIndex<Transform>(14);
		imgSecSpreadTop = GetUIObjectByIndex<Image>(15);
		imgSecSpreadBot = GetUIObjectByIndex<Image>(16);
		imgSecSpreadLeft = GetUIObjectByIndex<Image>(17);
		imgSecSpreadRight = GetUIObjectByIndex<Image>(18);
		transSecAimShapeParent = GetUIObjectByIndex<Transform>(19);
		imgSecAimShapeLtop = GetUIObjectByIndex<Image>(20);
		imgSecAimShapeRtop = GetUIObjectByIndex<Image>(21);
		imgSecAimShapeLbottom = GetUIObjectByIndex<Image>(22);
		imgSecAimShapeRbottom = GetUIObjectByIndex<Image>(23);
		transAllHitFeedback = GetUIObjectByIndex<Transform>(24);
		transNormalHitFeedback = GetUIObjectByIndex<Transform>(25);
		transHeavyHitFeedback = GetUIObjectByIndex<Transform>(26);
		transOtherHitFeedback = GetUIObjectByIndex<Transform>(27);
		transTipParent = GetUIObjectByIndex<Transform>(28);
		txtSecAmmoNum = GetUIObjectByIndex<UITextMeshPro>(29);
	}
}
