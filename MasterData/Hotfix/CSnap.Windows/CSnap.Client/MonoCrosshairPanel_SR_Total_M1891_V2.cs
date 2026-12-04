using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_SR_Total_M1891_V2 : UIMonoBase
{
	public Transform transColorChange;

	public Image imgSpreadTleftup;

	public Image imgSpreadRightdown;

	public Image imgSpreadLeftdown;

	public Image imgSpreadRightup;

	public Transform transAimShapeParent;

	public Image imgAimShapeTop;

	public Image imgAimShapeDown;

	public Image imgAimShapeLeft;

	public Image imgAimShapeRight;

	public Transform contentBullet;

	public Transform transChargeRoot;

	public Image imgChargeImgSliderL;

	public Image imgChargeImgSliderR;

	public Transform transChargeFullFxGroup;

	public Image imgSecMid;

	public Transform transSpreadLowLeft;

	public Transform transSpreadNormalLeft;

	public Transform transSpreadLowRight;

	public Transform transSpreadNormalRight;

	public Transform transSecColorChange;

	public Transform transSecChargeRoot;

	public Image imgSecChargeImgSliderL;

	public Image imgSecChargeImgSliderR;

	public Transform transSecChargeFullFxGroup;

	public Transform transRotatecenterRightup;

	public Transform transRotatecenterLeftdown;

	public Transform transRotatecenterLeftup;

	public Transform transRotatecenterRightdown;

	public Transform transAllHitFeedback;

	public Transform transNormalHitFeedback;

	public Transform transHeavyHitFeedback;

	public Transform transOtherHitFeedback;

	public UITextMeshPro txtSecAmmoNum;

	public Transform transTipParentSec;

	public UITextMeshPro txtAmmoNum;

	public Transform transTipParent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transColorChange = GetUIObjectByIndex<Transform>(0);
		imgSpreadTleftup = GetUIObjectByIndex<Image>(1);
		imgSpreadRightdown = GetUIObjectByIndex<Image>(2);
		imgSpreadLeftdown = GetUIObjectByIndex<Image>(3);
		imgSpreadRightup = GetUIObjectByIndex<Image>(4);
		transAimShapeParent = GetUIObjectByIndex<Transform>(5);
		imgAimShapeTop = GetUIObjectByIndex<Image>(6);
		imgAimShapeDown = GetUIObjectByIndex<Image>(7);
		imgAimShapeLeft = GetUIObjectByIndex<Image>(8);
		imgAimShapeRight = GetUIObjectByIndex<Image>(9);
		contentBullet = GetUIObjectByIndex<Transform>(10);
		transChargeRoot = GetUIObjectByIndex<Transform>(11);
		imgChargeImgSliderL = GetUIObjectByIndex<Image>(12);
		imgChargeImgSliderR = GetUIObjectByIndex<Image>(13);
		transChargeFullFxGroup = GetUIObjectByIndex<Transform>(14);
		imgSecMid = GetUIObjectByIndex<Image>(15);
		transSpreadLowLeft = GetUIObjectByIndex<Transform>(16);
		transSpreadNormalLeft = GetUIObjectByIndex<Transform>(17);
		transSpreadLowRight = GetUIObjectByIndex<Transform>(18);
		transSpreadNormalRight = GetUIObjectByIndex<Transform>(19);
		transSecColorChange = GetUIObjectByIndex<Transform>(20);
		transSecChargeRoot = GetUIObjectByIndex<Transform>(21);
		imgSecChargeImgSliderL = GetUIObjectByIndex<Image>(22);
		imgSecChargeImgSliderR = GetUIObjectByIndex<Image>(23);
		transSecChargeFullFxGroup = GetUIObjectByIndex<Transform>(24);
		transRotatecenterRightup = GetUIObjectByIndex<Transform>(25);
		transRotatecenterLeftdown = GetUIObjectByIndex<Transform>(26);
		transRotatecenterLeftup = GetUIObjectByIndex<Transform>(27);
		transRotatecenterRightdown = GetUIObjectByIndex<Transform>(28);
		transAllHitFeedback = GetUIObjectByIndex<Transform>(29);
		transNormalHitFeedback = GetUIObjectByIndex<Transform>(30);
		transHeavyHitFeedback = GetUIObjectByIndex<Transform>(31);
		transOtherHitFeedback = GetUIObjectByIndex<Transform>(32);
		txtSecAmmoNum = GetUIObjectByIndex<UITextMeshPro>(33);
		transTipParentSec = GetUIObjectByIndex<Transform>(34);
		txtAmmoNum = GetUIObjectByIndex<UITextMeshPro>(35);
		transTipParent = GetUIObjectByIndex<Transform>(36);
	}
}
