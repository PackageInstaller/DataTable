using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using HttpProto;
using UnityEngine;

namespace GameLogic.Model;

public class ActivityGachaModel : IDataModel
{
	private CommonActivityData _activity;

	private Dictionary<int, List<GameData_ActivityGachaItem>> _dictItemList = new Dictionary<int, List<GameData_ActivityGachaItem>>();

	private Dictionary<int, int> _dictGachaStock = new Dictionary<int, int>();

	public CommonActivityData Activity => _activity;

	public void InitData(int activityId)
	{
		_dictItemList.Clear();
		_dictGachaStock.Clear();
		_activity = Singleton<ActivityCharacterManager>.Get().GetGachaActivity(activityId);
		Singleton<DataHub>.Get().GetDataList(out List<GameData_ActivityGachaItem> dataList);
		if (dataList == null || _activity == null)
		{
			return;
		}
		for (int i = 0; i < dataList.Count; i++)
		{
			if (dataList.get_Item(i).activityId == _activity.csvData.ID)
			{
				if (_dictItemList.ContainsKey(dataList.get_Item(i).poolId))
				{
					_dictItemList.get_Item(dataList.get_Item(i).poolId).Add(dataList.get_Item(i));
					continue;
				}
				_dictItemList.Add(dataList.get_Item(i).poolId, new List<GameData_ActivityGachaItem> { dataList.get_Item(i) });
			}
		}
	}

	public void UpdateGachaStock(ProtoData_ActivityGacha_PoolInfo poolHistory)
	{
		if (poolHistory == null || _dictGachaStock == null)
		{
			return;
		}
		GameData_ActivityGachaPool currentPool = GetCurrentPool();
		if (currentPool == null || currentPool.ID != poolHistory.id || poolHistory == null || poolHistory.history == null)
		{
			return;
		}
		for (int i = 0; i < poolHistory.history.Length; i++)
		{
			ProtoData_ActivityGacha_History protoData_ActivityGacha_History = poolHistory.history[i];
			if (_dictGachaStock.ContainsKey(protoData_ActivityGacha_History.id))
			{
				_dictGachaStock.set_Item(protoData_ActivityGacha_History.id, protoData_ActivityGacha_History.count);
			}
			else
			{
				_dictGachaStock.Add(protoData_ActivityGacha_History.id, protoData_ActivityGacha_History.count);
			}
		}
	}

	public void UpdateGachaStock(ProtoData_ActivityGacha_PoolInfo[] poolHistory)
	{
		if (poolHistory == null || poolHistory.Length == 0 || _dictGachaStock == null)
		{
			return;
		}
		GameData_ActivityGachaPool currentPool = GetCurrentPool();
		if (currentPool == null)
		{
			return;
		}
		ProtoData_ActivityGacha_PoolInfo protoData_ActivityGacha_PoolInfo = null;
		for (int i = 0; i < poolHistory.Length; i++)
		{
			if (poolHistory[i].id == currentPool.ID)
			{
				protoData_ActivityGacha_PoolInfo = poolHistory[i];
				break;
			}
		}
		if (protoData_ActivityGacha_PoolInfo == null || protoData_ActivityGacha_PoolInfo.history == null)
		{
			return;
		}
		for (int j = 0; j < protoData_ActivityGacha_PoolInfo.history.Length; j++)
		{
			ProtoData_ActivityGacha_History protoData_ActivityGacha_History = protoData_ActivityGacha_PoolInfo.history[j];
			if (_dictGachaStock.ContainsKey(protoData_ActivityGacha_History.id))
			{
				_dictGachaStock.set_Item(protoData_ActivityGacha_History.id, protoData_ActivityGacha_History.count);
			}
			else
			{
				_dictGachaStock.Add(protoData_ActivityGacha_History.id, protoData_ActivityGacha_History.count);
			}
		}
	}

	public Dictionary<int, List<(GameData_ActivityGachaItem, int)>> GetCurrentItemDict()
	{
		Dictionary<int, List<(GameData_ActivityGachaItem, int)>> dictionary = new Dictionary<int, List<(GameData_ActivityGachaItem, int)>>();
		GameData_ActivityGachaPool currentPool = GetCurrentPool();
		if (currentPool != null && _dictItemList != null && _dictItemList.ContainsKey(currentPool.ID))
		{
			List<GameData_ActivityGachaItem> list = _dictItemList.get_Item(currentPool.ID);
			for (int i = 0; i < list.Count; i++)
			{
				int num = list.get_Item(i).pop_count;
				if (_dictGachaStock.ContainsKey(list.get_Item(i).ID))
				{
					num = Mathf.Max(0, num - _dictGachaStock.get_Item(list.get_Item(i).ID));
				}
				if (dictionary.ContainsKey(list.get_Item(i).rare))
				{
					dictionary.get_Item(list.get_Item(i).rare).Add((list.get_Item(i), num));
					continue;
				}
				dictionary.Add(list.get_Item(i).rare, new List<(GameData_ActivityGachaItem, int)> { (list.get_Item(i), num) });
			}
		}
		return dictionary;
	}

	public GameData_ActivityGachaPool GetCurrentPool()
	{
		int item = StartCheckPool(0).Item1;
		return Singleton<DataHub>.Get().GetData<GameData_ActivityGachaPool>(item);
	}

	private (int, bool) StartCheckPool(int prePool)
	{
		int num = 0;
		bool flag = false;
		if (_dictItemList != null)
		{
			foreach (int key in _dictItemList.Keys)
			{
				GameData_ActivityGachaPool data = Singleton<DataHub>.Get().GetData<GameData_ActivityGachaPool>(key);
				if (data != null && data.prePool == prePool)
				{
					flag = !CheckPoolCompleted(data.ID);
					num = data.ID;
					break;
				}
			}
		}
		if (!flag)
		{
			if (num > 0)
			{
				return StartCheckPool(num);
			}
			return (prePool, flag);
		}
		return (num, flag);
	}

	private bool CheckPoolCompleted(int poolId)
	{
		return false;
	}

	public void Reset()
	{
		_dictItemList.Clear();
		_dictGachaStock.Clear();
	}

	public void Dispose()
	{
		_dictItemList.Clear();
		_dictGachaStock.Clear();
	}
}
