using UnityEngine;

namespace Lens.Gameplay.Managers;

[ExecuteInEditMode]
public class TriggerReceiverTest : AbsTriggerReceiver
{
	protected override void OnTrigger_Enter(Collider other)
	{
		Debug.LogError("Enter");
	}

	protected override void OnTrigger_Stay(Collider other)
	{
		Debug.LogError("Stay");
	}

	protected override void OnTrigger_Exit(Collider other)
	{
		Debug.LogError("Exit");
	}
}
