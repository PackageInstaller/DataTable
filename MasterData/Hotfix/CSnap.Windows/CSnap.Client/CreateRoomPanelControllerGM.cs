#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class CreateRoomPanelControllerGM : APanelController
{
	private Dictionary<int, BattleMapBtnItemView> dc_MapItem;

	private Dictionary<int, RoomModeBtnItemView> dc_ModeItem;

	private List<int> lst_RandomMapId;

	private List<int> _lstBattleId;

	private int _defaultMapId;

	private E_Room_Match_Type matchType;

	private ModelRoom _modelRoom;

	private int _mapId;

	private int _modeLobbyId;

	private int _battleId;

	private int _modeParam;

	private int _stageId;

	private bool _showId;

	private bool _showRoom;

	private bool _canCutIn;

	private bool _canWatch;

	private E_SHOW_ROOM_TYPE _showRoomType;

	private bool _isInRoom;

	private List<int> _modeList;

	private List<int> _mapList;

	private MonoCreateRoomPanelControllerGM monoData;

	private List<string> lst_newMatchStageIds;

	public bool IsGmMode { get; private set; }

	protected override void OnInit()
	{
		_modeList = CollectionPool<List<int>, int>.Get();
		GetModeDropDown();
		GetModelTypeDropDown();
	}

	protected override void OnClear()
	{
		if (_modeList != null)
		{
			CollectionPool<List<int>, int>.Release(_modeList);
			_modeList = null;
		}
		if (_mapList != null)
		{
			CollectionPool<List<int>, int>.Release(_mapList);
			_mapList = null;
		}
	}

	protected override void OnOpen()
	{
		_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		monoData.dropdownMode.onValueChanged.AddListener(OnChangeMode);
		monoData.scrollContent.verticalNormalizedPosition = 1f;
		_lstBattleId = CollectionPool<List<int>, int>.Get();
		_mapList = CollectionPool<List<int>, int>.Get();
	}

	protected override void OnClose()
	{
		monoData.dropdownMode.onValueChanged.RemoveListener(OnChangeMode);
	}

	protected override void OnReset()
	{
		RefreshUI();
	}

	private void RefreshUI()
	{
		_defaultMapId = 0;
		_isInRoom = _modelRoom.IsInRoom();
		_showId = true;
		_canCutIn = true;
		RefreshRoomSetting();
		RefreshMode();
	}

	private void RefreshRoomSetting()
	{
		monoData.inputRoomName.enabled = Debug.isDebugBuild;
		if (_isInRoom)
		{
			RoomData curRoomData = _modelRoom.GetCurRoomData();
			monoData.inputRoomName.text = curRoomData.roomName;
			int key = 0;
			_showId = curRoomData.roomSetting.ContainsKey(key) && curRoomData.roomSetting.get_Item(key) == 1;
			key = 2;
			_canCutIn = curRoomData.roomSetting.ContainsKey(key) && curRoomData.roomSetting.get_Item(key) == 1;
			key = 5;
			_canWatch = curRoomData.roomSetting.ContainsKey(key) && curRoomData.roomSetting.get_Item(key) == 1;
			key = 1;
			if (curRoomData.roomSetting.ContainsKey(key) && curRoomData.roomSetting.get_Item(key) == 1)
			{
				_showRoomType = E_SHOW_ROOM_TYPE.All;
				SetShowRoomToggle();
				return;
			}
			key = 4;
			if (curRoomData.roomSetting.ContainsKey(key) && curRoomData.roomSetting.get_Item(key) == 1)
			{
				_showRoomType = E_SHOW_ROOM_TYPE.OnlyFans;
				SetShowRoomToggle();
			}
			else
			{
				_showRoomType = E_SHOW_ROOM_TYPE.None;
				SetShowRoomToggle();
			}
		}
		else
		{
			string roleName = ModelFacade4All.GetModel<ModelPlayer>().RoleName;
			LocalizationManager.Instance.TryGetLanguage(32uL, out var value);
			monoData.inputRoomName.text = string.Format(value, roleName);
			_showId = true;
			_canCutIn = true;
			_canWatch = true;
			_showRoomType = E_SHOW_ROOM_TYPE.All;
			SetShowRoomToggle();
		}
	}

	private void SetShowRoomToggle()
	{
		switch (_showRoomType)
		{
		case E_SHOW_ROOM_TYPE.None:
			monoData.toggleHideRoom.SetIsOn(isOn: true);
			break;
		case E_SHOW_ROOM_TYPE.OnlyFans:
			monoData.toggleShowRoomOnlyFans.SetIsOn(isOn: true);
			break;
		default:
			monoData.toggleShowRoom.SetIsOn(isOn: true);
			break;
		}
	}

	private void RefreshMode()
	{
		if (_isInRoom)
		{
			RoomData curRoomData = _modelRoom.GetCurRoomData();
			_modeLobbyId = curRoomData.lobbyModeId;
			_modeParam = curRoomData.modeParam;
			_stageId = curRoomData.stageId;
			_mapId = curRoomData.mapCfgId;
			_battleId = curRoomData.mapId;
			matchType = curRoomData.matchType;
		}
		else
		{
			_modeLobbyId = 0;
			_modeParam = 0;
			_stageId = 0;
			_mapId = 0;
			_battleId = 0;
			matchType = E_Room_Match_Type.Normal;
		}
		monoData.dropdownModeType.value = 0;
		monoData.dropdownMode.value = 0;
		OnModelTypeDropDownChange(0);
		_modeLobbyId = 0;
		OnChangeMode(0);
	}

	private void GetModeDropDown()
	{
		List<GameModeLobby> dataList = PbConfigManager.GetTables().TbGameModeLobby.DataList;
		_modeList.Clear();
		List<string> list = CollectionPool<List<string>, string>.Get();
		for (int i = 0; i < dataList.Count; i++)
		{
			GameModeLobby gameModeLobby = dataList.get_Item(i);
			if (matchType == E_Room_Match_Type.Match)
			{
				if (gameModeLobby.ModeLabel.Contains(2))
				{
					list.Add(LocalizationManager.Instance.GetLanguage((ulong)gameModeLobby.GameModeName.Value));
					_modeList.Add(gameModeLobby.Id);
				}
			}
			else
			{
				string item = $"{LocalizationManager.Instance.GetLanguage((ulong)gameModeLobby.GameModeName.Value)} {gameModeLobby.Id}";
				list.Add(item);
				_modeList.Add(gameModeLobby.Id);
			}
		}
		UIDropDown dropdownMode = monoData.dropdownMode;
		dropdownMode.ClearOptions();
		dropdownMode.AddOptions(list);
		dropdownMode.value = 0;
		CollectionPool<List<string>, string>.Release(list);
	}

	private void GetModelTypeDropDown()
	{
		List<string> list = CollectionPool<List<string>, string>.Get();
		list.Add("匹配房间");
		list.Add("常规房间");
		list.Add("合作战役");
		UIDropDown dropdownModeType = monoData.dropdownModeType;
		dropdownModeType.onValueChanged.AddListener(OnModelTypeDropDownChange);
		dropdownModeType.ClearOptions();
		dropdownModeType.AddOptions(list);
		dropdownModeType.value = 0;
		CollectionPool<List<string>, string>.Release(list);
	}

	private void OnModelTypeDropDownChange(int index)
	{
		switch (index)
		{
		case 0:
			matchType = E_Room_Match_Type.Match;
			ClearStageDrop();
			GetModeDropDown();
			SetMapList();
			ResetStageId();
			break;
		case 1:
			matchType = E_Room_Match_Type.Normal;
			ClearStageDrop();
			GetModeDropDown();
			SetMapList();
			ResetStageId();
			break;
		case 2:
			matchType = E_Room_Match_Type.NewMatch;
			ClearStageDrop();
			GetModeDropDown();
			_modeLobbyId = 70003;
			ResetInNewMatch();
			break;
		}
	}

	public void SetMapSelect(int mapId, int battleId)
	{
		if (mapId == _mapId && _battleId == battleId)
		{
			return;
		}
		_battleId = battleId;
		for (int i = 0; i < _mapList.Count; i++)
		{
			if (_mapList.get_Item(i) == _mapId)
			{
				monoData.listMapList.GetItemByIndex(i).GetComponent<BattleMapBtnItemView>().Select(selected: false);
				break;
			}
		}
		_mapId = mapId;
		ResetStageId();
	}

	private void SetMapList()
	{
		monoData.listMapList.Clear();
		_mapList.Clear();
		_ = _modeLobbyId;
		monoData.listMapList.gameObject.SetActive(value: true);
		for (int i = 0; i < _lstBattleId.Count; i++)
		{
			int num = _lstBattleId.get_Item(i);
			int sceneIdByIdMS = LevelUtils.GetSceneIdByIdMS(num);
			BaseSceneConfig baseSceneConfig = PbConfigManager.GetTables().TbBaseSceneConfig.Get(sceneIdByIdMS);
			if (baseSceneConfig == null)
			{
				continue;
			}
			GameObject gameObject = monoData.listMapList.AddListItem();
			if (gameObject != null)
			{
				BattleMapBtnItemView component = gameObject.GetComponent<BattleMapBtnItemView>();
				component.Init();
				component.Reset(baseSceneConfig.Id, num);
				_mapList.Add(baseSceneConfig.Id);
				if ((_mapId == 0 && _mapList.Count == 1) || _mapId == baseSceneConfig.Id)
				{
					component.OnClickItemBtn();
				}
			}
		}
		if (monoData.listMapList.GetItemCount() > 0)
		{
			if (matchType == E_Room_Match_Type.Match)
			{
				int index = new System.Random().Next(0, monoData.listMapList.GetItemCount());
				monoData.listMapList.GetItemByIndex(index).GetComponent<BattleMapBtnItemView>().OnClickItemBtn();
			}
			else
			{
				monoData.listMapList.GetItemByIndex(0).GetComponent<BattleMapBtnItemView>().OnClickItemBtn();
			}
		}
		UIUtils.SetActive(monoData.btnCreate.gameObject, monoData.listMapList.GetItemCount() > 0);
		LayoutRebuilder.ForceRebuildLayoutImmediate(monoData.transContent.GetComponent<RectTransform>());
	}

	private void OnChangeMode(int index)
	{
		if (!IsVisible)
		{
			return;
		}
		int num = _modeList.get_Item(index);
		if (_modeLobbyId == num)
		{
			return;
		}
		_modeLobbyId = num;
		_mapId = (_isInRoom ? _modelRoom.GetCurRoomData().mapCfgId : 0);
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(_modeLobbyId);
		_lstBattleId.Clear();
		foreach (int key in gameModeLobby.MapPool.Keys)
		{
			_lstBattleId.Add(key);
		}
		SetMapList();
	}

	private void OnClickCreateBtn()
	{
		if (string.IsNullOrEmpty(monoData.inputRoomName.text))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9044uL);
			return;
		}
		int modeParam = 0;
		if (_mapId <= 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9045uL);
			return;
		}
		int num = 0;
		if (_modeLobbyId == 1101)
		{
			HashSet<int> hashSet = CollectionPool<HashSet<int>, int>.Get();
			InfinityModeLevel infinityModeLevel = PbConfigManager.GetTables().TbInfinityModeLevel.Get(1001);
			if (infinityModeLevel != null)
			{
				int[][] mapGroup = infinityModeLevel.MapGroup;
				foreach (int[] array in mapGroup)
				{
					hashSet.Add(array[0]);
				}
			}
			List<int> list = CollectionPool<List<int>, int>.Get();
			foreach (PVEPOIStageGroupConfig data in PbConfigManager.GetTables().TbPVEPOIStageGroupConfig.DataList)
			{
				if (data.StageLaunchIDMS == _battleId && (hashSet.Count == 0 || hashSet.Contains(data.Id)))
				{
					list.Add(data.Id);
				}
			}
			int count = list.Count;
			if (count > 0)
			{
				if (1 == count)
				{
					num = list.get_Item(0);
				}
				else
				{
					int index = (int)Time.realtimeSinceStartup % count;
					num = list.get_Item(index);
				}
			}
			CollectionPool<HashSet<int>, int>.Release(hashSet);
			CollectionPool<List<int>, int>.Release(list);
			if (num == 0)
			{
				Log.Error($"[LevelProcess]Exception Create PVE Room But MapGroupId Is 0!!! BattleId : 【{_battleId}】 InfinityModeLevelId : 【{1001}】");
			}
		}
		if (_isInRoom)
		{
			RoomData curRoomData = _modelRoom.GetCurRoomData();
			_modelRoom.CS_ChangeBattleRoomSetting(curRoomData.roomId, _battleId, _modeLobbyId, matchType, modeParam, num, _showRoomType, _showId, _canWatch, _canCutIn);
		}
		else
		{
			_modelRoom.CS_CreateBattleRoom(_battleId, _modeLobbyId, monoData.inputRoomName.text, matchType, modeParam, num, _showRoomType, _showId, _canWatch, _canCutIn);
		}
	}

	private void ResetStageId()
	{
		ClearStageDrop();
		UIDropDown dropdownStageID = monoData.dropdownStageID;
		List<string> list = new List<string>();
		list.Add("None");
		dropdownStageID.AddOptions(list);
		dropdownStageID.value = 0;
		monoData.inputParam.text = string.Empty;
		if (matchType != E_Room_Match_Type.Normal)
		{
			monoData.inputParam.enabled = false;
			return;
		}
		if (_mapId <= 0)
		{
			monoData.inputParam.enabled = false;
			return;
		}
		monoData.inputParam.enabled = true;
		dropdownStageID.ClearOptions();
		foreach (PVEPOIStageGroupConfig data in PbConfigManager.GetTables().TbPVEPOIStageGroupConfig.DataList)
		{
			if (data.StageLaunchIDMS == _battleId)
			{
				int id = data.Id;
				list.Add($"{id.ToString()}|{_battleId}_{data.StageLaunchExtendModeID}");
			}
		}
		dropdownStageID.AddOptions(list);
		if (!_isInRoom)
		{
			return;
		}
		RoomData curRoomData = _modelRoom.GetCurRoomData();
		if (curRoomData.mapId != _battleId)
		{
			return;
		}
		if (curRoomData.modeParam != 0)
		{
			monoData.inputParam.text = curRoomData.modeParam.ToString();
		}
		if (curRoomData.stageId == 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			string value = list.get_Item(i);
			if (curRoomData.stageId.ToString().Equals(value))
			{
				dropdownStageID.value = i;
				break;
			}
		}
	}

	private void ClearStageDrop()
	{
		UIDropDown dropdownStageID = monoData.dropdownStageID;
		dropdownStageID.onValueChanged.RemoveListener(OnChangeStage);
		dropdownStageID.ClearOptions();
	}

	private void OnClickOkBtn()
	{
		if (string.IsNullOrEmpty(monoData.inputRoomName.text))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9044uL);
			return;
		}
		int modeParam = (int.TryParse(monoData.inputParam.text, out var result) ? result : 0);
		if (matchType == E_Room_Match_Type.NewMatch)
		{
			if (_isInRoom)
			{
				RoomData curRoomData = _modelRoom.GetCurRoomData();
				_modelRoom.CS_ChangeBattleRoomSetting(curRoomData.roomId, _battleId, _modeLobbyId, matchType, modeParam, _stageId, _showId, _showRoom, _canCutIn);
			}
			else
			{
				_modelRoom.CS_CreateBattleRoom(_battleId, _modeLobbyId, monoData.inputRoomName.text, matchType, modeParam, _stageId, _showId, _showRoomType, _canCutIn, 1);
			}
			return;
		}
		if (_mapId <= 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9045uL);
			return;
		}
		int stageId = 0;
		string[] array = monoData.dropdownStageID.captionText.text.Split('|');
		if (array.Length == 0)
		{
			Debug.LogError($"CreateRoomPanelController:Not a valid Stage Command: {array},split by |");
		}
		else
		{
			int.TryParse(array[0], out var result2);
			stageId = result2;
		}
		if (_isInRoom)
		{
			RoomData curRoomData2 = _modelRoom.GetCurRoomData();
			_modelRoom.CS_ChangeBattleRoomSetting(curRoomData2.roomId, _battleId, _modeLobbyId, matchType, modeParam, stageId, _showId, _showRoom, _canCutIn);
		}
		else
		{
			_modelRoom.CS_CreateBattleRoom(_battleId, _modeLobbyId, monoData.inputRoomName.text, matchType, modeParam, stageId, _showId, _showRoomType, _canCutIn, 1);
		}
	}

	private void OnClickCloseBtn()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("CreateRoomPanelControllerGM");
	}

	private void ResetInNewMatch()
	{
		ResetNewMatchStageId();
	}

	private void ResetNewMatchStageId()
	{
		UIDropDown dropdownStageID = monoData.dropdownStageID;
		dropdownStageID.onValueChanged.RemoveListener(OnChangeStage);
		dropdownStageID.ClearOptions();
		lst_newMatchStageIds = CollectionPool<List<string>, string>.Get();
		List<string> list = new List<string>();
		TbPVEPOIStageGroupConfig tbPVEPOIStageGroupConfig = PbConfigManager.GetTables().TbPVEPOIStageGroupConfig;
		int num = 0;
		Dictionary<int, int> mapPool = PbConfigManager.GetTables().TbGameModeLobby.Get(_modeLobbyId).MapPool;
		Debug.LogError("mapPool" + mapPool.Count);
		foreach (int key in mapPool.Keys)
		{
			if (num == 0)
			{
				num = key;
				break;
			}
		}
		foreach (PVEPOIStageGroupConfig data in tbPVEPOIStageGroupConfig.DataList)
		{
			if (data.StageLaunchIDMS == num)
			{
				List<string> list2 = lst_newMatchStageIds;
				int id = data.Id;
				list2.Add(id.ToString());
			}
		}
		dropdownStageID.AddOptions(lst_newMatchStageIds);
		dropdownStageID.value = 0;
		if (_isInRoom)
		{
			RoomData curRoomData = _modelRoom.GetCurRoomData();
			if (curRoomData.mapId != _battleId)
			{
				return;
			}
			if (curRoomData.modeParam != 0)
			{
				monoData.inputParam.text = curRoomData.modeParam.ToString();
			}
			if (curRoomData.stageId != 0)
			{
				for (int i = 0; i < list.Count; i++)
				{
					string value = list.get_Item(i);
					if (curRoomData.stageId.ToString().Equals(value))
					{
						dropdownStageID.value = i;
						break;
					}
				}
			}
		}
		dropdownStageID.onValueChanged.AddListener(OnChangeStage);
		OnChangeStage(0);
	}

	private void OnChangeStage(int index)
	{
		if (int.TryParse(lst_newMatchStageIds.get_Item(index), out var result))
		{
			_stageId = result;
			PVEPOIStageGroupConfig pVEPOIStageGroupConfig = PbConfigManager.GetTables().TbPVEPOIStageGroupConfig.Get(result);
			_battleId = pVEPOIStageGroupConfig.StageLaunchIDMS;
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoCreateRoomPanelControllerGM>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnCreate.onClick.AddListener(OnClickOkBtn);
	}

	protected override void RemoveListeners()
	{
		monoData.btnCreate.onClick.RemoveListener(OnClickOkBtn);
	}
}
