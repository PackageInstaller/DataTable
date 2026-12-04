using UnityEngine;

namespace CSnap.Client;

public class MonoBattleResurrectedTimeLeftPanelController : UIMonoBase
{
	public GameObject goItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goItem = GetUIObjectByIndex<Transform>(0).gameObject;
	}
}
