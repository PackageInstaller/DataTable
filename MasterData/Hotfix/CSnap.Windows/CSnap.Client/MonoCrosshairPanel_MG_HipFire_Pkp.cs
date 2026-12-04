using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_MG_HipFire_Pkp : UIMonoBase
{
	public GameObject goGrpMain;

	public Image imgMid;

	public Image imgTop;

	public Image imgBot;

	public Image imgLeft;

	public Image imgRight;

	public Image imgFrame1;

	public Image imgFrame2;

	public Image imgSpreadLeftArrow;

	public Image imgSpreadRightArrow;

	public Slider sliderBullet;

	public Image imgFillColor;

	public GameObject goLoadLimit;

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
		goGrpMain = GetUIObjectByIndex<Transform>(0).gameObject;
		imgMid = GetUIObjectByIndex<Image>(1);
		imgTop = GetUIObjectByIndex<Image>(2);
		imgBot = GetUIObjectByIndex<Image>(3);
		imgLeft = GetUIObjectByIndex<Image>(4);
		imgRight = GetUIObjectByIndex<Image>(5);
		imgFrame1 = GetUIObjectByIndex<Image>(6);
		imgFrame2 = GetUIObjectByIndex<Image>(7);
		imgSpreadLeftArrow = GetUIObjectByIndex<Image>(8);
		imgSpreadRightArrow = GetUIObjectByIndex<Image>(9);
		sliderBullet = GetUIObjectByIndex<Slider>(10);
		imgFillColor = GetUIObjectByIndex<Image>(11);
		goLoadLimit = GetUIObjectByIndex<Transform>(12).gameObject;
		imgProhibit = GetUIObjectByIndex<Image>(13);
		imgReload = GetUIObjectByIndex<Image>(14);
		transHitFeedback = GetUIObjectByIndex<Transform>(15);
		imgHit1 = GetUIObjectByIndex<Image>(16);
		imgHit2 = GetUIObjectByIndex<Image>(17);
		imgHit3 = GetUIObjectByIndex<Image>(18);
		imgHit4 = GetUIObjectByIndex<Image>(19);
		imgDistance = GetUIObjectByIndex<Image>(20);
		txtDistance = GetUIObjectByIndex<UITextMeshPro>(21);
		sliderAmmunitionAlone = GetUIObjectByIndex<Slider>(22);
		sliderAmmunitionContinuity = GetUIObjectByIndex<Slider>(23);
		txtAmmunition = GetUIObjectByIndex<UITextMeshPro>(24);
		imgAmmocount = GetUIObjectByIndex<Image>(25);
	}
}
