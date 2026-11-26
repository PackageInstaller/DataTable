using System.Collections.Generic;

namespace Azur.Gameplay.PlayerModule;

public struct PlayerInternalData
{
	public ulong mainGuid;

	public ulong heroGuid;

	public int heroEntityId;

	public ulong petGuid;

	public int petEntityId;

	public ulong mountGuid;

	public IReadOnlyList<PlayerFormationDatas> heroDatas;
}
