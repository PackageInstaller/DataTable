using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;

namespace CustomGamePlay;

public class ClientMonsterLineBuffChangeNotifyReliableSystem : ClientProcessReliableMsgBaseSystem<MonsterLineBuffChangeNotifyReliable>
{
	protected override bool ProcessSingleReliableMsg(MonsterLineBuffChangeNotifyReliable _msg)
	{
		World world = GetWorld();
		if (world == null)
		{
			return false;
		}
		MonsterLineEnhanceComponent singletonComponent = world.GetSingletonComponent<MonsterLineEnhanceComponent>(createNew: false);
		if (singletonComponent == null)
		{
			return false;
		}
		Dictionary<ETeam, List<MonsterLineEnhanceBuffData>> dictionary = CollectionPool<Dictionary<ETeam, List<MonsterLineEnhanceBuffData>>, KeyValuePair<ETeam, List<MonsterLineEnhanceBuffData>>>.Get();
		foreach (MonsterLineEnhanceBuffData teamMonsterBuffDatum in _msg.TeamMonsterBuffData)
		{
			if (dictionary.TryGetValue(teamMonsterBuffDatum.teamId, out var value))
			{
				value.Add(teamMonsterBuffDatum);
				continue;
			}
			List<MonsterLineEnhanceBuffData> list = CollectionPool<List<MonsterLineEnhanceBuffData>, MonsterLineEnhanceBuffData>.Get();
			list.Add(teamMonsterBuffDatum);
			dictionary.Add(teamMonsterBuffDatum.teamId, list);
		}
		foreach (KeyValuePair<ETeam, List<MonsterLineEnhanceBuffData>> item in dictionary)
		{
			ETeam key = item.Key;
			List<MonsterLineEnhanceBuffData> value2 = item.Value;
			if (!singletonComponent.SortedData.TryGetValue(key, out var value3))
			{
				DoAddNewTeamRecord(singletonComponent, key, value2);
				continue;
			}
			foreach (MonsterLineEnhanceBuffData item2 in value2)
			{
				if (!value3.TryGetValue(item2.itemType, out var _))
				{
					DoTeamAddNewBuff(singletonComponent, key, item2, value3);
				}
				else if (item2.count < 0)
				{
					DoTeamRemoveBuff(singletonComponent, key, item2, value3);
				}
				else
				{
					DoTeamUpdateBuff(singletonComponent, key, item2, value3);
				}
			}
		}
		if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MonsterLineBuffPanelController"))
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("MonsterLineBuffPanelController");
		}
		Signals.Get<MonsterLineEnhanceBuffRefreshSignal>().Dispatch();
		foreach (List<MonsterLineEnhanceBuffData> value5 in dictionary.Values)
		{
			value5.Clear();
			CollectionPool<List<MonsterLineEnhanceBuffData>, MonsterLineEnhanceBuffData>.Release(value5);
		}
		dictionary.Clear();
		CollectionPool<Dictionary<ETeam, List<MonsterLineEnhanceBuffData>>, KeyValuePair<ETeam, List<MonsterLineEnhanceBuffData>>>.Release(dictionary);
		return true;
	}

	private void DoAddNewTeamRecord(MonsterLineEnhanceComponent _monsterLineEnhanceCom, ETeam _team, List<MonsterLineEnhanceBuffData> _dataList)
	{
		MonsterLineNextEnhanceBuff monsterLineNextEnhanceBuff = new MonsterLineNextEnhanceBuff();
		monsterLineNextEnhanceBuff.TeamId = _team;
		monsterLineNextEnhanceBuff.LineEnhanceBuffData.AddRange(_dataList);
		_monsterLineEnhanceCom.monsterLineNextEnhanceBuff.Add(monsterLineNextEnhanceBuff);
		Dictionary<int, MonsterLineEnhanceBuffData> dictionary = CollectionPool<Dictionary<int, MonsterLineEnhanceBuffData>, KeyValuePair<int, MonsterLineEnhanceBuffData>>.Get();
		_monsterLineEnhanceCom.SortedData.Add(_team, dictionary);
		foreach (MonsterLineEnhanceBuffData _data in _dataList)
		{
			if (_data.count >= 0)
			{
				int itemType = _data.itemType;
				if (!dictionary.ContainsKey(itemType))
				{
					dictionary.Add(itemType, _data);
				}
			}
		}
	}

	private void DoTeamAddNewBuff(MonsterLineEnhanceComponent _monsterLineEnhanceCom, ETeam _team, MonsterLineEnhanceBuffData _singleBuffData, Dictionary<int, MonsterLineEnhanceBuffData> _teamRecordDic)
	{
		if (_singleBuffData.count < 0)
		{
			return;
		}
		List<MonsterLineEnhanceBuffData> list = null;
		foreach (MonsterLineNextEnhanceBuff item in _monsterLineEnhanceCom.monsterLineNextEnhanceBuff)
		{
			if (item.TeamId == _team)
			{
				list = item.LineEnhanceBuffData;
				break;
			}
		}
		if (list != null)
		{
			list.Add(_singleBuffData);
			_teamRecordDic.Add(_singleBuffData.itemType, _singleBuffData);
		}
	}

	private void DoTeamRemoveBuff(MonsterLineEnhanceComponent _monsterLineEnhanceCom, ETeam _team, MonsterLineEnhanceBuffData _singleBuffData, Dictionary<int, MonsterLineEnhanceBuffData> _teamRecordDic)
	{
		List<MonsterLineEnhanceBuffData> list = null;
		foreach (MonsterLineNextEnhanceBuff item in _monsterLineEnhanceCom.monsterLineNextEnhanceBuff)
		{
			if (item.TeamId == _team)
			{
				list = item.LineEnhanceBuffData;
				break;
			}
		}
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).buffId == _singleBuffData.buffId)
			{
				list.RemoveAt(i);
				break;
			}
		}
		_teamRecordDic.Remove(_singleBuffData.itemType);
	}

	private void DoTeamUpdateBuff(MonsterLineEnhanceComponent _monsterLineEnhanceCom, ETeam _team, MonsterLineEnhanceBuffData _singleBuffData, Dictionary<int, MonsterLineEnhanceBuffData> _teamRecordDic)
	{
		List<MonsterLineEnhanceBuffData> list = null;
		foreach (MonsterLineNextEnhanceBuff item in _monsterLineEnhanceCom.monsterLineNextEnhanceBuff)
		{
			if (item.TeamId == _team)
			{
				list = item.LineEnhanceBuffData;
				break;
			}
		}
		if (list == null)
		{
			return;
		}
		MonsterLineEnhanceBuffData value = new MonsterLineEnhanceBuffData
		{
			buffId = _singleBuffData.buffId,
			count = _singleBuffData.count,
			maxCount = _singleBuffData.maxCount,
			itemType = _singleBuffData.itemType
		};
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).buffId == _singleBuffData.buffId)
			{
				list.set_Item(i, value);
				break;
			}
		}
		_teamRecordDic.set_Item(_singleBuffData.itemType, value);
	}
}
