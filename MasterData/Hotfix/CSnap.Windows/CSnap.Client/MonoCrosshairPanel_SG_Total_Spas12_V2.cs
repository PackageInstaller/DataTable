using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_SG_Total_Spas12_V2 : UIMonoBase
{
	public Image imgMid;

	public Transform transSpreadParent;

	public Image imgSpreadTop;

	public Image imgSpreadBot;

	public Image imgSpreadLeft;

	public Image imgSpreadRight;

	public Transform transAimShapeParent;

	public Image imgAimShapeTop;

	public Image imgAimShapeDown;

	public Image imgAimShapeLeft;

	public Image imgAimShapeRight;

	public Slider sliderBullet;

	public Transform contentBullet;

	public Image imgSecMid;

	public Transform transSecSpreadParent;

	public Image imgSecSpreadTop;

	public Image imgSecSpreadBot;

	public Image imgSecSpreadLeft;

	public Image imgSecSpreadRight;

	public Transform transSecAimShapeParent;

	public Image imgSecAimShapeTop;

	public Image imgSecAimShapeTopdown;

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
		imgMid = GetUIObjectByIndex<Image>(0);
		transSpreadParent = GetUIObjectByIndex<Transform>(1);
		imgSpreadTop = GetUIObjectByIndex<Image>(2);
		imgSpreadBot = GetUIObjectByIndex<Image>(3);
		imgSpreadLeft = GetUIObjectByIndex<Image>(4);
		imgSpreadRight = GetUIObjectByIndex<Image>(5);
		transAimShapeParent = GetUIObjectByIndex<Transform>(6);
		imgAimShapeTop = GetUIObjectByIndex<Image>(7);
		imgAimShapeDown = GetUIObjectByIndex<Image>(8);
		imgAimShapeLeft = GetUIObjectByIndex<Image>(9);
		imgAimShapeRight = GetUIObjectByIndex<Image>(10);
		sliderBullet = GetUIObjectByIndex<Slider>(11);
		contentBullet = GetUIObjectByIndex<Transform>(12);
		imgSecMid = GetUIObjectByIndex<Image>(13);
		transSecSpreadParent = GetUIObjectByIndex<Transform>(14);
		imgSecSpreadTop = GetUIObjectByIndex<Image>(15);
		imgSecSpreadBot = GetUIObjectByIndex<Image>(16);
		imgSecSpreadLeft = GetUIObjectByIndex<Image>(17);
		imgSecSpreadRight = GetUIObjectByIndex<Image>(18);
		transSecAimShapeParent = GetUIObjectByIndex<Transform>(19);
		imgSecAimShapeTop = GetUIObjectByIndex<Image>(20);
		imgSecAimShapeTopdown = GetUIObjectByIndex<Image>(21);
		imgSecAimShapeLeft = GetUIObjectByIndex<Image>(22);
		imgSecAimShapeRight = GetUIObjectByIndex<Image>(23);
		transAllHitFeedback = GetUIObjectByIndex<Transform>(24);
		transNormalHitFeedback = GetUIObjectByIndex<Transform>(25);
		transHeavyHitFeedback = GetUIObjectByIndex<Transform>(26);
		transOtherHitFeedback = GetUIObjectByIndex<Transform>(27);
		txtSecAmmoNum = GetUIObjectByIndex<UITextMeshPro>(28);
		transTipParent = GetUIObjectByIndex<Transform>(29);
	}
}
