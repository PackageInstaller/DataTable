using UnityEngine;

namespace CSnap.Client;

public class MonoTowerBossRewardItem : UIMonoBase
{
	public Transform transEnemyHeadItem;

	public UITextMeshPro txtBossName;

	public Transform ImgNone;

	public UIList_New listReward;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transEnemyHeadItem = GetUIObjectByIndex<Transform>(0);
		txtBossName = GetUIObjectByIndex<UITextMeshPro>(8);
		ImgNone = GetUIObjectByIndex<Transform>(9);
		listReward = GetUIObjectByIndex<UIList_New>(10);
	}
}
