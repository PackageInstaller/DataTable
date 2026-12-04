using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityOnlineRewardPanelController : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UIButton btnHint;

	public Image imgIcon;

	public UITextMeshPro txtTime;

	public UITextMeshPro txtSubTitle;

	public Image imgProgressValue;

	public Transform transActivityOnlineRewardItem1;

	public Image imgStage1;

	public Image imgStage2;

	public Transform transActivityOnlineRewardItem2;

	public Image imgStage3;

	public Transform transActivityOnlineRewardItem3;

	public Image imgStage4;

	public Transform transActivityOnlineRewardItem4;

	public Image imgStage5;

	public Transform transActivityOnlineRewardItem5;

	public Image imgStage6;

	public Transform transActivityOnlineRewardItem6;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		btnHint = GetUIObjectByIndex<UIButton>(1);
		imgIcon = GetUIObjectByIndex<Image>(2);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(3);
		txtSubTitle = GetUIObjectByIndex<UITextMeshPro>(4);
		imgProgressValue = GetUIObjectByIndex<Image>(5);
		transActivityOnlineRewardItem1 = GetUIObjectByIndex<Transform>(6);
		imgStage1 = GetUIObjectByIndex<Image>(31);
		imgStage2 = GetUIObjectByIndex<Image>(32);
		transActivityOnlineRewardItem2 = GetUIObjectByIndex<Transform>(33);
		imgStage3 = GetUIObjectByIndex<Image>(34);
		transActivityOnlineRewardItem3 = GetUIObjectByIndex<Transform>(35);
		imgStage4 = GetUIObjectByIndex<Image>(36);
		transActivityOnlineRewardItem4 = GetUIObjectByIndex<Transform>(37);
		imgStage5 = GetUIObjectByIndex<Image>(38);
		transActivityOnlineRewardItem5 = GetUIObjectByIndex<Transform>(39);
		imgStage6 = GetUIObjectByIndex<Image>(40);
		transActivityOnlineRewardItem6 = GetUIObjectByIndex<Transform>(41);
	}
}
