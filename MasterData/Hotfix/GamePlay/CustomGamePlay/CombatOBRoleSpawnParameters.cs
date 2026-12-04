using CSnap.Core;

namespace CustomGamePlay;

public class CombatOBRoleSpawnParameters : BaseSceneEntitySpawnParameters
{
	public uint PlayerEntityId;

	public uint PlayerGroupId;

	public uint PlayerId;

	public override string ToString()
	{
		return $"[SpawnParameters]:OBPeer,PlayerEntityId:{PlayerEntityId},PlayerGroupId:{PlayerGroupId},PlayerId:{PlayerId}";
	}

	protected override void OnReset()
	{
		base.OnReset();
		PlayerEntityId = 0u;
		PlayerGroupId = 0u;
		PlayerId = 0u;
	}
}
