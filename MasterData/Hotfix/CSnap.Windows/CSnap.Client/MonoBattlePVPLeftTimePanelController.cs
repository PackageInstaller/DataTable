using UnityEngine;

namespace CSnap.Client;

public class MonoBattlePVPLeftTimePanelController : UIMonoBase
{
	public Transform transOffset;

	public UITextMeshPro txtTime;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transOffset = GetUIObjectByIndex<Transform>(0);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
