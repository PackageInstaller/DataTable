#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using Google.Protobuf.Collections;
using ProtoCsmsg;
using ProtoObject;
using cfg;
using cfg.common;

namespace Model;

public class ModelTower : ModelBase
{
	private Dictionary<int, InfinitePoiMainTowerInfo> _mainTowerData;

	private int _dailyRewardCountUsed;

	public bool isTest = true;

	private Dictionary<int, UserTowerLayerInfo> _layerServerDic;

	private WorldTowerLayerInfo _worldLayerInfo;

	private long _towerDailyGainTime;

	private List<int> _towerPassRewardGainIdList;

	private int actNavId;

	protected override void Ctor()
	{
		base.Ctor();
		_layerServerDic = CollectionPool<Dictionary<int, UserTowerLayerInfo>, KeyValuePair<int, UserTowerLayerInfo>>.Get();
		_towerPassRewardGainIdList = CollectionPool<List<int>, int>.Get();
		BindProtocal();
	}

	protected override void Dtor()
	{
		CollectionPool<Dictionary<int, UserTowerLayerInfo>, KeyValuePair<int, UserTowerLayerInfo>>.Release(_layerServerDic);
		CollectionPool<List<int>, int>.Release(_towerPassRewardGainIdList);
		UnbindProtocal();
	}

	protected override void OnReset()
	{
		_layerServerDic.Clear();
		_towerPassRewardGainIdList.Clear();
	}

	public void ShowTowerEntranceWindow(int model, int towerId = 0, bool showTips = false)
	{
		int defaultInfinityModeLevel = GetDefaultInfinityModeLevel();
		if (defaultInfinityModeLevel == -1)
		{
			if (showTips)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips("Inifinity no valid level");
			}
		}
		else
		{
			ModelConfig model2 = ModelFacade4All.GetModel<ModelConfig>();
			ModelFacade4Lobby.GetModel<ModelRoom>().CS_CreateMatchTeam(E_Battle_Room_Type.PvE, model2.selectGameMode, needPublish: false, defaultInfinityModeLevel, GetAutoMatch());
		}
	}

	public void ShowPlayerRankWindow()
	{
		ModelFacade4Lobby.GetModel<ModelRank>().OpenRankWindow(12);
	}

	public override bool OnCheckNavigateUI(int tbId)
	{
		actNavId = tbId;
		ModelFacade4Lobby.GetModel<ModelRoom>().TryCreateRoom(E_Battle_Room_Type.PvE);
		return true;
	}

	public int GetDefaultInfinityModeLevel()
	{
		Tables tables = PbConfigManager.GetTables();
		if (tables.TbPveSurvivalMode.DataList.Count > 0)
		{
			return tables.TbPveSurvivalMode.DataList.get_Item(0).Id;
		}
		return 1001;
	}

	public int GetInifintyModeLevel(int infinityMode)
	{
		List<InfinityModeLevel> list = PbConfigManager.GetTables().TbInfinityModeLevel.DataList.Where((InfinityModeLevel data) => data.Tower == infinityMode && data.FloorNum == 1).ToList();
		if (list.Count <= 0)
		{
			return -1;
		}
		return list.get_Item(0).Id;
	}

	public int GetDefaultInfinityModeMain()
	{
		List<InfinityModeMain> infinityModeMainList = GetInfinityModeMainList();
		int num = ((infinityModeMainList.Count <= 0) ? 1 : infinityModeMainList.get_Item(0).Id);
		uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
		int num2 = PlayerPrefsManager.GetInt(string.Format("{0}{1}", roleId, "InfinityModeMain"), num);
		InfinityModeMain infinityModeMain = PbConfigManager.GetTables().TbInfinityModeMain.Get(num2);
		if (infinityModeMain != null && IsMainTowerShow(infinityModeMain.Id))
		{
			return num2;
		}
		return num;
	}

	public bool GetAutoMatch()
	{
		uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
		if (PlayerPrefsManager.GetInt(string.Format("{0}{1}", "InfinitySkipMatch", userId), 1) != 1)
		{
			return false;
		}
		return true;
	}

	public void SetAutoMatch(bool autoMatch)
	{
		uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
		PlayerPrefsManager.SetInt(string.Format("{0}{1}", "InfinitySkipMatch", userId), autoMatch ? 1 : 0);
	}

	private int SortModeMain(InfinityModeMain a, InfinityModeMain b)
	{
		if (a.Sort == b.Sort)
		{
			return a.Id - b.Id;
		}
		return a.Sort - b.Sort;
	}

	public List<InfinityModeMain> GetInfinityModeMainList()
	{
		List<InfinityModeMain> list = PbConfigManager.GetTables().TbInfinityModeMain.DataList.Where((InfinityModeMain data) => data.FunSwitch != 0 && IsMainTowerShow(data.Id)).ToList();
		list.Sort(SortModeMain);
		return list;
	}

	public List<InfinityModeMain> GetInfinityModeMainListWithoutGuide()
	{
		List<InfinityModeMain> list = PbConfigManager.GetTables().TbInfinityModeMain.DataList.Where((InfinityModeMain data) => data.FunSwitch != 0 && !data.IfOnce).ToList();
		list.Sort(SortModeMain);
		return list;
	}

	public void SetInfinityModeMain(int infinityMainId, bool showTips)
	{
		if (IsInfinityModeUnlock(infinityMainId, showTips))
		{
			uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
			PlayerPrefsManager.SetInt(string.Format("{0}{1}", roleId, "InfinityModeMain"), infinityMainId);
		}
	}

	public bool IsInfinityModeUnlock(int infinityMainId, bool showTips)
	{
		InfinityModeMain infinityModeMain = PbConfigManager.GetTables().TbInfinityModeMain.Get(infinityMainId);
		if (infinityModeMain == null)
		{
			if (showTips)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips($"{infinityMainId} no config");
			}
			return false;
		}
		if (infinityModeMain.Condition.Length != 0)
		{
			int[][] condition = infinityModeMain.Condition;
			foreach (int[] array in condition)
			{
				if (!MonoSingleton<ConditionManager>.Instance.CheckCondition(array[0], showTips, array[1]))
				{
					return false;
				}
			}
		}
		return true;
	}

	public long GetMainTowerScore(int infinityMainId)
	{
		if (_mainTowerData == null)
		{
			_mainTowerData = new Dictionary<int, InfinitePoiMainTowerInfo>();
		}
		return _mainTowerData.ContainsKey(infinityMainId) ? _mainTowerData.get_Item(infinityMainId).Score : 0;
	}

	public bool IsMainTowerPassed(int infinityMainId)
	{
		if (_mainTowerData == null)
		{
			_mainTowerData = new Dictionary<int, InfinitePoiMainTowerInfo>();
		}
		if (!_mainTowerData.ContainsKey(infinityMainId))
		{
			return false;
		}
		return _mainTowerData.get_Item(infinityMainId).Score > 0;
	}

	public bool IsMainTowerShow(int infinityMainId)
	{
		if (_mainTowerData == null)
		{
			_mainTowerData = new Dictionary<int, InfinitePoiMainTowerInfo>();
		}
		InfinityModeMain infinityModeMain = PbConfigManager.GetTables().TbInfinityModeMain.Get(infinityMainId);
		if (infinityModeMain == null)
		{
			return false;
		}
		if (!_mainTowerData.ContainsKey(infinityMainId))
		{
			return true;
		}
		if (IsMainTowerPassed(infinityMainId))
		{
			return !infinityModeMain.IfOnce;
		}
		return true;
	}

	private void SetMainTowerData(int infinityMainId, InfinitePoiMainTowerInfo towerData)
	{
		if (_mainTowerData == null)
		{
			_mainTowerData = new Dictionary<int, InfinitePoiMainTowerInfo>();
		}
		_mainTowerData.set_Item(infinityMainId, towerData);
	}

	public int GetMaxExtraRewardCount()
	{
		return PbConfigManager.GetTables().TbGameConst.Get(10027).IntData;
	}

	public int GetCurExtraRewardCount()
	{
		return _dailyRewardCountUsed;
	}

	private void On_SC_UserInfinitePoiInfo(IMessage obj)
	{
		if (!(obj is SC_UserInfinitePoiInfo sC_UserInfinitePoiInfo))
		{
			return;
		}
		if (sC_UserInfinitePoiInfo.MainTowerInfo.Count > 0)
		{
			foreach (KeyValuePair<int, InfinitePoiMainTowerInfo> item in sC_UserInfinitePoiInfo.MainTowerInfo)
			{
				SetMainTowerData(item.Key, item.Value);
			}
		}
		if (_dailyRewardCountUsed >= 0 && _dailyRewardCountUsed <= GetMaxExtraRewardCount())
		{
			_dailyRewardCountUsed = sC_UserInfinitePoiInfo.DailyRewardCount;
		}
		Signals.Get<InfinityDataUpdated>().Dispatch();
	}

	public bool IsTowerPassed(int towerId, bool showTips = false)
	{
		if (_layerServerDic == null || _layerServerDic.Count <= 0)
		{
			return false;
		}
		int count = GetTowerFloorCfgList(towerId).Count;
		if (count == 0)
		{
			return false;
		}
		int num = 0;
		foreach (UserTowerLayerInfo value in _layerServerDic.Values)
		{
			if (GetLayerTower(value.LayerCfgId) == towerId && value.Pass)
			{
				num++;
			}
		}
		bool flag = num >= count;
		if (showTips && !flag)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(43005uL);
		}
		return flag;
	}

	public bool HasLayerPassed(int towerId)
	{
		if (_layerServerDic.Count <= 0)
		{
			return false;
		}
		foreach (KeyValuePair<int, UserTowerLayerInfo> item in _layerServerDic)
		{
			if (item.Value.Pass)
			{
				return true;
			}
		}
		return false;
	}

	public List<TowerMain> GetTowerList(int model = 1001)
	{
		List<TowerMain> dataList = PbConfigManager.GetTables().TbTowerMain.DataList;
		if (dataList.Count <= 0)
		{
			return null;
		}
		List<TowerMain> list = dataList.Where((TowerMain towerCfg) => towerCfg.Model == model && towerCfg.FunSwitch != 0).ToList();
		list.Sort(SortTower);
		return list;
	}

	public List<int> GetTowerIdList(int model = 1001)
	{
		List<TowerMain> dataList = PbConfigManager.GetTables().TbTowerMain.DataList;
		if (dataList.Count <= 0)
		{
			return null;
		}
		return (from towerCfg in dataList
			where towerCfg.Model == model && towerCfg.FunSwitch != 0
			select towerCfg.Id).ToList();
	}

	private int SortTower(TowerMain a, TowerMain b)
	{
		return a.Id - b.Id;
	}

	public int GetTowerDefaultLayer(int towerId)
	{
		int num = -1;
		Dictionary<int, TowerLayerInfo> towerLayerDic = GetTowerLayerDic(towerId);
		foreach (TowerLayerInfo value in towerLayerDic.Values)
		{
			bool flag = IsLayerPassed(value.towerId, value.layerId);
			if (value.GetLayerCfg().FloorNum == 1 && !flag)
			{
				return value.layerId;
			}
			if (flag)
			{
				if (num != -1)
				{
					num = ((towerLayerDic.get_Item(num).GetLayerCfg().FloorNum > towerLayerDic.get_Item(value.layerId).GetLayerCfg().FloorNum) ? num : value.layerId);
				}
				else
				{
					num = value.layerId;
				}
			}
			if (!flag && IsFormerLayerPassed(value.towerId, value.layerId))
			{
				return value.layerId;
			}
		}
		return num;
	}

	public Dictionary<int, TowerLayerInfo> GetTowerLayerDic(int towerId)
	{
		Dictionary<int, TowerLayerInfo> dictionary = CollectionPool<Dictionary<int, TowerLayerInfo>, KeyValuePair<int, TowerLayerInfo>>.Get();
		foreach (TowerFloor data in PbConfigManager.GetTables().TbTowerFloor.DataList)
		{
			if (data.Tower == towerId)
			{
				TowerLayerInfo towerLayerInfo = new TowerLayerInfo(towerId, data.Id, _layerServerDic.ContainsKey(data.Id) ? _layerServerDic.get_Item(data.Id) : null);
				if ((towerLayerInfo.HasCfg() && !towerLayerInfo.IsChallengeOnce()) || !towerLayerInfo.IsPassed())
				{
					dictionary.set_Item(data.Id, towerLayerInfo);
				}
			}
		}
		return dictionary;
	}

	public List<TowerLayerInfo> GetTowerLayerInfoList(int towerId)
	{
		if (PbConfigManager.GetTables().TbTowerMain.Get(towerId) == null)
		{
			return null;
		}
		List<TowerLayerInfo> list = CollectionPool<List<TowerLayerInfo>, TowerLayerInfo>.Get();
		foreach (TowerFloor data in PbConfigManager.GetTables().TbTowerFloor.DataList)
		{
			if (data.Tower == towerId)
			{
				TowerLayerInfo towerLayerInfo = new TowerLayerInfo(towerId, data.Id, _layerServerDic.ContainsKey(data.Id) ? _layerServerDic.get_Item(data.Id) : null);
				if ((towerLayerInfo.HasCfg() && !towerLayerInfo.IsChallengeOnce()) || !towerLayerInfo.IsPassed())
				{
					list.Add(towerLayerInfo);
				}
			}
		}
		list.Sort(SortLayer);
		return list;
	}

	public int SortLayer(TowerLayerInfo a_tower, TowerLayerInfo b_tower)
	{
		return b_tower.GetLayerCfg().FloorNum - a_tower.GetLayerCfg().FloorNum;
	}

	public int GetMaxPassLayerId(int towerId)
	{
		int num = -1;
		List<TowerFloor> towerFloorCfgList = GetTowerFloorCfgList(towerId);
		foreach (TowerFloor item in towerFloorCfgList)
		{
			if (item.FloorNum == 1 && !IsLayerPassed(item.Tower, item.Id))
			{
				return -1;
			}
			if (IsLayerPassed(item.Tower, item.Id))
			{
				if (num != -1)
				{
					num = ((towerFloorCfgList.get_Item(num).FloorNum > towerFloorCfgList.get_Item(item.Id).FloorNum) ? num : item.Id);
				}
				else
				{
					num = item.Id;
				}
			}
		}
		return num;
	}

	public (int, int) GetTowerProgress(int towerId)
	{
		int num = 0;
		List<TowerFloor> towerFloorCfgList = GetTowerFloorCfgList(towerId);
		foreach (TowerFloor item in towerFloorCfgList)
		{
			if (IsLayerPassed(item.Tower, item.Id))
			{
				num++;
			}
		}
		return (num, towerFloorCfgList.Count);
	}

	public bool IsComingSoon(int towerId)
	{
		TowerMain towerMain = PbConfigManager.GetTables().TbTowerMain.Get(towerId);
		if (towerMain == null)
		{
			return true;
		}
		return towerMain.FunSwitch == 2;
	}

	public ETowerStatus GetTowerStatus(int towerId)
	{
		PbConfigManager.GetTables().TbTowerMain.Get(towerId);
		if (!IsTowerUnlock(towerId))
		{
			return ETowerStatus.Locked;
		}
		if (!IsTowerOpen(towerId))
		{
			return ETowerStatus.NotOpen;
		}
		return ETowerStatus.Open;
	}

	public bool IsTowerOpen(int towerId)
	{
		TowerMain towerMain = PbConfigManager.GetTables().TbTowerMain.Get(towerId);
		if (towerMain == null)
		{
			return false;
		}
		return UIUtils.IsInServerWeekdays(((DateTimeOffset)DateTime.UtcNow).ToUnixTimeSeconds(), towerMain.OpenCycle);
	}

	public bool IsTowerUnlock(int towerId)
	{
		TowerMain towerMain = PbConfigManager.GetTables().TbTowerMain.Get(towerId);
		if (towerMain == null)
		{
			return false;
		}
		if (towerMain.Condition.Length != 0)
		{
			int[][] condition = towerMain.Condition;
			foreach (int[] array in condition)
			{
				if (!MonoSingleton<ConditionManager>.Instance.CheckCondition(array[0], false, array[1]))
				{
					return false;
				}
			}
			return true;
		}
		return true;
	}

	public string GetTowerNotOpenReason(int towerId)
	{
		TowerMain towerMain = PbConfigManager.GetTables().TbTowerMain.Get(towerId);
		LocalizationManager.Instance.TryGetLanguage(5066uL, out var value);
		ulong num = 0uL;
		string arg = "";
		foreach (int item in towerMain.OpenCycle)
		{
			bool flag = num == 0;
			switch (item)
			{
			case 1:
				num = 5058uL;
				break;
			case 2:
				num = 5059uL;
				break;
			case 3:
				num = 5060uL;
				break;
			case 4:
				num = 5061uL;
				break;
			case 5:
				num = 5062uL;
				break;
			case 6:
				num = 5063uL;
				break;
			case 7:
				num = 5064uL;
				break;
			}
			LocalizationManager.Instance.TryGetLanguage(num, out var value2);
			arg = ((!flag) ? $"{arg}/{value2}" : value2);
		}
		return string.Format(value, arg);
	}

	public string GetTowerLockReason(int towerId)
	{
		TowerMain towerMain = PbConfigManager.GetTables().TbTowerMain.Get(towerId);
		return MonoSingleton<ConditionManager>.Instance.CheckConditionListWithReason(towerMain.Condition).Item2;
	}

	public void GetDailyRewardList(ref List<TowerParameterData> resultList, bool sort = false, int model = 1001)
	{
		if (resultList == null)
		{
			resultList = CollectionPool<List<TowerParameterData>, TowerParameterData>.Get();
		}
		else
		{
			resultList.Clear();
		}
		CollectionPool<List<TowerFloor>, TowerFloor>.Get();
		List<int> towerIdList = GetTowerIdList(model);
		foreach (TowerFloor data in PbConfigManager.GetTables().TbTowerFloor.DataList)
		{
			if (towerIdList.Contains(data.Tower))
			{
				resultList.Add(new TowerParameterData(model, data.Tower, data.Id));
			}
		}
		if (sort)
		{
			resultList.Sort(SortDailyRewardLayer);
		}
	}

	private int SortDailyRewardLayer(TowerParameterData a, TowerParameterData b)
	{
		TowerFloor towerFloor = PbConfigManager.GetTables().TbTowerFloor.Get(a.layerId);
		TowerFloor towerFloor2 = PbConfigManager.GetTables().TbTowerFloor.Get(b.layerId);
		int num = DaiyRewardLayerWeight(a);
		int num2 = DaiyRewardLayerWeight(b);
		if (num == num2)
		{
			return towerFloor.Id - towerFloor2.Id;
		}
		return num - num2;
	}

	private int DaiyRewardLayerWeight(TowerParameterData data)
	{
		TowerFloor towerFloor = PbConfigManager.GetTables().TbTowerFloor.Get(data.layerId);
		int num = 10000;
		return towerFloor.Tower * num + towerFloor.FloorNum;
	}

	public Dictionary<int, UserTowerLayerInfo> GetTowerLayerServerData()
	{
		return _layerServerDic;
	}

	public List<string> GetLayerEffectList(int layerId)
	{
		List<string> list = new List<string>();
		TowerFloor towerFloor = PbConfigManager.GetTables().TbTowerFloor.Get(layerId);
		if (towerFloor == null)
		{
			return null;
		}
		string value = "";
		LocalizationManager.Instance.TryGetLanguage((ulong)towerFloor.Detail, out value);
		list.Add(value);
		return list;
	}

	public List<KeyValuePair<int, int>> GetPassConditionList(int layerId)
	{
		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>();
		TowerFloor towerFloor = PbConfigManager.GetTables().TbTowerFloor.Get(layerId);
		if (towerFloor == null)
		{
			return null;
		}
		int[][] condition = towerFloor.Condition;
		foreach (int[] array in condition)
		{
			cfg.common.Condition condition2 = PbConfigManager.GetTables().TbCondition.Get(array[0]);
			if (condition2 != null)
			{
				list.Add(new KeyValuePair<int, int>(condition2.Explain, array[1]));
			}
		}
		return list;
	}

	public bool IsLayerPassed(int towerId, int layerId)
	{
		if (_layerServerDic != null && _layerServerDic.ContainsKey(layerId))
		{
			return _layerServerDic.get_Item(layerId).Pass;
		}
		return false;
	}

	public bool IsFormerLayerPassed(int towerId, int layerId, bool showTip = false)
	{
		Dictionary<int, TowerFloor> dataMap = PbConfigManager.GetTables().TbTowerFloor.DataMap;
		if (dataMap == null || !dataMap.ContainsKey(layerId))
		{
			return false;
		}
		int num = dataMap.get_Item(layerId).FloorNum - 1;
		if (num == 0)
		{
			return true;
		}
		foreach (KeyValuePair<int, TowerFloor> item in dataMap)
		{
			if (item.Value.Tower == dataMap.get_Item(layerId).Tower && item.Value.FloorNum == num)
			{
				bool flag = IsLayerPassed(item.Value.Tower, item.Key);
				if (!flag & showTip)
				{
					MonoSingleton<UIViewManager>.Instance.ShowMessageTips(43006uL);
				}
				return flag;
			}
		}
		return false;
	}

	public bool IsLayerLvAvailable(int towerId, int layerId, bool showTip = false)
	{
		TowerFloor towerFloor = PbConfigManager.GetTables().TbTowerFloor.Get(layerId);
		if (towerFloor == null)
		{
			return false;
		}
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		bool flag = towerFloor.LimitLv <= model.UserData.Level;
		if (!flag & showTip)
		{
			UIViewManager instance = MonoSingleton<UIViewManager>.Instance;
			long messageId = 43007L;
			string[] array = new string[1];
			int limitLv = towerFloor.LimitLv;
			array[0] = limitLv.ToString();
			instance.ShowMessageTips((ulong)messageId, array);
		}
		return flag;
	}

	public List<TowerFloor> GetTowerFloorCfgList(int towerId)
	{
		List<TowerFloor> dataList = PbConfigManager.GetTables().TbTowerFloor.DataList;
		List<TowerFloor> list = new List<TowerFloor>();
		foreach (TowerFloor item in dataList)
		{
			if (item.Tower == towerId)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public int GetLayerTower(int layerId)
	{
		return PbConfigManager.GetTables().TbTowerFloor.Get(layerId)?.Tower ?? (-1);
	}

	public bool IsLayerUnlock(int towerId, int layerId)
	{
		if (IsLayerLvAvailable(towerId, layerId))
		{
			return IsFormerLayerPassed(towerId, layerId);
		}
		return false;
	}

	public int GetLayerCurCollectionNum(int towerId, int layerId, int itemId)
	{
		if (_layerServerDic.ContainsKey(layerId) && _layerServerDic.get_Item(layerId).Collect.ContainsKey(itemId))
		{
			return _layerServerDic.get_Item(layerId).Collect.get_Item(itemId);
		}
		return 0;
	}

	public int GetLayerScoreMaxLimit(int towerId, int layerId)
	{
		TowerFloor towerFloor = PbConfigManager.GetTables().TbTowerFloor.Get(layerId);
		if (towerFloor == null)
		{
			return -1;
		}
		int[][] limitRank = towerFloor.LimitRank;
		int num = 0;
		for (int i = 0; i < limitRank.Length; i++)
		{
			num = ((limitRank[i][1] > num) ? limitRank[i][1] : num);
		}
		return num;
	}

	public bool IsChallengeOnce(int towerId, int layerId)
	{
		TowerFloor towerFloor = PbConfigManager.GetTables().TbTowerFloor.Get(layerId);
		if (towerFloor == null)
		{
			return false;
		}
		if (towerFloor.FloorType != 0)
		{
			return towerFloor.FloorType == 2;
		}
		return false;
	}

	public bool CanGetTowerPassReward(int towerId)
	{
		if (IsTowerPassed(towerId))
		{
			return !HasGainTowerPassReward(towerId);
		}
		return false;
	}

	public bool HasGainTowerPassReward(int towerId)
	{
		for (int i = 0; i < _towerPassRewardGainIdList.Count; i++)
		{
			if (_towerPassRewardGainIdList.get_Item(i) == towerId)
			{
				return true;
			}
		}
		return false;
	}

	public bool CanGainDailyReward(int model = 1001)
	{
		bool flag = true;
		List<int> towerIdList = GetTowerIdList(model);
		foreach (UserTowerLayerInfo value in _layerServerDic.Values)
		{
			TowerFloor towerFloor = PbConfigManager.GetTables().TbTowerFloor.Get(value.LayerCfgId);
			if (towerIdList.Contains(towerFloor.Tower) && value.Pass)
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			return false;
		}
		return !HasGainDailyReward(model);
	}

	public bool HasGainDailyReward(int model = 1001)
	{
		if (_towerDailyGainTime == 0L)
		{
			return false;
		}
		DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		return Util.GetNextServerRefreshUtc(_towerDailyGainTime / 1000) > Util.GetServerTimeStamp();
	}

	public string GetDailyRewardCD(int model = 1001)
	{
		if (_towerDailyGainTime == 0L)
		{
			return "";
		}
		DateTimeOffset.UtcNow.ToUnixTimeSeconds();
		return Util.SecondsToHHMMSS((int)(Util.GetNextServerRefreshUtc(_towerDailyGainTime / 1000) - Util.GetServerTimeStamp()));
	}

	public bool CanGainLayerFirstPassReward(int towerId, int layerId)
	{
		TowerFloor towerFloor = PbConfigManager.GetTables().TbTowerFloor.Get(layerId);
		if (towerFloor != null && towerFloor.FFirstCompReward.Count > 0 && IsLayerPassed(towerId, layerId))
		{
			return !HasGainLayerFirstPassReward(towerId, layerId);
		}
		return false;
	}

	public bool HasGainLayerFirstPassReward(int towerId, int layerId)
	{
		if (_layerServerDic != null && _layerServerDic.ContainsKey(layerId))
		{
			return _layerServerDic.get_Item(layerId).HasGainFirstReward;
		}
		return false;
	}

	public List<RewardData> GetRewardListByType(Dictionary<int, int> cfgData, bool isGet)
	{
		if (cfgData.Count == 0)
		{
			return null;
		}
		List<RewardData> list = CollectionPool<List<RewardData>, RewardData>.Get();
		foreach (KeyValuePair<int, int> cfgDatum in cfgData)
		{
			list.Add(new RewardData
			{
				id = (uint)cfgDatum.Key,
				count = cfgDatum.Value,
				isGet = isGet
			});
		}
		return list;
	}

	public List<RewardData> GetTowerDailyRewardList(int towerId, int modelId = 1001)
	{
		int maxPassLayerIdFirst = GetMaxPassLayerIdFirst(towerId);
		bool isGet = HasGainDailyReward(modelId);
		TowerFloor towerFloor = PbConfigManager.GetTables().TbTowerFloor.Get(maxPassLayerIdFirst);
		return GetRewardListByType(towerFloor.DailyReward, isGet);
	}

	public TowerParameterData GetDailyRewardInfo(int modelId = 1001)
	{
		if (GetTowerIdList(modelId).Count <= 0)
		{
			return null;
		}
		List<TowerParameterData> resultList = CollectionPool<List<TowerParameterData>, TowerParameterData>.Get();
		GetDailyRewardList(ref resultList, sort: true);
		for (int num = resultList.Count - 1; num >= 0; num--)
		{
			TowerParameterData towerParameterData = resultList.get_Item(num);
			if (IsLayerPassed(towerParameterData.towerId, towerParameterData.layerId))
			{
				while (num >= 0)
				{
					if (PbConfigManager.GetTables().TbTowerFloor.Get(towerParameterData.layerId).DailyReward.Count > 0)
					{
						return towerParameterData;
					}
					num--;
					if (num >= 0)
					{
						towerParameterData = resultList.get_Item(num);
					}
				}
				return null;
			}
		}
		return null;
	}

	public int GetDailyRewardInfoIndex(int modelId = 1001)
	{
		if (GetTowerIdList(modelId).Count <= 0)
		{
			return -1;
		}
		List<TowerParameterData> resultList = CollectionPool<List<TowerParameterData>, TowerParameterData>.Get();
		GetDailyRewardList(ref resultList, sort: true);
		for (int num = resultList.Count - 1; num >= 0; num--)
		{
			TowerParameterData towerParameterData = resultList.get_Item(num);
			if (IsLayerPassed(towerParameterData.towerId, towerParameterData.layerId))
			{
				while (num >= 0)
				{
					if (PbConfigManager.GetTables().TbTowerFloor.Get(towerParameterData.layerId).DailyReward.Count > 0)
					{
						return num;
					}
					num--;
					if (num >= 0)
					{
						towerParameterData = resultList.get_Item(num);
					}
				}
				return -1;
			}
		}
		return -1;
	}

	public List<RewardData> GetTowerPassList(int towerId)
	{
		TowerMain towerMain = PbConfigManager.GetTables().TbTowerMain.Get(towerId);
		bool isGet = HasGainTowerPassReward(towerId);
		return GetRewardListByType(towerMain.TFirstCompReward, isGet);
	}

	public int GetMaxPassLayerIdFirst(int towerId)
	{
		Dictionary<int, TowerFloor> dataMap = PbConfigManager.GetTables().TbTowerFloor.DataMap;
		int num = -1;
		foreach (KeyValuePair<int, TowerFloor> item in dataMap)
		{
			if (item.Value.Tower != towerId)
			{
				continue;
			}
			bool flag = IsLayerPassed(towerId, item.Value.Id);
			if (item.Value.FloorNum == 1 && !flag)
			{
				return item.Value.Id;
			}
			if (flag)
			{
				if (num != -1)
				{
					num = ((dataMap.get_Item(num).FloorNum > dataMap.get_Item(item.Value.Id).FloorNum) ? num : item.Value.Id);
				}
				else
				{
					num = item.Value.Id;
				}
			}
		}
		return num;
	}

	public List<RewardData> GetLayerFirstPassList(int towerId, int layerId)
	{
		TowerFloor towerFloor = PbConfigManager.GetTables().TbTowerFloor.Get(layerId);
		if (towerFloor == null)
		{
			return null;
		}
		bool isGet = HasGainLayerFirstPassReward(towerId, layerId);
		return GetRewardListByType(towerFloor.FFirstCompReward, isGet);
	}

	public void Req_UserTowers()
	{
		CS_UserTowers cS_UserTowers = GenericPool<CS_UserTowers>.Get();
		NetManager.Instance.Send(cS_UserTowers);
		GenericPool<CS_UserTowers>.Release(cS_UserTowers, collectionCheck: false);
	}

	public void Req_TowerInfo(int towerId)
	{
		CS_WorldMainTowerInfo cS_WorldMainTowerInfo = GenericPool<CS_WorldMainTowerInfo>.Get();
		cS_WorldMainTowerInfo.MainTowerId = towerId;
		NetManager.Instance.Send(cS_WorldMainTowerInfo);
		GenericPool<CS_WorldMainTowerInfo>.Release(cS_WorldMainTowerInfo, collectionCheck: false);
	}

	public void Req_LayerFirstReward(int towerId, int layerId)
	{
		if (CanGainLayerFirstPassReward(towerId, layerId))
		{
			CS_GainTowerFloorFirstReward cS_GainTowerFloorFirstReward = GenericPool<CS_GainTowerFloorFirstReward>.Get();
			cS_GainTowerFloorFirstReward.TowerFloorId = layerId;
			NetManager.Instance.Send(cS_GainTowerFloorFirstReward);
			GenericPool<CS_GainTowerFloorFirstReward>.Release(cS_GainTowerFloorFirstReward, collectionCheck: false);
		}
	}

	public void Req_TowerFirstReward(int towerId)
	{
		if (CanGetTowerPassReward(towerId))
		{
			CS_GainMainTowerFirstReward cS_GainMainTowerFirstReward = GenericPool<CS_GainMainTowerFirstReward>.Get();
			cS_GainMainTowerFirstReward.MainTowerId = towerId;
			NetManager.Instance.Send(cS_GainMainTowerFirstReward);
			GenericPool<CS_GainMainTowerFirstReward>.Release(cS_GainMainTowerFirstReward, collectionCheck: false);
		}
	}

	public void Req_TowerDailyReward()
	{
		if (CanGainDailyReward())
		{
			CS_GainDailyMainTowerReward cS_GainDailyMainTowerReward = GenericPool<CS_GainDailyMainTowerReward>.Get();
			NetManager.Instance.Send(cS_GainDailyMainTowerReward);
			GenericPool<CS_GainDailyMainTowerReward>.Release(cS_GainDailyMainTowerReward, collectionCheck: false);
		}
	}

	private void On_SC_UserTowers(IMessage obj)
	{
		if (!(obj is SC_UserTowers sC_UserTowers))
		{
			CSnapLogInstance.Error("SC_UserTowers Error : msg == null");
			return;
		}
		InitServerTowerList(sC_UserTowers.Data);
		if (sC_UserTowers.DailyRewardTime > 0)
		{
			_towerDailyGainTime = sC_UserTowers.DailyRewardTime;
		}
		_towerPassRewardGainIdList.Clear();
		for (int i = 0; i < sC_UserTowers.HasGainedMainTowerId.Count; i++)
		{
			_towerPassRewardGainIdList.Add(sC_UserTowers.HasGainedMainTowerId.get_Item(i));
		}
		foreach (KeyValuePair<int, TowerMain> item in PbConfigManager.GetTables().TbTowerMain.DataMap)
		{
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.TowerList_Mul, item.Key);
		}
	}

	private void On_SC_UpdateUserTowerLayer(IMessage obj)
	{
		if (!(obj is SC_UpdateUserTowerLayer sC_UpdateUserTowerLayer))
		{
			CSnapLogInstance.Error("SC_UpdateUserTowerLayer Error : msg == null");
		}
		else
		{
			UpdateServerTowerList(sC_UpdateUserTowerLayer.Data);
		}
	}

	private void On_SC_WorldMainTowerInfo(IMessage obj)
	{
		if (!(obj is SC_WorldMainTowerInfo sC_WorldMainTowerInfo))
		{
			CSnapLogInstance.Error("请求塔数据失败");
			return;
		}
		Signals.Get<TowerWorldInfoUpdated>().Dispatch(sC_WorldMainTowerInfo.Data);
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.TowerList_Mul, sC_WorldMainTowerInfo.MainTowerId);
	}

	private void On_SC_GainTowerFloorFirstReward(IMessage obj)
	{
		if (!(obj is SC_GainTowerFloorFirstReward sC_GainTowerFloorFirstReward))
		{
			CSnapLogInstance.Error("请求领取层首通数据失败");
		}
		else if (sC_GainTowerFloorFirstReward.ErrorCode == 0)
		{
			_layerServerDic.get_Item(sC_GainTowerFloorFirstReward.TowerFloorId).HasGainFirstReward = true;
			Signals.Get<TowerLayerPassRewardUpdated>().Dispatch(sC_GainTowerFloorFirstReward.TowerFloorId);
			TowerFloor towerFloor = PbConfigManager.GetTables().TbTowerFloor.Get(sC_GainTowerFloorFirstReward.TowerFloorId);
			if (towerFloor == null)
			{
				ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.TowerList_Mul, towerFloor.Tower);
			}
		}
	}

	private void On_SC_GainMainTowerFirstReward(IMessage obj)
	{
		if (!(obj is SC_GainMainTowerFirstReward sC_GainMainTowerFirstReward))
		{
			CSnapLogInstance.Error("请求领取塔首通数据失败");
			return;
		}
		UpdateTowerPassReward(sC_GainMainTowerFirstReward);
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.TowerList_Mul, sC_GainMainTowerFirstReward.MainTowerId);
	}

	private void On_SC_GainDailyMainTowerReward(IMessage obj)
	{
		if (!(obj is SC_GainDailyMainTowerReward msg))
		{
			CSnapLogInstance.Error("请求领取塔每日奖励数据失败");
			return;
		}
		UpdateTowerDailyReward(msg);
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.TowerList_Mul);
	}

	private void InitServerTowerList(RepeatedField<UserTowerLayerInfo> serverData)
	{
		_layerServerDic.Clear();
		if (serverData == null || serverData.Count == 0)
		{
			return;
		}
		foreach (UserTowerLayerInfo serverDatum in serverData)
		{
			if (serverDatum.LayerCfgId != 0)
			{
				_layerServerDic.Add(serverDatum.LayerCfgId, serverDatum);
			}
		}
	}

	private void UpdateServerTowerList(UserTowerLayerInfo serverData)
	{
		_layerServerDic.set_Item(serverData.LayerCfgId, serverData);
		Signals.Get<TowerLayerPassRewardUpdated>().Dispatch(serverData.LayerCfgId);
		TowerFloor towerFloor = PbConfigManager.GetTables().TbTowerFloor.Get(serverData.LayerCfgId);
		if (towerFloor != null)
		{
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.TowerList_Mul, towerFloor.Tower);
		}
	}

	private int SortTower(TowerInfo a_tower, TowerInfo b_tower)
	{
		return a_tower._towerId - b_tower._towerId;
	}

	private void BindProtocal()
	{
		BindServerMessage(typeof(SC_UserInfinitePoiInfo), On_SC_UserInfinitePoiInfo);
		BindServerMessage(typeof(SC_UserTowers), On_SC_UserTowers);
		BindServerMessage(typeof(SC_UpdateUserTowerLayer), On_SC_UpdateUserTowerLayer);
		BindServerMessage(typeof(SC_WorldMainTowerInfo), On_SC_WorldMainTowerInfo);
		BindServerMessage(typeof(SC_GainTowerFloorFirstReward), On_SC_GainTowerFloorFirstReward);
		BindServerMessage(typeof(SC_GainMainTowerFirstReward), On_SC_GainMainTowerFirstReward);
		BindServerMessage(typeof(SC_GainDailyMainTowerReward), On_SC_GainDailyMainTowerReward);
	}

	private void UnbindProtocal()
	{
		UnbindServerMessage(typeof(SC_UserInfinitePoiInfo), On_SC_UserInfinitePoiInfo);
		UnbindServerMessage(typeof(SC_UserTowers), On_SC_UserTowers);
		UnbindServerMessage(typeof(SC_UpdateUserTowerLayer), On_SC_UpdateUserTowerLayer);
		UnbindServerMessage(typeof(SC_WorldMainTowerInfo), On_SC_WorldMainTowerInfo);
		UnbindServerMessage(typeof(SC_GainTowerFloorFirstReward), On_SC_GainTowerFloorFirstReward);
		UnbindServerMessage(typeof(SC_GainMainTowerFirstReward), On_SC_GainMainTowerFirstReward);
		UnbindServerMessage(typeof(SC_GainDailyMainTowerReward), On_SC_GainDailyMainTowerReward);
	}

	private void UpdateTowerPassReward(SC_GainMainTowerFirstReward msg)
	{
		if (msg.ErrorCode == 0)
		{
			_towerPassRewardGainIdList.Add(msg.MainTowerId);
			Signals.Get<TowerPassRewardUpdated>().Dispatch(msg.MainTowerId);
		}
	}

	private void UpdateTowerDailyReward(SC_GainDailyMainTowerReward msg)
	{
		if (msg.ErrorCode == 0)
		{
			_towerDailyGainTime = msg.RewardTime;
		}
		Signals.Get<TowerDailyRewardUpdated>().Dispatch();
	}

	public int GetTowerListRedDot(int towerId)
	{
		if (CanGetTowerPassReward(towerId))
		{
			return 1;
		}
		if (CanGainLayerPassReward(towerId))
		{
			return 1;
		}
		return 0;
	}

	public bool CanGainLayerPassReward(int towerId)
	{
		foreach (UserTowerLayerInfo value in _layerServerDic.Values)
		{
			TowerFloor towerFloor = PbConfigManager.GetTables().TbTowerFloor.Get(value.LayerCfgId);
			if (towerFloor != null && towerFloor.Tower == towerId && CanGainLayerFirstPassReward(towerId, value.LayerCfgId))
			{
				return true;
			}
		}
		return false;
	}
}
