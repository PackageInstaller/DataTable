using UnityEngine;

namespace CSnap.Client;

public class MonoBossProgressPanelController : UIMonoBase
{
	public Transform groupRoot;

	public UIList_New listBoss;

	public override void RegisterUI()
	{
		base.RegisterUI();
		groupRoot = GetUIObjectByIndex<Transform>(0);
		listBoss = GetUIObjectByIndex<UIList_New>(1);
	}
}
