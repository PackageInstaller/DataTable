using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_HG_AimFire_M1895 : UIMonoBase
{
	public Image imgMid;

	public Image imgLeft;

	public Image imgRight;

	public Image imgSpreadLeftArrow;

	public Transform transHpInfo;

	public Image imgSpreadRightArrow;

	public UITextMeshPro txtMode;

	public UITextMeshPro txtModeState;

	public UITextMeshPro txtNum;

	public Image imgArrow1;

	public Image imgArrow2;

	public Image imgArrow3;

	public UITextMeshPro txtDis;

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
		transHpInfo = GetUIObjectByIndex<Transform>(4);
		imgSpreadRightArrow = GetUIObjectByIndex<Image>(5);
		txtMode = GetUIObjectByIndex<UITextMeshPro>(6);
		txtModeState = GetUIObjectByIndex<UITextMeshPro>(7);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(8);
		imgArrow1 = GetUIObjectByIndex<Image>(9);
		imgArrow2 = GetUIObjectByIndex<Image>(10);
		imgArrow3 = GetUIObjectByIndex<Image>(11);
		txtDis = GetUIObjectByIndex<UITextMeshPro>(12);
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
