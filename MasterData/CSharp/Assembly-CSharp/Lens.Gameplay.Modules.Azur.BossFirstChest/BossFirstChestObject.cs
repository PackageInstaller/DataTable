using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.BossFirstChest;

public class BossFirstChestObject
{
	private uint m_ChestId;

	private WorldUnit m_Unit;

	public BossFirstChestData data => AzurWorld.BossFirstChestMgr.GetChestData(m_ChestId);

	public void Create(uint chestId)
	{
		m_ChestId = chestId;
		CreateEntity();
	}

	private void CreateEntity()
	{
		BossFirstChestData bossFirstChestData = data;
		if (bossFirstChestData == null)
		{
			MJLog.LogError("[BossFirstChest] 创建实体时找不到 data, chestId={0}", m_ChestId, ELogModule.World);
			return;
		}
		if (bossFirstChestData.spawnerId == 0)
		{
			MJLog.LogError("[BossFirstChest] spawnerId 未配置, chestId={0}", m_ChestId, ELogModule.World);
			return;
		}
		if (bossFirstChestData.bossWorldMapId == 0)
		{
			MJLog.LogError("[BossFirstChest] bossWorldMapId 未配置, chestId={0}", m_ChestId, ELogModule.World);
			return;
		}
		TDWorldmap tDWorldmap = TDWorldmapTable.GetData(bossFirstChestData.bossWorldMapId, bossFirstChestData.cityId);
		if (tDWorldmap.id == 0)
		{
			MJLog.LogError("[BossFirstChest] worldmap 数据无效, bossWorldMapId={0} cityId={1}", bossFirstChestData.bossWorldMapId, bossFirstChestData.cityId, ELogModule.World);
			return;
		}
		WorldUnitCreateData worldUnitCreateData = WorldUnitCreateData.Get();
		worldUnitCreateData.worldmapId = 0;
		worldUnitCreateData.spawnerId = bossFirstChestData.spawnerId;
		if (PhysicalUtility.CheckTerrian(tDWorldmap.Position + Vector3.up, Vector3.down, 3f, out var _hitPos))
		{
			worldUnitCreateData.pos = _hitPos;
		}
		else
		{
			worldUnitCreateData.pos = tDWorldmap.Position;
		}
		worldUnitCreateData.rot = tDWorldmap.Rotation;
		if (!WorldHelper.SingleEquals(tDWorldmap.scale, 0f))
		{
			worldUnitCreateData.scale = tDWorldmap.Scale;
		}
		m_Unit = AzurWorld.worldUnitMgr.CreateWorldUnit(worldUnitCreateData);
	}

	public int GetSelfEntityId()
	{
		if (m_Unit == null)
		{
			return 0;
		}
		return m_Unit.TryGetEntityId();
	}

	public void Dispose()
	{
		if (m_Unit != null)
		{
			AzurWorld.worldUnitMgr.DestroyWorldUnit(m_Unit);
			m_Unit = null;
		}
	}
}
