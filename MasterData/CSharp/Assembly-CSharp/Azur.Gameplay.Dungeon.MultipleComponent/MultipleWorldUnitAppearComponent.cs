using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World.Proxy;
using Azur.Gameplay.World.Service.Map;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MultipleWorldUnitAppearComponent : IDungeonComponent, IClass
{
	private readonly List<int> m_VisibleWorldObjectIds = new List<int>();

	private readonly List<int> m_CreatedWorldObjectIds = new List<int>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Stop();
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.MultipleWorldUnitAppear;
	}

	public void Init(IDungeonComponentData data)
	{
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.ServerWorldUnitAppear, OnServerWorldUnitAppear);
	}

	public void Execute(IDungeonComponentData data)
	{
	}

	public void Refresh(IDungeonComponentData data)
	{
		if (!(data is MultipleSettleServerData { status: PlayingMangerData.EPlayingManagerStage.ELose }) || m_VisibleWorldObjectIds == null || m_VisibleWorldObjectIds.Count == 0)
		{
			return;
		}
		for (int i = 0; i < m_VisibleWorldObjectIds.Count; i++)
		{
			int objId = m_VisibleWorldObjectIds.get_Item(i);
			WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(objId);
			if (worldMapUnit != null && worldMapUnit.Group != null)
			{
				worldMapUnit.Group.IsForbidEnterBattle = true;
				worldMapUnit.Group.CutOutBattle();
			}
		}
	}

	public void Update(float deltaTime)
	{
	}

	public void Stop()
	{
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.ServerWorldUnitAppear, OnServerWorldUnitAppear);
		for (int i = 0; i < m_VisibleWorldObjectIds.Count; i++)
		{
			AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, m_VisibleWorldObjectIds.get_Item(i), EEntityHideSource.DungeonPreloadHide);
		}
		m_VisibleWorldObjectIds.Clear();
		m_CreatedWorldObjectIds.Clear();
	}

	public bool CreateWorldMapByTag(List<int> tags)
	{
		if (tags == null || tags.Count == 0)
		{
			return false;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		bool result = true;
		for (int i = 0; i < tags.Count; i++)
		{
			List<TDWorldmap> allDataByTagId = TDWorldmapTable.GetAllDataByTagId(curWorldId, tags.get_Item(i));
			if (allDataByTagId == null)
			{
				MJLog.LogError("tag:{0}在{1}场景下配置为空，策划检查下配置", tags.get_Item(i), curWorldId, ELogModule.Dungeon);
				result = false;
				continue;
			}
			for (int j = 0; j < allDataByTagId.Count; j++)
			{
				if (!CreateWorldObject(allDataByTagId.get_Item(j)))
				{
					result = false;
				}
			}
		}
		return result;
	}

	private bool CreateWorldObject(TDWorldmap worldMap)
	{
		int id = worldMap.id;
		if (m_CreatedWorldObjectIds.Contains(id))
		{
			return true;
		}
		if (worldMap.spawnerId == 0)
		{
			MJLog.LogError("[多人副本世界物件][大世界物件：{0}创建失败][不存在对应worldMap配置或者spawnerId为0]", id, ELogModule.Dungeon);
			return false;
		}
		if (TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldMap.spawnerId) == null)
		{
			MJLog.LogError("[多人副本世界物件][大世界物件：{0}创建失败][不存在对应spawnerId配置{1}]", id, worldMap.spawnerId, ELogModule.Dungeon);
			return false;
		}
		AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, id, EEntityHideSource.DungeonPreloadHide);
		AzurWorld.service.map.MarkObjectActiveState(id, isActive: true);
		m_CreatedWorldObjectIds.Add(id);
		return true;
	}

	private void OnServerWorldUnitAppear(EWorldObjectEvent id, VarList args)
	{
		HandleWorldUnitAppear(args.GetInt(0), requireNeedCreate: false);
	}

	private void HandleWorldUnitAppear(int objId, bool requireNeedCreate)
	{
		if (requireNeedCreate && !AzurWorld.service.map.IsObjectNeedCreate(objId))
		{
			return;
		}
		int curWorldId = AzurWorld.Instance.CurWorldId;
		ObjectServerData serverData = AzurWorld.service.map.GetServerData(objId);
		if (serverData == null)
		{
			return;
		}
		if (serverData.complete)
		{
			AzurWorld.proxyCenter.curProxy.GetComponent<EnemyWavePreloadSPC>()?.TryPromoteToNextByMap(objId);
			return;
		}
		TDWorldmap data = TDWorldmapTable.GetData(objId, curWorldId);
		if (!(data == null) && data.spawnerId != 0 && !m_VisibleWorldObjectIds.Contains(objId))
		{
			AzurWorld.proxyCenter.curProxy.GetComponent<EnemyWavePreloadSPC>()?.TryPromoteToNextByMap(objId);
			m_VisibleWorldObjectIds.Add(objId);
			AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, objId, EEntityHideSource.DungeonPreloadHide);
		}
	}

	public IReadOnlyList<int> GetVisibleWorldObjectIds()
	{
		return m_VisibleWorldObjectIds;
	}
}
