using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryNightRewardItem01 : UIMonoBase
{
	public GameObject goSelect;

	public Image imgReward;

	public Image imgLotteryCellIcon;

	public GameObject goReceived;

	public GameObject goHaveDone;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goSelect = GetUIObjectByIndex<Transform>(0).gameObject;
		imgReward = GetUIObjectByIndex<Image>(1);
		imgLotteryCellIcon = GetUIObjectByIndex<Image>(2);
		goReceived = GetUIObjectByIndex<Transform>(3).gameObject;
		goHaveDone = GetUIObjectByIndex<Transform>(4).gameObject;
	}
}
