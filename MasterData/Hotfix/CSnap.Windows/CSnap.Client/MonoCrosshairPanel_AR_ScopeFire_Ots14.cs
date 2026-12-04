using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_AR_ScopeFire_Ots14 : UIMonoBase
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
		imgFrame1 = GetUIObjectByIndex<Image>(5);
		imgFrame2 = GetUIObjectByIndex<Image>(6);
		imgFrame3 = GetUIObjectByIndex<Image>(7);
		imgFrame4 = GetUIObjectByIndex<Image>(8);
		imgSpreadLeftArrow = GetUIObjectByIndex<Image>(9);
		transHpInfo = GetUIObjectByIndex<Transform>(10);
		imgSpreadRightArrow = GetUIObjectByIndex<Image>(11);
		txtMode = GetUIObjectByIndex<UITextMeshPro>(12);
		txtModeState = GetUIObjectByIndex<UITextMeshPro>(13);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(14);
		imgArrow1 = GetUIObjectByIndex<Image>(15);
		imgArrow2 = GetUIObjectByIndex<Image>(16);
		imgArrow3 = GetUIObjectByIndex<Image>(17);
		txtDis = GetUIObjectByIndex<UITextMeshPro>(18);
		imgProhibit = GetUIObjectByIndex<Image>(19);
		imgReload = GetUIObjectByIndex<Image>(20);
		transHitFeedback = GetUIObjectByIndex<Transform>(21);
		imgHit1 = GetUIObjectByIndex<Image>(22);
		imgHit2 = GetUIObjectByIndex<Image>(23);
		imgHit3 = GetUIObjectByIndex<Image>(24);
		imgHit4 = GetUIObjectByIndex<Image>(25);
		imgDistance = GetUIObjectByIndex<Image>(26);
		txtDistance = GetUIObjectByIndex<UITextMeshPro>(27);
		sliderAmmunitionAlone = GetUIObjectByIndex<Slider>(28);
		sliderAmmunitionContinuity = GetUIObjectByIndex<Slider>(29);
		txtAmmunition = GetUIObjectByIndex<UITextMeshPro>(30);
		imgAmmocount = GetUIObjectByIndex<Image>(31);
	}
}
