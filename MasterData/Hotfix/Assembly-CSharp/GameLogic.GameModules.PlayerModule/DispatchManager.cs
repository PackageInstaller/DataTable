using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.PlayerModule;

public class DispatchManager : IDisposable
{
	private Dictionary<int, List<ProtoData_Dispatch_fullData>> _dictEntry = new Dictionary<int, List<ProtoData_Dispatch_fullData>>();

	private List<DispatchProcess> _listProcess = new List<DispatchProcess>();

	private List<VecInt2> _listTeamCountStage = new List<VecInt2>();

	private List<GameData_DispatchMake> _listMake = new List<GameData_DispatchMake>();

	private List<GameData_DispatchSeat> _listSeat = new List<GameData_DispatchSeat>();

	private List<int> _listShardRecord = new List<int>();

	private long _recoverAt;

	private int _apAt;

	private int _currentMinutes;

	public int MaxAP
	{
		get
		{
			int level = Singleton<PlayerManager>.Get().Master.Level;
			int num = 0;
			for (int i = 0; i < _listMake.Count; i++)
			{
				if (level >= _listMake.get_Item(i).playerLevel && num < _listMake.get_Item(i).apMax)
				{
					num = _listMake.get_Item(i).apMax;
				}
			}
			return num;
		}
	}

	public int AP { get; private set; }

	public int TeamCount { get; private set; }

	public int MaxTeamCount
	{
		get
		{
			int num = 0;
			int level = Singleton<PlayerManager>.Get().Master.Level;
			for (int i = 0; i < _listTeamCountStage.Count; i++)
			{
				if (level >= _listTeamCountStage.get_Item(i).x)
				{
					num = Mathf.Max(num, _listTeamCountStage.get_Item(i).y);
				}
			}
			return num;
		}
	}

	public int CurrentMinutes => _currentMinutes;

	private int _RecoverRate
	{
		get
		{
			int level = Singleton<PlayerManager>.Get().Master.Level;
			int result = 0;
			for (int i = 0; i < _listMake.Count; i++)
			{
				if (level >= _listMake.get_Item(i).playerLevel)
				{
					result = _listMake.get_Item(i).apRecovery;
					break;
				}
			}
			return result;
		}
	}

	private DispatchManager()
	{
		Singleton<DataHub>.Get().GetDataList(out _listSeat);
		Singleton<DataHub>.Get().GetDataList(out _listMake);
		if (_listMake != null)
		{
			_listMake.Sort((GameData_DispatchMake x, GameData_DispatchMake y) => x.playerLevel - y.playerLevel);
		}
		_listTeamCountStage.Clear();
		for (int num = 0; num < _listMake.Count; num++)
		{
			_listTeamCountStage.Add(new VecInt2(_listMake.get_Item(num).playerLevel, _listMake.get_Item(num).teamMax));
		}
	}

	public void Update()
	{
		long apiServerTimeSec = Singleton<GameOnlineManager>.Get().ApiServerTimeSec;
		bool flag = false;
		for (int num = _listProcess.Count - 1; num >= 0; num--)
		{
			if ((int)(apiServerTimeSec - _listProcess.get_Item(num).startAt) >= _listProcess.get_Item(num).time)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Dispatch_CanFinish>()?.Invoke(_listProcess.get_Item(num).id);
				if (GetEntryData(_listProcess.get_Item(num).id) != null)
				{
					flag = true;
				}
				_listProcess.RemoveAt(num);
			}
		}
		if (flag)
		{
			Singleton<SignalManager>.Get().Find<RedUpdate_Dispatch_RewardRed>()?.Invoke();
		}
		if (_recoverAt > 0)
		{
			int num2 = (int)(apiServerTimeSec - _recoverAt);
			int num3 = Mathf.Min(num2 / _RecoverRate + _apAt, MaxAP);
			if (num3 != AP)
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Dispatch_ApRecover>()?.Invoke(num3);
				AP = num3;
			}
			int num4 = ((MaxAP - AP) * _RecoverRate - num2) / 60;
			if (_currentMinutes != num4)
			{
				_currentMinutes = num4;
				Singleton<SignalManager>.Get().Find<Signal_Flush_Dispatch_ApRecoverTime>()?.Invoke(_currentMinutes);
			}
			if (AP >= MaxAP)
			{
				_recoverAt = 0L;
			}
		}
	}

	public void Dispose()
	{
		ClearDispatchEntry();
		_listProcess.Clear();
		_listTeamCountStage.Clear();
		_listSeat.Clear();
		_listMake.Clear();
		_listShardRecord.Clear();
	}

	public List<ProtoData_Dispatch_fullData> GetEntryList(int area)
	{
		_dictEntry.TryGetValue(area, out var value);
		return value;
	}

	public ProtoData_Dispatch_fullData GetEntryData(string id)
	{
		foreach (List<ProtoData_Dispatch_fullData> value in _dictEntry.Values)
		{
			foreach (ProtoData_Dispatch_fullData item in value)
			{
				if (item.id == id)
				{
					return item;
				}
			}
		}
		return null;
	}

	public bool CheckHasUnstartShardDispatch(int areaId = -1)
	{
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DispatchArea> dataList);
		List<int> list = new List<int>();
		for (int i = 0; i < dataList.Count; i++)
		{
			if (Singleton<PlayerManager>.Get().Master.Level >= dataList.get_Item(i).playerLevel && Singleton<DungeonDataManager>.Get().IsDungeonPassed(dataList.get_Item(i).dungeonId))
			{
				list.Add(dataList.get_Item(i).ID);
			}
		}
		bool result = false;
		foreach (KeyValuePair<int, List<ProtoData_Dispatch_fullData>> item in _dictEntry)
		{
			if (!list.Contains(item.Key))
			{
				continue;
			}
			foreach (ProtoData_Dispatch_fullData item2 in item.Value)
			{
				if (item2.dispatchShardData != null && item2.startAt <= 0 && (areaId == -1 || item2.dispatchShardData.map == areaId))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public bool IsAreaDispatchFinish(int areaId)
	{
		bool result = false;
		long apiServerTimeSec = Singleton<GameOnlineManager>.Get().ApiServerTimeSec;
		if (_dictEntry.TryGetValue(areaId, out var value))
		{
			foreach (ProtoData_Dispatch_fullData item in value)
			{
				if (item.startAt <= 0)
				{
					continue;
				}
				long num = apiServerTimeSec - item.startAt;
				int num2 = 0;
				if (item.seat == 0)
				{
					GameData_DispatchCharacter data = Singleton<DataHub>.Get().GetData<GameData_DispatchCharacter>(item.dispatchId);
					if (data != null)
					{
						num2 = data.time - item.reduceTime;
					}
				}
				else
				{
					GameData_Dispatch data2 = Singleton<DataHub>.Get().GetData<GameData_Dispatch>(item.dispatchId);
					if (data2 != null)
					{
						num2 = data2.time - item.reduceTime;
					}
				}
				if (num >= num2 * 60)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public GameData_DispatchSeat GetEntrySeat(int area, int seat)
	{
		GameData_DispatchSeat result = null;
		for (int i = 0; i < _listSeat.Count; i++)
		{
			if (_listSeat.get_Item(i).areaId == area && _listSeat.get_Item(i).seatId == seat)
			{
				result = _listSeat.get_Item(i);
				break;
			}
		}
		return result;
	}

	public bool CheckBuddyInDispatch(int buddyId)
	{
		bool result = false;
		foreach (List<ProtoData_Dispatch_fullData> value in _dictEntry.Values)
		{
			foreach (ProtoData_Dispatch_fullData item in value)
			{
				if (item == null || item.team == null)
				{
					continue;
				}
				for (int i = 0; i < item.team.Length; i++)
				{
					if (item.team[i] == buddyId)
					{
						result = true;
						break;
					}
				}
			}
		}
		return result;
	}

	public bool CheckExistUnstartDispatchAndBuddyCanJoin(int areaId)
	{
		bool flag = false;
		Singleton<DataHub>.Get().GetDataList(out List<GameData_DispatchArea> dataList);
		List<int> list = new List<int>();
		for (int i = 0; i < dataList.Count; i++)
		{
			if (Singleton<PlayerManager>.Get().Master.Level >= dataList.get_Item(i).playerLevel && Singleton<DungeonDataManager>.Get().IsDungeonPassed(dataList.get_Item(i).dungeonId))
			{
				list.Add(dataList.get_Item(i).ID);
			}
		}
		if (!list.Contains(areaId))
		{
			return flag;
		}
		Buddy[] collection = Singleton<PlayerManager>.Get().Master.BuddySubSystem.Collection;
		List<Buddy> list2 = new List<Buddy>();
		if (collection != null)
		{
			for (int j = 0; j < collection.Length; j++)
			{
				if (collection[j] != null && !CheckBuddyInDispatch(collection[j].ID))
				{
					list2.Add(collection[j]);
				}
			}
		}
		if (list2.Count == 0)
		{
			return flag;
		}
		foreach (KeyValuePair<int, List<ProtoData_Dispatch_fullData>> item in _dictEntry)
		{
			if (!list.Contains(item.Key) || (areaId != -1 && item.Key != areaId))
			{
				continue;
			}
			foreach (ProtoData_Dispatch_fullData item2 in item.Value)
			{
				if (item2.startAt > 0)
				{
					continue;
				}
				if (item2.dispatchShardData != null)
				{
					for (int k = 0; k < list2.Count; k++)
					{
						if (!CheckIsJoinShardDispatch(list2.get_Item(k).ID) && list2.get_Item(k).Stars <= item2.dispatchShardData.rare)
						{
							flag = true;
							break;
						}
					}
				}
				else if (item2.dispatchData.characterNumMin <= list2.Count && Singleton<DispatchManager>.Get().TeamCount < Singleton<DispatchManager>.Get().MaxTeamCount)
				{
					flag = true;
				}
				if (flag)
				{
					break;
				}
			}
		}
		return flag;
	}

	public bool CheckIsJoinShardDispatch(int buddyId)
	{
		if (buddyId == 0)
		{
			return true;
		}
		return _listShardRecord.Contains(buddyId);
	}

	public bool CheckDispatchCond(DispatchCondType cond, int key, int value, List<Buddy> team)
	{
		bool result = false;
		if (team != null && team.Count > 0)
		{
			int num = 0;
			switch (cond)
			{
			case DispatchCondType.Trait:
			{
				for (int k = 0; k < team.Count; k++)
				{
					if (team.get_Item(k) != null && team.get_Item(k).Trait == key)
					{
						num++;
					}
				}
				if (num >= value)
				{
					result = true;
				}
				break;
			}
			case DispatchCondType.Element:
			{
				for (int l = 0; l < team.Count; l++)
				{
					if (team.get_Item(l) != null && team.get_Item(l).ElementType == key.ToString())
					{
						num++;
					}
				}
				if (num >= value)
				{
					result = true;
				}
				break;
			}
			case DispatchCondType.Gender:
			{
				for (int j = 0; j < team.Count; j++)
				{
					if (team.get_Item(j) != null && team.get_Item(j).Data.gender == key)
					{
						num++;
					}
				}
				if (num >= value)
				{
					result = true;
				}
				break;
			}
			case DispatchCondType.Level:
			{
				for (int m = 0; m < team.Count; m++)
				{
					if (team.get_Item(m) != null && team.get_Item(m).Level >= key)
					{
						num++;
					}
				}
				if (num >= value)
				{
					result = true;
				}
				break;
			}
			case DispatchCondType.CountMore:
				num = team.Count;
				if (num >= value)
				{
					result = true;
				}
				break;
			case DispatchCondType.CountLess:
				num = team.Count;
				if (num < value)
				{
					result = true;
				}
				break;
			case DispatchCondType.ID:
			{
				for (int i = 0; i < team.Count; i++)
				{
					if (team.get_Item(i) != null && team.get_Item(i).ID == value)
					{
						result = true;
						break;
					}
				}
				break;
			}
			}
		}
		return result;
	}

	public void Proto_RefreshAllDispatchEntrys(Action success, Action<Proto_Dispatch_getEntrys, string> fail)
	{
		string url = Proto_Dispatch_getEntrys.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Dispatch_getEntrys proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				ClearDispatchEntry();
				_listProcess.Clear();
				AP = proto.DATA.ap;
				TeamCount = proto.DATA.count;
				_recoverAt = proto.DATA.recoverAt;
				_apAt = proto.DATA.ap;
				_listShardRecord = new List<int>(proto.DATA.charaList);
				ProtoData_Dispatch_entry[] dhList = proto.DATA.dhList;
				ProtoData_Dispatch_entry[] dhCharaList = proto.DATA.dhCharaList;
				ProtoData_Dispatch_team[] startingList = proto.DATA.startingList;
				ProtoData_Dispatch_team[] startingCharacterList = proto.DATA.startingCharacterList;
				if (dhList != null)
				{
					foreach (ProtoData_Dispatch_entry protoData_Dispatch_entry in dhList)
					{
						if (protoData_Dispatch_entry != null)
						{
							ProtoData_Dispatch_team teamProto = null;
							if (startingList != null && startingList.Length != 0)
							{
								for (int j = 0; j < startingList.Length; j++)
								{
									if (startingList[j].id == protoData_Dispatch_entry.id)
									{
										teamProto = startingList[j];
										break;
									}
								}
							}
							GameData_Dispatch data = Singleton<DataHub>.Get().GetData<GameData_Dispatch>(protoData_Dispatch_entry.dispatchId);
							if (data != null && data.map > 0)
							{
								if (!_dictEntry.ContainsKey(data.map))
								{
									_dictEntry.Add(data.map, new List<ProtoData_Dispatch_fullData>());
								}
								ProtoData_Dispatch_fullData protoData_Dispatch_fullData = CreateProtoData(protoData_Dispatch_entry);
								protoData_Dispatch_fullData.Init(teamProto, data);
								_dictEntry.get_Item(data.map).Add(protoData_Dispatch_fullData);
							}
						}
					}
				}
				if (dhCharaList != null)
				{
					foreach (ProtoData_Dispatch_entry protoData_Dispatch_entry2 in dhCharaList)
					{
						if (protoData_Dispatch_entry2 != null)
						{
							ProtoData_Dispatch_team teamProto2 = null;
							if (startingCharacterList != null && startingCharacterList.Length != 0)
							{
								for (int l = 0; l < startingCharacterList.Length; l++)
								{
									if (startingCharacterList[l].id == protoData_Dispatch_entry2.id)
									{
										teamProto2 = startingCharacterList[l];
										break;
									}
								}
							}
							int.TryParse(protoData_Dispatch_entry2.id, out protoData_Dispatch_entry2.dispatchId);
							GameData_DispatchCharacter data2 = Singleton<DataHub>.Get().GetData<GameData_DispatchCharacter>(protoData_Dispatch_entry2.dispatchId);
							if (data2 != null && data2.map > 0)
							{
								if (!_dictEntry.ContainsKey(data2.map))
								{
									_dictEntry.Add(data2.map, new List<ProtoData_Dispatch_fullData>());
								}
								ProtoData_Dispatch_fullData protoData_Dispatch_fullData2 = CreateProtoData(protoData_Dispatch_entry2);
								protoData_Dispatch_fullData2.Init(teamProto2, data2);
								_dictEntry.get_Item(data2.map).Add(protoData_Dispatch_fullData2);
							}
						}
					}
				}
				long apiServerTimeSec = Singleton<GameOnlineManager>.Get().ApiServerTimeSec;
				foreach (List<ProtoData_Dispatch_fullData> value in _dictEntry.Values)
				{
					for (int m = 0; m < value.Count; m++)
					{
						ProtoData_Dispatch_fullData protoData_Dispatch_fullData3 = value.get_Item(m);
						if (protoData_Dispatch_fullData3.team != null)
						{
							int num = 0;
							if (protoData_Dispatch_fullData3.dispatchShardData != null)
							{
								num = protoData_Dispatch_fullData3.dispatchShardData.time - protoData_Dispatch_fullData3.reduceTime;
							}
							else if (protoData_Dispatch_fullData3.dispatchData != null)
							{
								num = protoData_Dispatch_fullData3.dispatchData.time - protoData_Dispatch_fullData3.reduceTime;
							}
							if (apiServerTimeSec - protoData_Dispatch_fullData3.startAt < num * 60)
							{
								_listProcess.Add(new DispatchProcess(protoData_Dispatch_fullData3.startAt, protoData_Dispatch_fullData3.id, num * 60));
							}
						}
					}
				}
				if (success != null)
				{
					success();
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				if (fail != null)
				{
					fail(proto, errorOrText);
				}
			}
		});
	}

	public void Proto_StartDispatch(string id, List<Buddy> listBuddy, Action<ProtoData_Dispatch_fullData> finish)
	{
		List<int> team = new List<int>();
		if (listBuddy != null)
		{
			for (int i = 0; i < listBuddy.Count; i++)
			{
				if (listBuddy.get_Item(i) != null)
				{
					team.Add(listBuddy.get_Item(i).ID);
				}
			}
		}
		string url = Proto_Dispatch_start.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Dispatch_start proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				long apiServerTimeSec = Singleton<GameOnlineManager>.Get().ApiServerTimeSec;
				int num = AP - proto.DATA.ap;
				AP = proto.DATA.ap;
				if (_recoverAt > 0)
				{
					_apAt -= num;
				}
				else
				{
					_recoverAt = apiServerTimeSec;
					_apAt = AP;
				}
				ProtoData_Dispatch_fullData entryData = GetEntryData(id);
				if (entryData != null)
				{
					_ = entryData.dispatchId;
					entryData.Refresh(apiServerTimeSec, team.ToArray());
				}
				int num2 = 0;
				if (entryData.dispatchShardData != null)
				{
					num2 = entryData.dispatchShardData.time - entryData.reduceTime;
				}
				else if (entryData.dispatchData != null)
				{
					int teamCount = TeamCount;
					TeamCount = teamCount + 1;
					num2 = entryData.dispatchData.time - entryData.reduceTime;
				}
				_listProcess.Add(new DispatchProcess(entryData.startAt, entryData.id, num2 * 60));
				Singleton<SignalManager>.Get().Find<Signal_Flush_Dispatch_ChangeDispatch>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Dispatch_RewardRed>()?.Invoke();
				if (finish != null)
				{
					finish(entryData);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, id, team);
	}

	public void Proto_InterruptDispatch(string id, Action<ProtoData_Dispatch_fullData> finish)
	{
		string url = Proto_Dispatch_interrupt.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Dispatch_interrupt proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				int num = AP - proto.DATA.ap;
				AP = proto.DATA.ap;
				_apAt -= num;
				ProtoData_Dispatch_fullData entryData = GetEntryData(id);
				if (entryData != null)
				{
					if (entryData.dispatchShardData != null && entryData.team != null)
					{
						for (int i = 0; i < entryData.team.Length; i++)
						{
							int item = entryData.team[i];
							if (_listShardRecord.Contains(item))
							{
								_listShardRecord.Remove(item);
							}
						}
					}
					_ = entryData.dispatchId;
					entryData.Refresh(0L, null);
					if (entryData.dispatchData != null)
					{
						int teamCount = TeamCount;
						TeamCount = teamCount - 1;
					}
				}
				for (int j = 0; j < _listProcess.Count; j++)
				{
					if (_listProcess.get_Item(j).id == id)
					{
						_listProcess.RemoveAt(j);
						break;
					}
				}
				Singleton<SignalManager>.Get().Find<Signal_Flush_Dispatch_ChangeDispatch>()?.Invoke();
				Singleton<SignalManager>.Get().Find<RedUpdate_Dispatch_RewardRed>()?.Invoke();
				if (finish != null)
				{
					finish(entryData);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, id);
	}

	public void Proto_GetDispatchRewards(string id, int buddyId, Action<ProtoData_Item[]> finish)
	{
		string url = Proto_Dispatch_end.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Dispatch_end proto, string errorOrText) =>
		{
			if (proto.RESULT == 1 && proto.DATA != null)
			{
				ProtoData_Dispatch_fullData entryData = GetEntryData(id);
				if (entryData != null)
				{
					_ = entryData.dispatchId;
					if (entryData.dispatchData != null)
					{
						int teamCount = TeamCount;
						TeamCount = teamCount - 1;
					}
					else if (entryData.dispatchShardData != null && buddyId > 0)
					{
						if (proto.DATA.isRemove && !_listShardRecord.Contains(buddyId))
						{
							_listShardRecord.Add(buddyId);
						}
						else if (!proto.DATA.isRemove && _listShardRecord.Contains(buddyId))
						{
							_listShardRecord.Remove(buddyId);
						}
					}
				}
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA.itemList);
				string text = "";
				foreach (List<ProtoData_Dispatch_fullData> value in _dictEntry.Values)
				{
					bool flag = false;
					for (int i = 0; i < value.Count; i++)
					{
						if (value.get_Item(i).id == id)
						{
							if (value.get_Item(i).dispatchShardData != null && !proto.DATA.isRemove)
							{
								value.get_Item(i).Reset();
								text = id;
							}
							else
							{
								value.RemoveAt(i);
							}
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
				}
				int num = 0;
				if (proto.DATA.newData.seat > 0 && !string.IsNullOrEmpty(proto.DATA.newData.id))
				{
					text = proto.DATA.newData.id;
					GameData_Dispatch data = Singleton<DataHub>.Get().GetData<GameData_Dispatch>(proto.DATA.newData.dispatchId);
					if (data != null)
					{
						num = data.map;
					}
					if (num > 0)
					{
						if (_dictEntry.ContainsKey(num))
						{
							List<ProtoData_Dispatch_fullData> list = _dictEntry.get_Item(num);
							for (int j = 0; j < list.Count; j++)
							{
								if (list.get_Item(j).id == text)
								{
									list.RemoveAt(j);
									break;
								}
							}
							ProtoData_Dispatch_fullData protoData_Dispatch_fullData = CreateProtoData(proto.DATA.newData);
							protoData_Dispatch_fullData.Init(null, data);
							list.Add(protoData_Dispatch_fullData);
						}
						else
						{
							ProtoData_Dispatch_fullData protoData_Dispatch_fullData2 = CreateProtoData(proto.DATA.newData);
							protoData_Dispatch_fullData2.Init(null, data);
							_dictEntry.Add(num, new List<ProtoData_Dispatch_fullData> { protoData_Dispatch_fullData2 });
						}
					}
				}
				Singleton<SignalManager>.Get().Find<RedUpdate_Dispatch_RewardRed>()?.Invoke();
				if (finish != null)
				{
					finish(proto.DATA.itemList);
				}
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, id);
	}

	private void ClearDispatchEntry()
	{
		if (_dictEntry == null)
		{
			return;
		}
		foreach (KeyValuePair<int, List<ProtoData_Dispatch_fullData>> item in _dictEntry)
		{
			item.Value.Clear();
		}
		_dictEntry.Clear();
	}

	private ProtoData_Dispatch_fullData CreateProtoData(ProtoData_Dispatch_entry entryData)
	{
		if (entryData != null)
		{
			return CreateProtoData(entryData.id, entryData.dispatchId, entryData.seat, entryData.cond_list, entryData.ext_rewards_indx);
		}
		return CreateProtoData("", 0, 0, null, 0);
	}

	private ProtoData_Dispatch_fullData CreateProtoData(string id, int dispatchId, int seat, int[] conds, int rewardIndex)
	{
		ProtoData_Dispatch_fullData protoData_Dispatch_fullData = new ProtoData_Dispatch_fullData();
		protoData_Dispatch_fullData.id = id;
		protoData_Dispatch_fullData.dispatchId = dispatchId;
		protoData_Dispatch_fullData.seat = seat;
		if (conds != null)
		{
			protoData_Dispatch_fullData.conds = new int[conds.Length];
			for (int i = 0; i < conds.Length; i++)
			{
				protoData_Dispatch_fullData.conds[i] = conds[i];
			}
		}
		protoData_Dispatch_fullData.rewardIndex = rewardIndex;
		return protoData_Dispatch_fullData;
	}
}
