using UnityEngine;

namespace Azur.Gameplay.Task;

public class TraceInfoPosition : TraceInfoBase
{
	protected override bool TryGetPositionInternal(bool addHeight, out Vector3 pos)
	{
		pos = TriggerData.targetPos.ToVector3();
		pos.y += TraceInfoBase.s_HeightOffset;
		return true;
	}
}
