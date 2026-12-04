using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_SMG_AimFire_Mp7 : UIMonoBase
{
	public Image imgMid;

	public Image imgTop;

	public Image imgBot;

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
		imgTop = GetUIObjectByIndex<Image>(1);
		imgBot = GetUIObjectByIndex<Image>(2);
		imgLeft = GetUIObjectByIndex<Image>(3);
		imgRight = GetUIObjectByIndex<Image>(4);
		imgSpreadLeftArrow = GetUIObjectByIndex<Image>(5);
		transHpInfo = GetUIObjectByIndex<Transform>(6);
		imgSpreadRightArrow = GetUIObjectByIndex<Image>(7);
		txtMode = GetUIObjectByIndex<UITextMeshPro>(8);
		txtModeState = GetUIObjectByIndex<UITextMeshPro>(9);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(10);
		imgArrow1 = GetUIObjectByIndex<Image>(11);
		imgArrow2 = GetUIObjectByIndex<Image>(12);
		imgArrow3 = GetUIObjectByIndex<Image>(13);
		txtDis = GetUIObjectByIndex<UITextMeshPro>(14);
		imgProhibit = GetUIObjectByIndex<Image>(15);
		imgReload = GetUIObjectByIndex<Image>(16);
		transHitFeedback = GetUIObjectByIndex<Transform>(17);
		imgHit1 = GetUIObjectByIndex<Image>(18);
		imgHit2 = GetUIObjectByIndex<Image>(19);
		imgHit3 = GetUIObjectByIndex<Image>(20);
		imgHit4 = GetUIObjectByIndex<Image>(21);
		imgDistance = GetUIObjectByIndex<Image>(22);
		txtDistance = GetUIObjectByIndex<UITextMeshPro>(23);
		sliderAmmunitionAlone = GetUIObjectByIndex<Slider>(24);
		sliderAmmunitionContinuity = GetUIObjectByIndex<Slider>(25);
		txtAmmunition = GetUIObjectByIndex<UITextMeshPro>(26);
		imgAmmocount = GetUIObjectByIndex<Image>(27);
	}
}
