using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_AR_Total_M1895_V2 : UIMonoBase
{
	public Image imgMid;

	public Transform transSpreadParent;

	public Image imgSpreadLeft;

	public Image imgSpreadRight;

	public Transform transAimShapeParent;

	public Image imgAimShape;

	public Transform transBullet;

	public Image imgBulletFill;

	public Image imgSecMid;

	public Transform transSecSpreadParent;

	public Image imgSecSpreadLeft;

	public Image imgSecSpreadRight;

	public Transform transSecAimShapeParent;

	public Image imgSecAimShapeLtop;

	public UITextMeshPro txtSecAmmoNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgMid = GetUIObjectByIndex<Image>(0);
		transSpreadParent = GetUIObjectByIndex<Transform>(1);
		imgSpreadLeft = GetUIObjectByIndex<Image>(2);
		imgSpreadRight = GetUIObjectByIndex<Image>(3);
		transAimShapeParent = GetUIObjectByIndex<Transform>(4);
		imgAimShape = GetUIObjectByIndex<Image>(5);
		transBullet = GetUIObjectByIndex<Transform>(6);
		imgBulletFill = GetUIObjectByIndex<Image>(7);
		imgSecMid = GetUIObjectByIndex<Image>(8);
		transSecSpreadParent = GetUIObjectByIndex<Transform>(9);
		imgSecSpreadLeft = GetUIObjectByIndex<Image>(10);
		imgSecSpreadRight = GetUIObjectByIndex<Image>(11);
		transSecAimShapeParent = GetUIObjectByIndex<Transform>(12);
		imgSecAimShapeLtop = GetUIObjectByIndex<Image>(13);
		txtSecAmmoNum = GetUIObjectByIndex<UITextMeshPro>(14);
	}
}
