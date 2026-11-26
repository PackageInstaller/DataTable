using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

public struct AOIEnemyCheckData
{
	public int aoiId;

	public float dist2D;

	public int entityID;

	public int worldMapId;

	public int spawnerId;

	public int index;

	public int configID;

	public ulong enemyGroupUUID;

	public int specialKiboType;

	public int battleFsmType;

	public List<int> defMoveTypeList;
}
