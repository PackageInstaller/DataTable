using UnityEngine;

namespace CSnap.Client;

public class MonoCancelChargePanelController : UIMonoBase
{
	public Transform aniBtn;

	public override void RegisterUI()
	{
		base.RegisterUI();
		aniBtn = GetUIObjectByIndex<Transform>(0);
	}
}
