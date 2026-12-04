using UnityEngine;

namespace CSnap.Client;

public class MonoInteractBtnHudPanelController : UIMonoBase
{
	public Transform transformRoot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transformRoot = GetUIObjectByIndex<Transform>(0);
	}
}
