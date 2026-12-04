using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_SG_HipFire_Spas12 : UIMonoBase
{
	public Image imgMid;

	public Image imgTop;

	public Image imgBot;

	public Image imgLeft;

	public Image imgRight;

	public Image imgSpreadLeftArrow;

	public Image imgSpreadRightArrow;

	public Transform contentBullet;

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
		imgSpreadLeftArrow = GetUIObjectByIndex<Image>(5);
		imgSpreadRightArrow = GetUIObjectByIndex<Image>(6);
		contentBullet = GetUIObjectByIndex<Transform>(7);
		imgProhibit = GetUIObjectByIndex<Image>(8);
		imgReload = GetUIObjectByIndex<Image>(9);
		transHitFeedback = GetUIObjectByIndex<Transform>(10);
		imgHit1 = GetUIObjectByIndex<Image>(11);
		imgHit2 = GetUIObjectByIndex<Image>(12);
		imgHit3 = GetUIObjectByIndex<Image>(13);
		imgHit4 = GetUIObjectByIndex<Image>(14);
		imgDistance = GetUIObjectByIndex<Image>(15);
		txtDistance = GetUIObjectByIndex<UITextMeshPro>(16);
		sliderAmmunitionAlone = GetUIObjectByIndex<Slider>(17);
		sliderAmmunitionContinuity = GetUIObjectByIndex<Slider>(18);
		txtAmmunition = GetUIObjectByIndex<UITextMeshPro>(19);
		imgAmmocount = GetUIObjectByIndex<Image>(20);
	}
}
