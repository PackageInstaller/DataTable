using UnityEngine;

namespace CSnap.Client;

public class MonoBeScannedPanelController : UIMonoBase
{
	public Transform transInfo;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transInfo = GetUIObjectByIndex<Transform>(0);
	}
}
