using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.GameModules.PlayerModule.DataCache;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.UI;
using HttpProto;

namespace GameLogic.GameModules.MessageModule;

public class ActivityCharacterManager : IDisposable
{
	public static readonly int CROSS_DAY_HOUR = GlobalConfig.Get(GlobalConfigKey.GLOBAL_CONFIG_ALL_DAY_REFRESH_TIME);

	private Dictionary<int, List<int>> _dictIndexTable = new Dictionary<int, List<int>>();

	private Dictionary<int, CommonActivityData> _dictActivityPool = new Dictionary<int, CommonActivityData>();

	private List<int> _listRecord = new List<int>();

	private Dictionary<int, GameData_Item> _dictCoin = new Dictionary<int, GameData_Item>();

	private Dictionary<int, (GameData_Item, int)> _dictTicket = new Dictionary<int, (GameData_Item, int)>();

	public void Init()
	{
		_listRecord.Clear();
		InitLocalData();
		_dictCoin.Clear();
		string[] array = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_ACTIVITY_COIN).Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(";");
			if (array2.Length < 2)
			{
				continue;
			}
			int.TryParse(array2[0], out var result);
			int.TryParse(array2[1], out var result2);
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(result2);
			if (data != null)
			{
				if (!_dictCoin.ContainsKey(result))
				{
					_dictCoin.Add(result, data);
				}
				else
				{
					_dictCoin.set_Item(result, data);
				}
			}
		}
		string[] array3 = GlobalConfig.GetStr(GlobalConfigKey.GLOBAL_CONFIG_ACTIVITY_TICKET).Split('|');
		for (int j = 0; j < array3.Length; j++)
		{
			string[] array4 = array3[j].Split(";");
			if (array4.Length < 2)
			{
				continue;
			}
			int.TryParse(array4[0], out var result3);
			int.TryParse(array4[1], out var result4);
			GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(result4);
			if (data2 != null)
			{
				if (!_dictTicket.ContainsKey(result3))
				{
					_dictTicket.Add(result3, (data2, 0));
				}
				else
				{
					_dictTicket.set_Item(result3, (data2, 0));
				}
			}
		}
		foreach (KeyValuePair<int, List<int>> item in _dictIndexTable)
		{
			_dictActivityPool.TryGetValue(item.Key, out var value);
			if (value != null && value.csvData != null && value.IsOpen && value.csvData.subType == 1002)
			{
				InitActivitySupModel(value.csvData.ID);
				break;
			}
		}
		foreach (KeyValuePair<int, List<int>> item2 in _dictIndexTable)
		{
			_dictActivityPool.TryGetValue(item2.Key, out var value2);
			if (value2 != null && value2.csvData != null && value2.IsOpen && value2.csvData.subType == 1001)
			{
				InitActivityModel(value2.csvData.ID);
				break;
			}
		}
	}

	public void Update()
	{
		bool flag = false;
		foreach (KeyValuePair<int, List<int>> item in _dictIndexTable)
		{
			_dictActivityPool.TryGetValue(item.Key, out var value);
			if (value != null && value.csvData != null && value.IsOpen)
			{
				flag = true;
				if (!_listRecord.Contains(value.csvData.ID))
				{
					_listRecord.Add(value.csvData.ID);
					Singleton<SignalManager>.Get().Find<Signal_ActivityCharacter_Activate>()?.Invoke(value, active: true);
				}
			}
		}
		foreach (KeyValuePair<int, List<int>> item2 in _dictIndexTable)
		{
			_dictActivityPool.TryGetValue(item2.Key, out var value2);
			if (value2 != null && value2.csvData != null && value2.IsExpired && _listRecord.Contains(value2.csvData.ID))
			{
				_listRecord.Remove(value2.csvData.ID);
				Singleton<SignalManager>.Get().Find<Signal_ActivityCharacter_ActivityEnd>()?.Invoke(value2);
			}
		}
		if (!flag)
		{
			Singleton<SignalManager>.Get().Find<Signal_ActivityCharacter_Activate>()?.Invoke(null, active: false);
		}
	}

	public void Dispose()
	{
		ClearUp();
		_listRecord.Clear();
	}

	public void GotoActivityMain(int activityId)
	{
		if (IsActivityProcessing(activityId))
		{
			InitActivityModel(activityId);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivityCharacter });
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_DailyDungeonNotOpen"));
		}
	}

	public void GotoActivityMainSup(int activityId)
	{
		if (IsActivityProcessing(activityId))
		{
			InitActivitySupModel(activityId);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_ActivityCharacterSup });
		}
		else
		{
			CommonUI.ShowFloatText(Localization.Get("UI_DailyDungeonNotOpen"));
		}
	}

	public bool IsActivityProcessing(int activityId)
	{
		if (_dictActivityPool.ContainsKey(activityId))
		{
			return _dictActivityPool.get_Item(activityId).IsOpen;
		}
		return false;
	}

	public bool IsActivityExpired(int activityId)
	{
		if (_dictActivityPool.ContainsKey(activityId))
		{
			return _dictActivityPool.get_Item(activityId).IsExpired;
		}
		return false;
	}

	public bool IsInActivity(int parentId, int childId)
	{
		bool result = false;
		if (_dictIndexTable.ContainsKey(parentId))
		{
			if (parentId == childId)
			{
				result = true;
			}
			else
			{
				List<int> list = _dictIndexTable.get_Item(parentId);
				if (list != null && list.Contains(childId))
				{
					result = true;
				}
			}
		}
		return result;
	}

	public (bool drop, int actId) IsExtraDrop()
	{
		bool flag = false;
		int item = 0;
		foreach (KeyValuePair<int, CommonActivityData> item2 in _dictActivityPool)
		{
			if (item2.Value != null && item2.Value.csvData.type == 42)
			{
				flag = IsActivityProcessing(item2.Value.csvData.ID);
				foreach (KeyValuePair<int, List<int>> item3 in _dictIndexTable)
				{
					if (item3.Value.Contains(item2.Value.csvData.ID))
					{
						item = item3.Key;
						break;
					}
				}
			}
			if (flag)
			{
				break;
			}
		}
		return (drop: flag, actId: item);
	}

	public CommonActivityData GetActivity(int activityId)
	{
		CommonActivityData result = null;
		if (_dictActivityPool.ContainsKey(activityId) && _dictActivityPool.get_Item(activityId) != null && _dictActivityPool.get_Item(activityId).csvData != null)
		{
			result = _dictActivityPool.get_Item(activityId);
		}
		return result;
	}

	public List<CommonActivityData> GetAllMainActivity()
	{
		List<CommonActivityData> list = new List<CommonActivityData>();
		foreach (KeyValuePair<int, List<int>> item in _dictIndexTable)
		{
			_dictActivityPool.TryGetValue(item.Key, out var value);
			if (value != null && value.csvData != null && value.IsOpen)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public CommonActivityData GetMainActivity(int activityId)
	{
		CommonActivityData result = null;
		foreach (int key in _dictIndexTable.Keys)
		{
			if (IsInActivity(key, activityId))
			{
				result = GetActivity(key);
				break;
			}
		}
		return result;
	}

	public CommonActivityData GetDungeonActivity(int activityId)
	{
		CommonActivityData result = null;
		if (_dictIndexTable.ContainsKey(activityId))
		{
			if (_dictActivityPool.ContainsKey(activityId) && _dictActivityPool.get_Item(activityId) != null && _dictActivityPool.get_Item(activityId).csvData != null && _dictActivityPool.get_Item(activityId).csvData.subType == 1011)
			{
				result = _dictActivityPool.get_Item(activityId);
			}
			else
			{
				List<int> list = _dictIndexTable.get_Item(activityId);
				if (list != null)
				{
					for (int i = 0; i < list.Count; i++)
					{
						if (_dictActivityPool.ContainsKey(list.get_Item(i)))
						{
							CommonActivityData commonActivityData = _dictActivityPool.get_Item(list.get_Item(i));
							if (commonActivityData != null && commonActivityData.csvData != null && commonActivityData.csvData.subType == 1011)
							{
								result = commonActivityData;
								break;
							}
						}
					}
				}
			}
		}
		return result;
	}

	public (CSV_shopType, CommonActivityData) GetActivityShopType(int activityId)
	{
		CSV_shopType cSV_shopType = null;
		CommonActivityData item = null;
		if (_dictIndexTable.ContainsKey(activityId))
		{
			List<int> list = _dictIndexTable.get_Item(activityId);
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (!_dictActivityPool.ContainsKey(list.get_Item(i)))
					{
						continue;
					}
					CommonActivityData commonActivityData = _dictActivityPool.get_Item(list.get_Item(i));
					if (commonActivityData != null && commonActivityData.csvData != null && commonActivityData.csvData.shop > 0)
					{
						cSV_shopType = ClientCsvCacheSystem.Get_shopType(commonActivityData.csvData.shop);
						if (cSV_shopType != null)
						{
							item = commonActivityData;
							break;
						}
					}
				}
			}
		}
		return (cSV_shopType, item);
	}

	public CommonActivityData GetCollectionActivity(int activityId)
	{
		CommonActivityData result = null;
		if (_dictIndexTable.ContainsKey(activityId))
		{
			if (_dictActivityPool.ContainsKey(activityId) && _dictActivityPool.get_Item(activityId) != null && _dictActivityPool.get_Item(activityId).csvData != null && _dictActivityPool.get_Item(activityId).csvData.type == 61)
			{
				result = _dictActivityPool.get_Item(activityId);
			}
			else
			{
				List<int> list = _dictIndexTable.get_Item(activityId);
				if (list != null)
				{
					for (int i = 0; i < list.Count; i++)
					{
						if (_dictActivityPool.ContainsKey(list.get_Item(i)))
						{
							CommonActivityData commonActivityData = _dictActivityPool.get_Item(list.get_Item(i));
							if (commonActivityData != null && commonActivityData.csvData != null && commonActivityData.csvData.type == 61)
							{
								result = commonActivityData;
								break;
							}
						}
					}
				}
			}
		}
		return result;
	}

	public CommonActivityData GetBossFightActivity(int activityId)
	{
		CommonActivityData result = null;
		if (_dictIndexTable.ContainsKey(activityId))
		{
			if (_dictActivityPool.ContainsKey(activityId) && _dictActivityPool.get_Item(activityId) != null && _dictActivityPool.get_Item(activityId).csvData != null && _dictActivityPool.get_Item(activityId).csvData.type == 71)
			{
				result = _dictActivityPool.get_Item(activityId);
			}
			else
			{
				List<int> list = _dictIndexTable.get_Item(activityId);
				if (list != null)
				{
					for (int i = 0; i < list.Count; i++)
					{
						if (_dictActivityPool.ContainsKey(list.get_Item(i)))
						{
							CommonActivityData commonActivityData = _dictActivityPool.get_Item(list.get_Item(i));
							if (commonActivityData != null && commonActivityData.csvData != null && commonActivityData.csvData.type == 71)
							{
								result = commonActivityData;
								break;
							}
						}
					}
				}
			}
		}
		return result;
	}

	public CommonActivityData GetExploreActivity(int activityId)
	{
		CommonActivityData result = null;
		if (_dictIndexTable.ContainsKey(activityId))
		{
			if (_dictActivityPool.ContainsKey(activityId) && _dictActivityPool.get_Item(activityId) != null && _dictActivityPool.get_Item(activityId).csvData != null && _dictActivityPool.get_Item(activityId).csvData.type == 81)
			{
				result = _dictActivityPool.get_Item(activityId);
			}
			else
			{
				List<int> list = _dictIndexTable.get_Item(activityId);
				if (list != null)
				{
					for (int i = 0; i < list.Count; i++)
					{
						if (_dictActivityPool.ContainsKey(list.get_Item(i)))
						{
							CommonActivityData commonActivityData = _dictActivityPool.get_Item(list.get_Item(i));
							if (commonActivityData != null && commonActivityData.csvData != null && commonActivityData.csvData.type == 81)
							{
								result = commonActivityData;
								break;
							}
						}
					}
				}
			}
		}
		return result;
	}

	public CommonActivityData GetGachaActivity(int activityId)
	{
		CommonActivityData result = null;
		if (_dictIndexTable.ContainsKey(activityId))
		{
			if (_dictActivityPool.ContainsKey(activityId) && _dictActivityPool.get_Item(activityId) != null && _dictActivityPool.get_Item(activityId).csvData != null && _dictActivityPool.get_Item(activityId).csvData.type == 91)
			{
				result = _dictActivityPool.get_Item(activityId);
			}
			else
			{
				List<int> list = _dictIndexTable.get_Item(activityId);
				if (list != null)
				{
					for (int i = 0; i < list.Count; i++)
					{
						if (_dictActivityPool.ContainsKey(list.get_Item(i)))
						{
							CommonActivityData commonActivityData = _dictActivityPool.get_Item(list.get_Item(i));
							if (commonActivityData != null && commonActivityData.csvData != null && commonActivityData.csvData.type == 91)
							{
								result = commonActivityData;
								break;
							}
						}
					}
				}
			}
		}
		return result;
	}

	public CommonActivityData GetTaskActivity(int activityId)
	{
		CommonActivityData result = null;
		int num = 0;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_TaskActivity> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if (Singleton<ActivityCharacterManager>.Get().IsInActivity(activityId, dataList.get_Item(i).activity_id))
			{
				num = dataList.get_Item(i).activity_id;
				break;
			}
		}
		if (num > 0 && _dictActivityPool.ContainsKey(num))
		{
			result = _dictActivityPool.get_Item(num);
		}
		return result;
	}

	public CommonActivityData GetCommonActivityData(int activityId)
	{
		if (_dictActivityPool.ContainsKey(activityId))
		{
			return _dictActivityPool.get_Item(activityId);
		}
		return null;
	}

	public List<CommonActivityData> GetAllBossFightActivity()
	{
		List<CommonActivityData> list = new List<CommonActivityData>();
		foreach (CommonActivityData value in _dictActivityPool.Values)
		{
			if (value != null && value.csvData != null && value.csvData.type == 71)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public GameData_Item GetActCoin(int actId)
	{
		GameData_Item result = null;
		if (_dictCoin.ContainsKey(actId))
		{
			result = _dictCoin.get_Item(actId);
		}
		return result;
	}

	public (GameData_Item, int) GetActTicket(int actId)
	{
		(GameData_Item, int) result = (null, 0);
		if (_dictTicket.ContainsKey(actId))
		{
			return _dictTicket.get_Item(actId);
		}
		return result;
	}

	public void IncreaseActTicket(int actId, int increase)
	{
		if (_dictTicket.ContainsKey(actId))
		{
			var (item, num) = _dictTicket.get_Item(actId);
			_dictTicket.set_Item(actId, (item, num + increase));
		}
		else
		{
			_dictTicket.Add(actId, (null, increase));
		}
		Singleton<SignalManager>.Get().Find<Signal_Item__TicketChange>()?.Invoke(actId);
	}

	public void UpdateActTicket(int actId, int update)
	{
		if (_dictTicket.ContainsKey(actId))
		{
			GameData_Item item = _dictTicket.get_Item(actId).Item1;
			_dictTicket.set_Item(actId, (item, update));
		}
		else
		{
			_dictTicket.Add(actId, (null, update));
		}
		Singleton<SignalManager>.Get().Find<Signal_Item__TicketChange>()?.Invoke(actId);
	}

	public void DecreaseActCoin(int actId, int decrease)
	{
		GameData_Item item = null;
		int num = 0;
		if (_dictTicket.ContainsKey(actId))
		{
			(item, num) = _dictTicket.get_Item(actId);
			_dictTicket.set_Item(actId, (item, Math.Max(0, num - decrease)));
		}
		else
		{
			_dictTicket.Add(actId, (item, Math.Max(0, num - decrease)));
		}
	}

	public void Proto_ActivityTickets(List<int> actIds, Action success, Action fail)
	{
		string url = Proto_CharacterActivity_GetTickets.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_CharacterActivity_GetTickets proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				ProtoData_CharacterActivity_Tickets[] dATA = proto.DATA;
				if (dATA != null)
				{
					for (int i = 0; i < dATA.Length; i++)
					{
						UpdateActTicket(dATA[i].activityId, dATA[i].point);
					}
				}
				success?.Invoke();
			}
			else
			{
				fail?.Invoke();
				Debug.LogError("Response error: " + errorOrText);
			}
		}, actIds);
	}

	public void Proto_GetBossRank(int actId, int dungeonId, int count, Action<ProtoData_Boss_Rank> success, Action fail)
	{
		string url = Proto_CharacterActivity_Boss_Rank.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_CharacterActivity_Boss_Rank proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				success?.Invoke(proto.DATA);
			}
			else
			{
				fail?.Invoke();
				Debug.LogError("Response error: " + errorOrText);
			}
		}, actId, dungeonId, count);
	}

	public void Proto_ActivityGacha_Info(int poolId, Action<ProtoData_ActivityGacha_PoolInfo[]> success, Action fail)
	{
		List<int> listPoolId = new List<int> { poolId };
		Proto_ActivityGacha_Info(listPoolId, success, fail);
	}

	public void Proto_ActivityGacha_Info(List<int> listPoolId, Action<ProtoData_ActivityGacha_PoolInfo[]> success, Action fail)
	{
		string url = HttpProto.Proto_ActivityGacha_Info.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ActivityGacha_Info proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				success?.Invoke(proto.DATA);
			}
			else
			{
				fail?.Invoke();
				Debug.LogError("Response error: " + errorOrText);
			}
		}, listPoolId);
	}

	public void Proto_ActivityGacha_Start(int poolId, int count, Action<ProtoData_Item[], ProtoData_ActivityGacha_PoolInfo> success, Action fail)
	{
		string url = HttpProto.Proto_ActivityGacha_Start.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ActivityGacha_Start proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto.DATA.addItemList != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.addItemList);
				}
				if (proto.DATA.useItemList != null)
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numDecrease(proto.DATA.useItemList);
				}
				success?.Invoke(proto.DATA.addItemList, proto.DATA.info);
			}
			else
			{
				fail?.Invoke();
				Debug.LogError("Response error: " + errorOrText);
			}
		}, poolId, count);
	}

	private void InitLocalData()
	{
		ClearUp();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_Activity> dataList);
		for (int i = 0; i < dataList.Count; i++)
		{
			if ((dataList.get_Item(i).subType != 1001 && dataList.get_Item(i).subType != 1002 && dataList.get_Item(i).subType != 1011 && dataList.get_Item(i).subType != 1021 && dataList.get_Item(i).subType != 1022 && dataList.get_Item(i).subType != 1031 && dataList.get_Item(i).subType != 1041 && dataList.get_Item(i).subType != 1051 && dataList.get_Item(i).subType != 1061 && dataList.get_Item(i).subType != 1071 && dataList.get_Item(i).subType != 1081 && dataList.get_Item(i).subType != 1091) || string.IsNullOrEmpty(dataList.get_Item(i).subActivitys))
			{
				continue;
			}
			if (!_dictIndexTable.ContainsKey(dataList.get_Item(i).ID))
			{
				_dictIndexTable.Add(dataList.get_Item(i).ID, new List<int>());
			}
			List<int> list = _dictIndexTable.get_Item(dataList.get_Item(i).ID);
			string[] array = dataList.get_Item(i).subActivitys.Split("|");
			for (int j = 0; j < array.Length; j++)
			{
				int.TryParse(array[j], out var result);
				if (result > 0)
				{
					list.Add(result);
				}
			}
		}
		if (!MonoSingleton<UIControllerMgr>.Valid())
		{
			return;
		}
		Ctrl_ActivityEntrance controller = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>();
		foreach (KeyValuePair<int, List<int>> item in _dictIndexTable)
		{
			GameData_Activity data = Singleton<DataHub>.Get().GetData<GameData_Activity>(item.Key);
			if (data != null)
			{
				if (_dictActivityPool.ContainsKey(item.Key))
				{
					_dictActivityPool.set_Item(item.Key, controller.GetActivatedData(data.ID));
				}
				else
				{
					_dictActivityPool.Add(item.Key, controller.GetActivatedData(data.ID));
				}
			}
			if (item.Value == null)
			{
				continue;
			}
			for (int k = 0; k < item.Value.Count; k++)
			{
				int num = item.Value.get_Item(k);
				data = Singleton<DataHub>.Get().GetData<GameData_Activity>(num);
				if (data != null)
				{
					if (_dictActivityPool.ContainsKey(num))
					{
						_dictActivityPool.set_Item(num, controller.GetActivatedData(data.ID));
					}
					else
					{
						_dictActivityPool.Add(num, controller.GetActivatedData(data.ID));
					}
				}
			}
		}
	}

	private void InitActivityModel(int activityId)
	{
		Singleton<DataModelManager>.Get().GetModel<ActivityCharacterModel>().ActivityId = activityId;
		Singleton<DataModelManager>.Get().GetModel<ActivityCharacterShopModel>().SetActivityId(activityId);
		ActivityCharacterTaskModel model = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterTaskModel>();
		model.ActivityId = activityId;
		model.InitTaskData(null);
		Singleton<DataModelManager>.Get().GetModel<ActivityBossModel>().InitData(activityId);
	}

	private void InitActivitySupModel(int activityId)
	{
		Singleton<DataModelManager>.Get().GetModel<ActivityCharacterSupModel>().ActivityId = activityId;
		Singleton<DataModelManager>.Get().GetModel<ActivityCharacterShopSupModel>().SetActivityId(activityId);
		ActivityCharacterTaskSupModel model = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterTaskSupModel>();
		Ctrl_ActivityCharacterTaskSup ctrlTask = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityCharacterTaskSup>();
		model.ActivityId = activityId;
		model.InitTaskData(() =>
		{
			ctrlTask.Proto_RequestDailyProgState(() =>
			{
				ctrlTask.Proto_RequestFinishRewardState(null);
			});
		});
		Singleton<DataModelManager>.Get().GetModel<ActivityBossSupModel>().InitData(activityId);
		Singleton<DataModelManager>.Get().GetModel<ActivityExploreSupModel>().InitData(activityId);
		Singleton<DataModelManager>.Get().GetModel<ActivityGachaModel>().InitData(activityId);
	}

	private void InitServerData()
	{
		string url = Proto_ActivityInfo.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_ActivityInfo proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (proto.DATA != null)
				{
					_ = proto.DATA.newUserTask;
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		});
	}

	private bool CheckIsNextDay(long time)
	{
		DateTime serverTime_dt = Misc.GetServerTime_dt();
		long num = (long)(serverTime_dt.AddHours(CROSS_DAY_HOUR) - Misc.LocalDateTime197011()).TotalSeconds;
		long num2 = (long)(serverTime_dt.AddHours(CROSS_DAY_HOUR) - Misc.LocalDateTime197011()).TotalSeconds;
		long num3 = (long)(serverTime_dt.AddHours(CROSS_DAY_HOUR - 24) - Misc.LocalDateTime197011()).TotalSeconds;
		if (time > num || (time < num2 && time > num3))
		{
			return true;
		}
		return false;
	}

	private void ClearUp()
	{
		foreach (KeyValuePair<int, List<int>> item in _dictIndexTable)
		{
			if (item.Value != null)
			{
				item.Value.Clear();
			}
		}
		_dictIndexTable.Clear();
		_dictActivityPool.Clear();
	}
}
