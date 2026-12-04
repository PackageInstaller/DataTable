using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityOnlineRewardTemplateRewardItem : UIMonoBase
{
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
		imgProgressValue = GetUIObjectByIndex<Image>(0);
		transActivityOnlineRewardItem1 = GetUIObjectByIndex<Transform>(1);
		imgStage1 = GetUIObjectByIndex<Image>(29);
		imgStage2 = GetUIObjectByIndex<Image>(30);
		transActivityOnlineRewardItem2 = GetUIObjectByIndex<Transform>(31);
		imgStage3 = GetUIObjectByIndex<Image>(32);
		transActivityOnlineRewardItem3 = GetUIObjectByIndex<Transform>(33);
		imgStage4 = GetUIObjectByIndex<Image>(34);
		transActivityOnlineRewardItem4 = GetUIObjectByIndex<Transform>(35);
		imgStage5 = GetUIObjectByIndex<Image>(36);
		transActivityOnlineRewardItem5 = GetUIObjectByIndex<Transform>(37);
		imgStage6 = GetUIObjectByIndex<Image>(38);
		transActivityOnlineRewardItem6 = GetUIObjectByIndex<Transform>(39);
	}
}
