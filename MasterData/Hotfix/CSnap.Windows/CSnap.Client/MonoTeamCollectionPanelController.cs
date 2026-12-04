using UnityEngine;

namespace CSnap.Client;

public class MonoTeamCollectionPanelController : UIMonoBase
{
	public UIButton btnClose;

	public Transform transTeamList;

	public Transform transItemTeam;

	public Transform transItemIcon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<UIButton>(0);
		transTeamList = GetUIObjectByIndex<Transform>(1);
		transItemTeam = GetUIObjectByIndex<Transform>(2);
		transItemIcon = GetUIObjectByIndex<Transform>(3);
	}
}
