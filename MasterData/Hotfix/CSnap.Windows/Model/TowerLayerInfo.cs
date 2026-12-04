using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.UIFramework;
using ProtoObject;
using cfg.common;

namespace Model;

public class TowerLayerInfo : IParameterData
{
	public int towerId;

	public int layerId;

	private bool _isPassed;

	private bool _hasGainFirstReward;

	private TowerFloor _layerCfg;

	private WorldTowerLayerInfo _worldLayerInfo;

	public TowerLayerInfo(int towerId, int layerId, UserTowerLayerInfo serverData = null)
	{
		this.towerId = towerId;
		this.layerId = layerId;
		_isPassed = serverData?.Pass ?? false;
		_hasGainFirstReward = serverData?.HasGainFirstReward ?? false;
		_layerCfg = PbConfigManager.GetTables().TbTowerFloor.Get(this.layerId);
	}

	public bool HasCfg()
	{
		return _layerCfg != null;
	}

	public TowerFloor GetLayerCfg()
	{
		return _layerCfg;
	}

	public bool IsChallengeOnce()
	{
		if (_layerCfg.FloorType != 0)
		{
			return _layerCfg.FloorType == 2;
		}
		return false;
	}

	public bool IsPassed()
	{
		return ModelFacade4Lobby.GetModel<ModelTower>().IsLayerPassed(towerId, layerId);
	}

	public void SetPassed(bool passStatus)
	{
		_isPassed = passStatus;
	}

	public int GetPreOrder()
	{
		if (_layerCfg.FloorNum <= 0)
		{
			return -1;
		}
		return _layerCfg.FloorNum - 1;
	}

	public Dictionary<int, List<int>> GetEnemyShowList()
	{
		if (_layerCfg.MonsterIcon == null || _layerCfg.MonsterIcon.Length == 0)
		{
			return null;
		}
		Dictionary<int, List<int>> dictionary = CollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Get();
		for (int i = 0; i < _layerCfg.MonsterIcon.Length; i++)
		{
			int[] array = _layerCfg.MonsterIcon[i];
			if (!dictionary.ContainsKey(array[1]))
			{
				dictionary.set_Item(array[1], new List<int>());
			}
			dictionary.get_Item(array[1]).Add(array[0]);
		}
		return dictionary;
	}

	public List<int> GetEnemyList()
	{
		if (_layerCfg.MonsterShow == null || _layerCfg.MonsterShow.Length == 0)
		{
			return null;
		}
		List<int> list = CollectionPool<List<int>, int>.Get();
		int[] monsterShow = _layerCfg.MonsterShow;
		foreach (int item in monsterShow)
		{
			list.Add(item);
		}
		list.Sort(SortMonster);
		return list;
	}

	public bool HasCondition()
	{
		return _layerCfg.Condition.Length != 0;
	}

	public int[][] GetPassCondition()
	{
		if (_layerCfg.Condition.Length == 0)
		{
			return null;
		}
		return _layerCfg.Condition;
	}

	public List<TowerRewardInfo> GetPassRewardList()
	{
		List<TowerRewardInfo> list = CollectionPool<List<TowerRewardInfo>, TowerRewardInfo>.Get();
		foreach (KeyValuePair<int, int> item3 in _layerCfg.BossRewardShow)
		{
			TowerRewardInfo item = default;
			item.itemInfo = default;
			item.itemInfo.id = (uint)item3.Key;
			item.rank = 0;
			item.itemInfo.count = item3.Value;
			item.isBoss = true;
			list.Add(item);
		}
		int[][] gRewardShow = _layerCfg.GRewardShow;
		foreach (int[] array in gRewardShow)
		{
			TowerRewardInfo item2 = default;
			item2.itemInfo = default;
			item2.itemInfo.id = (uint)array[0];
			item2.rank = array[1];
			item2.itemInfo.count = array[2];
			item2.isBoss = false;
			list.Add(item2);
		}
		list.Sort(SortReward);
		return list;
	}

	private int SortReward(TowerRewardInfo a_reward, TowerRewardInfo b_reward)
	{
		if (a_reward.isBoss == b_reward.isBoss)
		{
			return (int)(a_reward.itemInfo.id - b_reward.itemInfo.id);
		}
		if (a_reward.isBoss || b_reward.isBoss)
		{
			if (!a_reward.isBoss)
			{
				return 1;
			}
			return -1;
		}
		if (a_reward.rank == b_reward.rank)
		{
			return (int)(a_reward.itemInfo.id - b_reward.itemInfo.id);
		}
		return b_reward.rank - a_reward.rank;
	}

	public void SetWorldLayerInfo(WorldTowerLayerInfo worldLayerInfo)
	{
		_worldLayerInfo = worldLayerInfo;
		Signals.Get<TowerLayerWorldInfoUpdated>().Dispatch(layerId);
	}

	public WorldTowerLayerInfo GetWorldLayerInfo()
	{
		return _worldLayerInfo;
	}

	private int SortMonster(int a_id, int b_id)
	{
		MonsterInstance monsterInstance = PbConfigManager.GetTables().TbMonsterInstance.Get(a_id);
		MonsterInstance monsterInstance2 = PbConfigManager.GetTables().TbMonsterInstance.Get(b_id);
		if (monsterInstance == null || monsterInstance2 == null)
		{
			return 0;
		}
		if (monsterInstance.LevelType == monsterInstance2.LevelType)
		{
			return a_id - b_id;
		}
		return monsterInstance2.LevelType - monsterInstance.LevelType;
	}
}
