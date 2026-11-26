using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class StartCaressTriggerParams : BaseTriggerParams
{
	public int HeroID;

	public int KiboID;

	public Vector3 TargetPosition;

	public override void OnReset()
	{
		base.OnReset();
		HeroID = -1;
		KiboID = -1;
		TargetPosition = Vector3.zero;
	}
}
