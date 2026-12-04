using CSnap.Core;

namespace CustomGamePlay;

public class ProjectileSpawnParameter : BaseSceneEntitySpawnParameters
{
	public uint MasterPlayerId;

	public uint MasterEntityId;

	protected override void OnReset()
	{
		MasterEntityId = 0u;
		MasterEntityId = 0u;
		base.OnReset();
	}
}
