using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service.Map;

public class RandomEnemyGroupSync : EnemyGroupSync
{
	private ETimePeriod m_lockTimePeriod;

	public Dictionary<uint, int> RandomResults { get; private set; }

	public override void OnReset()
	{
		base.OnReset();
		RandomResults?.Clear();
		RandomResults = null;
		m_lockTimePeriod = ETimePeriod.None;
	}

	public override void GenDefault()
	{
		base.GenDefault();
		RandomResults?.Clear();
		RandomResults = null;
		m_lockTimePeriod = ETimePeriod.None;
	}

	public override void ParseExpand(WorldObj.ExpandData expandData)
	{
		VisibleEnemies = new List<int>();
		RandomResults = new Dictionary<uint, int>();
		WorldObj.RandomBattleGroup randomBattleGroup = expandData.randomBattleGroup;
		if (randomBattleGroup == null || randomBattleGroup.worldIndexes == null)
		{
			string arg = ((randomBattleGroup != null && randomBattleGroup.worldIndexes != null) ? "Null" : "Not Null");
			MJLog.LogError("[服务器下发怪物组数据为空] 随机怪物组 battleGroup : {0} ; worldIndexes : {1} WorldMapId : {2} MapId : {3}", randomBattleGroup, arg, worldMapId, mapId);
			return;
		}
		for (int i = 0; i < randomBattleGroup.worldIndexes.Length; i++)
		{
			VisibleEnemies.Add((int)randomBattleGroup.worldIndexes[i]);
		}
		List<WorldObj.RandomBattleGroup.GroupWithType> randomGroups = randomBattleGroup.randomGroups;
		if (randomGroups != null)
		{
			for (int j = 0; j < randomGroups.Count; j++)
			{
				WorldObj.RandomBattleGroup.GroupWithType groupWithType = randomGroups.get_Item(j);
				if (RandomResults.ContainsKey(groupWithType.type))
				{
					MJLog.LogError("RandomResults for group {0} has already been added. Wrong group id: {1}", groupWithType.type, groupWithType.groupId);
				}
				RandomResults.set_Item(groupWithType.type, (int)groupWithType.groupId);
			}
		}
		SpecialIndex = (int)randomBattleGroup.specialIndex;
		SpecialType = (int)randomBattleGroup.specialType;
		SpecialValue = (int)randomBattleGroup.color;
		ColorfulId = (int)randomBattleGroup.colorful;
		TDWorldmap data = TDWorldmapTable.GetData(worldMapId, mapId);
		if (data != null && data.referObject)
		{
			return;
		}
		bool flag = true;
		if (SpecialType != 0)
		{
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSpecialMonsterDataAdd, VarList.Get() < worldMapId);
			flag = false;
		}
		if (data != null && data.expandParams.ContainsKey("specialRandomBornPos"))
		{
			AzurWorld.service.map.MarkObjectActiveState(worldMapId, isActive: true);
			if (flag)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnSpecialMonsterDataAdd, VarList.Get() < worldMapId);
			}
		}
	}

	public int RandomEnemyGroupId()
	{
		int result = 0;
		bool flag = ((m_lockTimePeriod != ETimePeriod.None) ? m_lockTimePeriod : GameTime.GetServerPeriod()) < ETimePeriod.Evening;
		foreach (uint key in RandomResults.Keys)
		{
			if (flag)
			{
				if (AppearCondition.CanAppearAtDaytime(key))
				{
					result = RandomResults.get_Item(key);
					break;
				}
			}
			else if (AppearCondition.CanAppearAtNight(key))
			{
				result = RandomResults.get_Item(key);
				break;
			}
		}
		return result;
	}

	public void LockGameTimePeriod()
	{
		m_lockTimePeriod = GameTime.GetServerPeriod();
	}

	public void UnlockGameTimePeriod()
	{
		m_lockTimePeriod = ETimePeriod.None;
	}
}
