using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_HG_Total_M1895_V2 : UIMonoBase
{
	public Image imgMid;

	public Transform transSpreadParent;

	public Image imgSpreadLeft;

	public Image imgSpreadRight;

	public Transform transAimShapeParent;

	public Image imgAimShape;

	public Transform contentBullet;

	public Image imgSecMid;

	public Transform transSecSpreadParent;

	public Image imgSecSpreadLeft;

	public Image imgSecSpreadRight;

	public Transform transSecAimShapeParent;

	public Image imgSecAimShapeLtop;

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
		imgAimShape = GetUIObjectByIndex<Image>(5);
		contentBullet = GetUIObjectByIndex<Transform>(6);
		imgSecMid = GetUIObjectByIndex<Image>(7);
		transSecSpreadParent = GetUIObjectByIndex<Transform>(8);
		imgSecSpreadLeft = GetUIObjectByIndex<Image>(9);
		imgSecSpreadRight = GetUIObjectByIndex<Image>(10);
		transSecAimShapeParent = GetUIObjectByIndex<Transform>(11);
		imgSecAimShapeLtop = GetUIObjectByIndex<Image>(12);
		transAllHitFeedback = GetUIObjectByIndex<Transform>(13);
		transNormalHitFeedback = GetUIObjectByIndex<Transform>(14);
		transHeavyHitFeedback = GetUIObjectByIndex<Transform>(15);
		transOtherHitFeedback = GetUIObjectByIndex<Transform>(16);
		txtSecAmmoNum = GetUIObjectByIndex<UITextMeshPro>(17);
		transTipParent = GetUIObjectByIndex<Transform>(18);
	}
}
