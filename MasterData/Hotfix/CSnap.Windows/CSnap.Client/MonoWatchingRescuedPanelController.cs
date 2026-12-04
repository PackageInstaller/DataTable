using UnityEngine;

namespace CSnap.Client;

public class MonoWatchingRescuedPanelController : UIMonoBase
{
	public Transform content;

	public override void RegisterUI()
	{
		base.RegisterUI();
		content = GetUIObjectByIndex<Transform>(0);
	}
}
