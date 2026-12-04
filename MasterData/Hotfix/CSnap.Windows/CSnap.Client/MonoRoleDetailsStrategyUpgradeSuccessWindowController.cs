using UnityEngine;

namespace CSnap.Client;

public class MonoRoleDetailsStrategyUpgradeSuccessWindowController : UIMonoBase
{
	public UIButton btnUpgradeSuccess;

	public GameObject goUpgradeSuccess;

	public UITextMeshPro txtUpgradeSuccess;

	public Transform transRoleDetailsStrategyInfoItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnUpgradeSuccess = GetUIObjectByIndex<UIButton>(0);
		goUpgradeSuccess = GetUIObjectByIndex<Transform>(1).gameObject;
		txtUpgradeSuccess = GetUIObjectByIndex<UITextMeshPro>(2);
		transRoleDetailsStrategyInfoItem = GetUIObjectByIndex<Transform>(3);
	}
}
