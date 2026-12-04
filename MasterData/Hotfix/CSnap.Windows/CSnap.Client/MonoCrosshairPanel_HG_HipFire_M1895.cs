using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_HG_HipFire_M1895 : UIMonoBase
{
	public Image imgMid;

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
		sliderBullet = GetUIObjectByIndex<Slider>(1);
		imgProhibit = GetUIObjectByIndex<Image>(2);
		imgReload = GetUIObjectByIndex<Image>(3);
		transHitFeedback = GetUIObjectByIndex<Transform>(4);
		imgHit1 = GetUIObjectByIndex<Image>(5);
		imgHit2 = GetUIObjectByIndex<Image>(6);
		imgHit3 = GetUIObjectByIndex<Image>(7);
		imgHit4 = GetUIObjectByIndex<Image>(8);
		imgDistance = GetUIObjectByIndex<Image>(9);
		txtDistance = GetUIObjectByIndex<UITextMeshPro>(10);
		sliderAmmunitionAlone = GetUIObjectByIndex<Slider>(11);
		sliderAmmunitionContinuity = GetUIObjectByIndex<Slider>(12);
		txtAmmunition = GetUIObjectByIndex<UITextMeshPro>(13);
		imgAmmocount = GetUIObjectByIndex<Image>(14);
	}
}
