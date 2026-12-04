using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_SR_ScopeFire_Wa2000 : UIMonoBase
{
	public Image imgMid;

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
		imgSpreadLeftArrow = GetUIObjectByIndex<Image>(1);
		transHpInfo = GetUIObjectByIndex<Transform>(2);
		imgSpreadRightArrow = GetUIObjectByIndex<Image>(3);
		txtMode = GetUIObjectByIndex<UITextMeshPro>(4);
		txtModeState = GetUIObjectByIndex<UITextMeshPro>(5);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(6);
		imgArrow1 = GetUIObjectByIndex<Image>(7);
		imgArrow2 = GetUIObjectByIndex<Image>(8);
		imgArrow3 = GetUIObjectByIndex<Image>(9);
		txtDis = GetUIObjectByIndex<UITextMeshPro>(10);
		imgProhibit = GetUIObjectByIndex<Image>(11);
		imgReload = GetUIObjectByIndex<Image>(12);
		transHitFeedback = GetUIObjectByIndex<Transform>(13);
		imgHit1 = GetUIObjectByIndex<Image>(14);
		imgHit2 = GetUIObjectByIndex<Image>(15);
		imgHit3 = GetUIObjectByIndex<Image>(16);
		imgHit4 = GetUIObjectByIndex<Image>(17);
		imgDistance = GetUIObjectByIndex<Image>(18);
		txtDistance = GetUIObjectByIndex<UITextMeshPro>(19);
		sliderAmmunitionAlone = GetUIObjectByIndex<Slider>(20);
		sliderAmmunitionContinuity = GetUIObjectByIndex<Slider>(21);
		txtAmmunition = GetUIObjectByIndex<UITextMeshPro>(22);
		imgAmmocount = GetUIObjectByIndex<Image>(23);
	}
}
