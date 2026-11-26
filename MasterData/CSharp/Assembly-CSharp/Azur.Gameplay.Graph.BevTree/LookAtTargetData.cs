using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

public class LookAtTargetData : BaseTransmitArgs
{
	public enum LookAtType
	{
		LookTrans,
		LookEntityId,
		HeroIdleLookAt
	}

	public Transform tarTrans;

	public string lookatBoneName;

	public int lookAtEntityId;

	public LookAtType lookAtType;

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public override void OnReset()
	{
		tarTrans = null;
		lookatBoneName = null;
		lookAtEntityId = 0;
		lookAtType = LookAtType.LookTrans;
	}
}
