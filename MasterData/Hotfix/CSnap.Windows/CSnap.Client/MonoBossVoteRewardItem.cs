using UnityEngine;

namespace CSnap.Client;

public class MonoBossVoteRewardItem : UIMonoBase
{
	public Transform transComItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transComItem = GetUIObjectByIndex<Transform>(0);
	}
}
