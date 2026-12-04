using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_MG_AimFire_Pkp : UIMonoBase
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

	public Transform transHpInfo;

	public Image imgSpreadRightArrow;

	public UITextMeshPro txtMode;

	public UITextMeshPro txtModeState;

	public Image imgBullet;

	public Image imgArrow1;

	public Image imgArrow2;

	public Image imgArrow3;

	public UITextMeshPro txtDis;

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
		transHpInfo = GetUIObjectByIndex<Transform>(9);
		imgSpreadRightArrow = GetUIObjectByIndex<Image>(10);
		txtMode = GetUIObjectByIndex<UITextMeshPro>(11);
		txtModeState = GetUIObjectByIndex<UITextMeshPro>(12);
		imgBullet = GetUIObjectByIndex<Image>(13);
		imgArrow1 = GetUIObjectByIndex<Image>(14);
		imgArrow2 = GetUIObjectByIndex<Image>(15);
		imgArrow3 = GetUIObjectByIndex<Image>(16);
		txtDis = GetUIObjectByIndex<UITextMeshPro>(17);
		sliderBullet = GetUIObjectByIndex<Slider>(18);
		imgFillColor = GetUIObjectByIndex<Image>(19);
		goLoadLimit = GetUIObjectByIndex<Transform>(20).gameObject;
		imgProhibit = GetUIObjectByIndex<Image>(21);
		imgReload = GetUIObjectByIndex<Image>(22);
		transHitFeedback = GetUIObjectByIndex<Transform>(23);
		imgHit1 = GetUIObjectByIndex<Image>(24);
		imgHit2 = GetUIObjectByIndex<Image>(25);
		imgHit3 = GetUIObjectByIndex<Image>(26);
		imgHit4 = GetUIObjectByIndex<Image>(27);
		imgDistance = GetUIObjectByIndex<Image>(28);
		txtDistance = GetUIObjectByIndex<UITextMeshPro>(29);
		sliderAmmunitionAlone = GetUIObjectByIndex<Slider>(30);
		sliderAmmunitionContinuity = GetUIObjectByIndex<Slider>(31);
		txtAmmunition = GetUIObjectByIndex<UITextMeshPro>(32);
		imgAmmocount = GetUIObjectByIndex<Image>(33);
	}
}
