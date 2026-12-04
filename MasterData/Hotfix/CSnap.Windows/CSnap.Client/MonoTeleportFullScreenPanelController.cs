using UnityEngine;

namespace CSnap.Client;

public class MonoTeleportFullScreenPanelController : UIMonoBase
{
	public Transform transBlackVolume;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transBlackVolume = GetUIObjectByIndex<Transform>(0);
	}
}
