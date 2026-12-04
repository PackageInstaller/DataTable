using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_AR_HipFire_Ots14 : UIMonoBase
{
	public Image imgMid;

	public Image imgTop;

	public Image imgBot;

	public Image imgLeft;

	public Image imgRight;

	public Image imgFrame1;

	public Image imgFrame2;

	public Image imgFrame3;

	public Image imgFrame4;

	public Image imgSpreadLeftArrow;

	public Image imgSpreadRightArrow;

	public Slider sliderBullet;

	public Image imgProhibit;

	public Image imgReload;

	public Transform transHitFeedback;

	public Image imgHit1;

	public Image imgHit2;

	public Image imgHit3;

	public Image imgHit4;

	public Image imgDistance;

	public UITextMeshPro txtDistance;

	public Slider sliderAmmunitionAlone;

	public Slider sliderAmmunitionContinuity;

	public UITextMeshPro txtAmmunition;

	public Image imgAmmocount;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgMid = GetUIObjectByIndex<Image>(0);
		imgTop = GetUIObjectByIndex<Image>(1);
		imgBot = GetUIObjectByIndex<Image>(2);
		imgLeft = GetUIObjectByIndex<Image>(3);
		imgRight = GetUIObjectByIndex<Image>(4);
		imgFrame1 = GetUIObjectByIndex<Image>(5);
		imgFrame2 = GetUIObjectByIndex<Image>(6);
		imgFrame3 = GetUIObjectByIndex<Image>(7);
		imgFrame4 = GetUIObjectByIndex<Image>(8);
		imgSpreadLeftArrow = GetUIObjectByIndex<Image>(9);
		imgSpreadRightArrow = GetUIObjectByIndex<Image>(10);
		sliderBullet = GetUIObjectByIndex<Slider>(11);
		imgProhibit = GetUIObjectByIndex<Image>(12);
		imgReload = GetUIObjectByIndex<Image>(13);
		transHitFeedback = GetUIObjectByIndex<Transform>(14);
		imgHit1 = GetUIObjectByIndex<Image>(15);
		imgHit2 = GetUIObjectByIndex<Image>(16);
		imgHit3 = GetUIObjectByIndex<Image>(17);
		imgHit4 = GetUIObjectByIndex<Image>(18);
		imgDistance = GetUIObjectByIndex<Image>(19);
		txtDistance = GetUIObjectByIndex<UITextMeshPro>(20);
		sliderAmmunitionAlone = GetUIObjectByIndex<Slider>(21);
		sliderAmmunitionContinuity = GetUIObjectByIndex<Slider>(22);
		txtAmmunition = GetUIObjectByIndex<UITextMeshPro>(23);
		imgAmmocount = GetUIObjectByIndex<Image>(24);
	}
}
