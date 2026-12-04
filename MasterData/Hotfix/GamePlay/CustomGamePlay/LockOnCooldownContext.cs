using System.Collections.Generic;

namespace CustomGamePlay;

public class LockOnCooldownContext : LockOnContext
{
	public bool IsCooldownState;

	public List<(uint, long)> EntityVfxIndexList = new List<(uint, long)>();

	public uint AudioId;

	public List<uint> LockOnTargetEntityIdList = new List<uint>();

	public List<LockOnCooldownEntityRecord> LockOnTargetRecordList = new List<LockOnCooldownEntityRecord>();

	protected override void OnReset()
	{
		IsCooldownState = false;
		EntityVfxIndexList.Clear();
		LockOnTargetEntityIdList.Clear();
		LockOnTargetRecordList.Clear();
		AudioId = 0u;
	}
}
