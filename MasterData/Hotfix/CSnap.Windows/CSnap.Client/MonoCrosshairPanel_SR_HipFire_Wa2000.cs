using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_SR_HipFire_Wa2000 : UIMonoBase
{
	public Image imgMid;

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
		imgSpreadLeftArrow = GetUIObjectByIndex<Image>(1);
		imgSpreadRightArrow = GetUIObjectByIndex<Image>(2);
		sliderBullet = GetUIObjectByIndex<Slider>(3);
		imgProhibit = GetUIObjectByIndex<Image>(4);
		imgReload = GetUIObjectByIndex<Image>(5);
		transHitFeedback = GetUIObjectByIndex<Transform>(6);
		imgHit1 = GetUIObjectByIndex<Image>(7);
		imgHit2 = GetUIObjectByIndex<Image>(8);
		imgHit3 = GetUIObjectByIndex<Image>(9);
		imgHit4 = GetUIObjectByIndex<Image>(10);
		imgDistance = GetUIObjectByIndex<Image>(11);
		txtDistance = GetUIObjectByIndex<UITextMeshPro>(12);
		sliderAmmunitionAlone = GetUIObjectByIndex<Slider>(13);
		sliderAmmunitionContinuity = GetUIObjectByIndex<Slider>(14);
		txtAmmunition = GetUIObjectByIndex<UITextMeshPro>(15);
		imgAmmocount = GetUIObjectByIndex<Image>(16);
	}
}
