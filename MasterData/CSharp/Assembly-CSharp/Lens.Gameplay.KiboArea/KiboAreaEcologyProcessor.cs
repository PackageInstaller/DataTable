using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Service.Map;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config.Base;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.KiboArea;

internal sealed class KiboAreaEcologyProcessor
{
	private readonly WorldEcologyHideProcessor m_Processor = new WorldEcologyHideProcessor(EEntityHideSource.KiboArea, "[KiboArea][Ecology]", IsProtectedEnemyGroup);

	internal readonly Dictionary<int, HashSet<int>> m_AreaEnemyIds;

	internal readonly Dictionary<int, int> m_AreaRebornPosIds = new Dictionary<int, int>();

	internal readonly Dictionary<int, int> m_EnemyReferenceCounts;

	internal readonly HashSet<int> m_HiddenEnemyIds;

	internal readonly HashSet<int> m_PendingEnemyIds;

	private readonly Dictionary<int, KeyValuePair<Vector3, float>> m_AreaCircles = new Dictionary<int, KeyValuePair<Vector3, float>>();

	private const float ExcludeHeight = 100f;

	private bool m_BattleBlockOn;

	private List<int> m_AreaKeyBuffer = AzurCollectionPool<List<int>, int>.Get();

	internal KiboAreaEcologyProcessor()
	{
		m_AreaEnemyIds = m_Processor.AreaEnemyIds;
		m_EnemyReferenceCounts = m_Processor.EnemyReferenceCounts;
		m_HiddenEnemyIds = m_Processor.HiddenEnemyIds;
		m_PendingEnemyIds = m_Processor.PendingEnemyIds;
		WorldAOIMgr.BattleBlockKeepHandler = IsBattleBlockKeepTarget;
	}

	private static bool IsProtectedEnemyGroup(int enemyId, MapService mapService)
	{
		if (WorldEcologyHideProcessor.IsDefaultProtectedEnemyGroup(enemyId, mapService))
		{
			return true;
		}
		TDWorldmap data = TDWorldmapTable.GetData(enemyId, AzurWorld.Instance.CurWorldId);
		if (data.rowOffset == 0)
		{
			return false;
		}
		if (WorldAOIMgr.IsUnblockRuleSpawner(data.spawnerId))
		{
			return true;
		}
		if (data.spawnerId > 0)
		{
			TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
			if (data2.rowOffset != 0)
			{
				return WorldAOIMgr.IsUnblockRuleSpawnerType(data2.objectType);
			}
			return false;
		}
		return false;
	}

	internal bool IsAreaActive(int areaWorldMapId)
	{
		return m_Processor.IsAreaActive(areaWorldMapId);
	}

	internal bool TryActivateOrRefresh(KiboAreaData areaData)
	{
		if (areaData == null || !TryGetAreaCenter(areaData, out var areaCenter))
		{
			return false;
		}
		if (!m_Processor.TryActivateOrRefresh(new WorldEcologyHideProcessor.AreaParams
		{
			areaKey = areaData.WorldMapId,
			center = areaCenter,
			radius = areaData.Radius,
			logIdentity = $"worldMapId:{areaData.WorldMapId} rebornPosId:{areaData.worldRebornPosConfigId}",
			blockAOICreate = true,
			aoiExcludeId = areaData.WorldMapId,
			aoiExcludeHeight = 100f,
			aoiExcludeType = EAOIExcludeType.KiboEcology
		}))
		{
			return false;
		}
		m_AreaRebornPosIds.set_Item(areaData.WorldMapId, areaData.worldRebornPosConfigId);
		m_AreaCircles.set_Item(areaData.WorldMapId, new KeyValuePair<Vector3, float>(areaCenter, areaData.Radius));
		return true;
	}

	internal void ProcessPending()
	{
		m_Processor.ProcessPending();
	}

	internal void UpdateBattleBlock()
	{
		Vector3 vector = (AzurWorld.playerMgr?.myPlayerData)?.mainControlPosition ?? Vector3.zero;
		bool battleBlock = false;
		foreach (KeyValuePair<Vector3, float> value2 in m_AreaCircles.Values)
		{
			float num = vector.x - value2.Key.x;
			float num2 = vector.z - value2.Key.z;
			float value = value2.Value;
			if (num * num + num2 * num2 <= value * value && Mathf.Abs(vector.y - value2.Key.y) <= 100f)
			{
				battleBlock = true;
				break;
			}
		}
		SetBattleBlock(battleBlock);
	}

	internal void SetBattleBlock(bool block)
	{
		m_BattleBlockOn = block;
		m_Processor.SetBattleBlock(block);
	}

	private bool IsBattleBlockKeepTarget(AOIItemBase itemBase)
	{
		if (!m_BattleBlockOn)
		{
			return false;
		}
		if (WorldAOIMgr.IsPlayableKeepItem(itemBase))
		{
			return true;
		}
		if (WorldAOIMgr.IsTaskCreatedItem(itemBase))
		{
			return true;
		}
		if (WorldAOIMgr.IsUnblockRuleItem(itemBase))
		{
			return true;
		}
		if (itemBase.GetLogicType() != EAOILogicType.Enemy)
		{
			return false;
		}
		int logicId = itemBase.GetLogicId();
		if (AzurWorld.KiboAreaManager != null && AzurWorld.KiboAreaManager.IsKiboAreaDynamicObject(logicId))
		{
			return true;
		}
		if (itemBase is AOIItemEnemy aOIItemEnemy)
		{
			EnemyUnit enemyUnit = EnemyGroupUtil.GetEnemyUnit(aOIItemEnemy.GetEnemyUnitKey());
			if (enemyUnit != null)
			{
				if (enemyUnit.ObjType != FightObjType.FOTaskMonster)
				{
					EnemyGroupUnit belongGroup = enemyUnit.BelongGroup;
					if (belongGroup == null || belongGroup.belongTaskId <= 0)
					{
						goto IL_008a;
					}
				}
				return true;
			}
		}
		goto IL_008a;
		IL_008a:
		MapService mapService = AzurWorld.service?.map;
		if (mapService != null)
		{
			return WorldEcologyHideProcessor.IsDefaultProtectedEnemyGroup(logicId, mapService);
		}
		return false;
	}

	internal void DeactivateArea(int areaWorldMapId)
	{
		m_Processor.DeactivateArea(areaWorldMapId);
		m_AreaRebornPosIds.Remove(areaWorldMapId);
		m_AreaCircles.Remove(areaWorldMapId);
	}

	internal void DeactivateAreasExcept(ISet<int> retainedAreaIds)
	{
		m_Processor.DeactivateAreasExcept(retainedAreaIds);
		if (m_AreaCircles.Count == 0)
		{
			return;
		}
		m_AreaKeyBuffer.Clear();
		foreach (int key in m_AreaCircles.Keys)
		{
			if (!retainedAreaIds.Contains(key))
			{
				m_AreaKeyBuffer.Add(key);
			}
		}
		for (int i = 0; i < m_AreaKeyBuffer.Count; i++)
		{
			m_AreaCircles.Remove(m_AreaKeyBuffer.get_Item(i));
		}
		m_AreaKeyBuffer.Clear();
	}

	internal void Clear()
	{
		SetBattleBlock(block: false);
		m_Processor.Clear();
		m_AreaRebornPosIds.Clear();
		m_AreaCircles.Clear();
	}

	internal void Dispose()
	{
		SetBattleBlock(block: false);
		WorldAOIMgr.BattleBlockKeepHandler = null;
		m_Processor.Dispose();
		m_AreaRebornPosIds.Clear();
		m_AreaCircles.Clear();
		if (m_AreaKeyBuffer != null)
		{
			AzurCollectionPool<List<int>, int>.Release(m_AreaKeyBuffer);
			m_AreaKeyBuffer = null;
		}
	}

	private static bool TryGetAreaCenter(KiboAreaData areaData, out Vector3 areaCenter)
	{
		int worldMapId = areaData.WorldMapId;
		KiboAreaUnit kiboAreaUnit = AzurWorld.KiboAreaManager?.GetKiboAreaUnit(worldMapId);
		if (kiboAreaUnit != null)
		{
			areaCenter = kiboAreaUnit.BornPos;
			return true;
		}
		if (TDWorldmapTable.IsDynamicObject(worldMapId))
		{
			TDWorldRebornPos data = TDBaseTable<TDWorldRebornPosTable, TDWorldRebornPos, int>.GetData(areaData.worldRebornPosConfigId);
			if (data.rowOffset != 0 && data.position != null && data.position.Count >= 3)
			{
				areaCenter = data.position.ToVec3();
				return true;
			}
		}
		return AzurWorld.WorldMapMgr.GetWorldMapCreatePos(worldMapId, out areaCenter);
	}
}
