using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_SMG_HipFire_Mp7 : UIMonoBase
{
	public Image imgMid;

	public Image imgLeft;

	public Image imgRight;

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
		imgLeft = GetUIObjectByIndex<Image>(1);
		imgRight = GetUIObjectByIndex<Image>(2);
		imgSpreadLeftArrow = GetUIObjectByIndex<Image>(3);
		imgSpreadRightArrow = GetUIObjectByIndex<Image>(4);
		sliderBullet = GetUIObjectByIndex<Slider>(5);
		imgProhibit = GetUIObjectByIndex<Image>(6);
		imgReload = GetUIObjectByIndex<Image>(7);
		transHitFeedback = GetUIObjectByIndex<Transform>(8);
		imgHit1 = GetUIObjectByIndex<Image>(9);
		imgHit2 = GetUIObjectByIndex<Image>(10);
		imgHit3 = GetUIObjectByIndex<Image>(11);
		imgHit4 = GetUIObjectByIndex<Image>(12);
		imgDistance = GetUIObjectByIndex<Image>(13);
		txtDistance = GetUIObjectByIndex<UITextMeshPro>(14);
		sliderAmmunitionAlone = GetUIObjectByIndex<Slider>(15);
		sliderAmmunitionContinuity = GetUIObjectByIndex<Slider>(16);
		txtAmmunition = GetUIObjectByIndex<UITextMeshPro>(17);
		imgAmmocount = GetUIObjectByIndex<Image>(18);
	}
}
