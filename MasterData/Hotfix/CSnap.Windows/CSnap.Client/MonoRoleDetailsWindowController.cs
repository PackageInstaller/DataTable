using UnityEngine;

namespace CSnap.Client;

public class MonoRoleDetailsWindowController : UIMonoBase
{
	public Transform content;

	public Transform contentRoleList0;

	public Transform contentInfo1;

	public Transform transComTitleBar;

	public Transform transRoleDetailsScrollListItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		content = GetUIObjectByIndex<Transform>(0);
		contentRoleList0 = GetUIObjectByIndex<Transform>(1);
		contentInfo1 = GetUIObjectByIndex<Transform>(2);
		transComTitleBar = GetUIObjectByIndex<Transform>(3);
		transRoleDetailsScrollListItem = GetUIObjectByIndex<Transform>(9);
	}
}
