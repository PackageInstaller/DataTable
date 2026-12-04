using UnityEngine;

namespace CSnap.Client;

public class MonoLotteryNightDrawAnimPanelController : UIMonoBase
{
	public Transform transLight;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transLight = GetUIObjectByIndex<Transform>(0);
	}
}
