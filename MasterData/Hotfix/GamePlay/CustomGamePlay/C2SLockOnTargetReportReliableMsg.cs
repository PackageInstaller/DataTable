using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

public class C2SLockOnTargetReportReliableMsg : BaseReliableMsg
{
	public uint EntityId;

	public int LockOnId;

	public List<uint> LockOnTargetEntityIds = new List<uint>();

	public override void OnReset()
	{
		EntityId = 0u;
		LockOnId = 0;
		LockOnTargetEntityIds.Clear();
	}
}
