using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class StartMoveToPointParams : BaseTriggerParams
{
	public Vector3 Position;

	public int KiboID;

	public int HeroID;

	public override void OnReset()
	{
		base.OnReset();
		Position = Vector3.zero;
		KiboID = -1;
		HeroID = -1;
	}
}
