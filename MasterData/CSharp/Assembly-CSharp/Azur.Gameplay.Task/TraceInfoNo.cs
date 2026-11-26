using UnityEngine;

namespace Azur.Gameplay.Task;

public class TraceInfoNo : TraceInfoBase
{
	public override bool CanTrace()
	{
		return false;
	}

	protected override bool TryGetPositionInternal(bool addHeight, out Vector3 pos)
	{
		pos = default;
		pos.y += TraceInfoBase.s_HeightOffset;
		return false;
	}
}
