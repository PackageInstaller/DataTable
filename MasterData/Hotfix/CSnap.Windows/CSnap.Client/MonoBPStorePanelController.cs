using UnityEngine;

namespace CSnap.Client;

public class MonoBPStorePanelController : UIMonoBase
{
	public Transform transStore2View;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transStore2View = GetUIObjectByIndex<Transform>(0);
	}
}
