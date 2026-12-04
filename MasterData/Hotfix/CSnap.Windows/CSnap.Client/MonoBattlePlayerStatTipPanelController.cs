using UnityEngine;

namespace CSnap.Client;

public class MonoBattlePlayerStatTipPanelController : UIMonoBase
{
	public Transform ChildItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ChildItem = GetUIObjectByIndex<Transform>(0);
	}
}
