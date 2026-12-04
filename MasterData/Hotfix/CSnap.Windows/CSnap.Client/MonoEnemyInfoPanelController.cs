using UnityEngine;

namespace CSnap.Client;

public class MonoEnemyInfoPanelController : UIMonoBase
{
	public UIButton btnClose;

	public Transform transEnemyDetailsInfoItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<UIButton>(0);
		transEnemyDetailsInfoItem = GetUIObjectByIndex<Transform>(1);
	}
}
