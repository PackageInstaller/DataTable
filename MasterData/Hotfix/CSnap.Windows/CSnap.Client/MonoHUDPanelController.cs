using UnityEngine;

namespace CSnap.Client;

public class MonoHUDPanelController : UIMonoBase
{
	public Transform groupEnemy;

	public Transform groupFriend;

	public override void RegisterUI()
	{
		base.RegisterUI();
		groupEnemy = GetUIObjectByIndex<Transform>(0);
		groupFriend = GetUIObjectByIndex<Transform>(1);
	}
}
