using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IEntityHideDataOperate : IDataOperate, IClass
{
	void SetWorldMapHide(int mapId, int worldMapId, int hide);

	int GetWorldMapHide(int mapId, int worldMapId);

	void SetMonsterHide(int mapId, ulong monsterId, int hide);

	int GetMonsterHide(int mapId, ulong monsterId);

	void SetAliveEntityHide(int entityId, int hide);

	int GetAliveEntityHide(int entityId);
}
