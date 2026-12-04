using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoCrosshairPanel_SR_Total_Wa2000_V2 : UIMonoBase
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

	public Image imgSecMid;

	public Transform transSpreadLowLeft;

	public Transform transSpreadNormalLeft;

	public Transform transSpreadLowRight;

	public Transform transSpreadNormalRight;

	public Transform transSecColorChange;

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
		imgSecMid = GetUIObjectByIndex<Image>(11);
		transSpreadLowLeft = GetUIObjectByIndex<Transform>(12);
		transSpreadNormalLeft = GetUIObjectByIndex<Transform>(13);
		transSpreadLowRight = GetUIObjectByIndex<Transform>(14);
		transSpreadNormalRight = GetUIObjectByIndex<Transform>(15);
		transSecColorChange = GetUIObjectByIndex<Transform>(16);
		transRotatecenterRightup = GetUIObjectByIndex<Transform>(17);
		transRotatecenterLeftdown = GetUIObjectByIndex<Transform>(18);
		transRotatecenterLeftup = GetUIObjectByIndex<Transform>(19);
		transRotatecenterRightdown = GetUIObjectByIndex<Transform>(20);
		transAllHitFeedback = GetUIObjectByIndex<Transform>(21);
		transNormalHitFeedback = GetUIObjectByIndex<Transform>(22);
		transHeavyHitFeedback = GetUIObjectByIndex<Transform>(23);
		transOtherHitFeedback = GetUIObjectByIndex<Transform>(24);
		txtSecAmmoNum = GetUIObjectByIndex<UITextMeshPro>(25);
		transTipParentSec = GetUIObjectByIndex<Transform>(26);
		txtAmmoNum = GetUIObjectByIndex<UITextMeshPro>(27);
		transTipParent = GetUIObjectByIndex<Transform>(28);
	}
}
