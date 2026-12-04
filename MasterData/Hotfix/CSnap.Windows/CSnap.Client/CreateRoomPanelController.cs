using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class CreateRoomPanelController : APanelController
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

	private MonoCreateRoomPanelController monoData;

	private string _roomNameStr;

	private string _roomName;

	protected override void OnInit()
	{
		_modeList = CollectionPool<List<int>, int>.Get();
		GetModeDropDown();
		LocalizationManager.Instance.TryGetLanguage(32uL, out _roomNameStr);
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
		UIUtils.SetActive(monoData.btnShowgm.gameObject, flag: false);
		monoData.scrollContent.verticalNormalizedPosition = 1f;
		UIUtils.SetActive(monoData.btnShowgm.gameObject, flag: false);
		UIUtils.SetActive(monoData.grpRoomWatch.gameObject, flag: false);
		_canWatch = false;
		lst_RandomMapId = CollectionPool<List<int>, int>.Get();
		_lstBattleId = CollectionPool<List<int>, int>.Get();
		dc_MapItem = CollectionPool<Dictionary<int, BattleMapBtnItemView>, KeyValuePair<int, BattleMapBtnItemView>>.Get();
		dc_ModeItem = CollectionPool<Dictionary<int, RoomModeBtnItemView>, KeyValuePair<int, RoomModeBtnItemView>>.Get();
		_mapList = CollectionPool<List<int>, int>.Get();
		if ((bool)(ParentUI as RoomWindowController))
		{
			monoData.ComTitleBar.TxtTitle.SetText(97uL);
		}
		else if ((bool)(ParentUI as RoomListWindowController))
		{
			monoData.ComTitleBar.TxtTitle.SetText(30uL);
		}
	}

	protected override void OnClose()
	{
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
		_canCutIn = false;
		RefreshRoomSetting();
		RefreshMode();
	}

	private void RefreshRoomSetting()
	{
		monoData.inputRoomName.enabled = false;
		if (_isInRoom)
		{
			RoomData curRoomData = _modelRoom.GetCurRoomData();
			_roomName = curRoomData.roomName;
			monoData.inputRoomName.text = string.Format(_roomNameStr, curRoomData.roomName);
			int key = 0;
			_showId = curRoomData.roomSetting.ContainsKey(key) && curRoomData.roomSetting.get_Item(key) == 1;
			key = 2;
			_canCutIn = curRoomData.roomSetting.ContainsKey(key) && curRoomData.roomSetting.get_Item(key) == 1;
			_canWatch = false;
			key = 1;
			if (curRoomData.roomSetting.ContainsKey(key) && curRoomData.roomSetting.get_Item(key) == 1)
			{
				key = 4;
				if (curRoomData.roomSetting.ContainsKey(key) && curRoomData.roomSetting.get_Item(key) == 1)
				{
					_showRoomType = E_SHOW_ROOM_TYPE.OnlyFans;
					SetShowRoomToggle();
				}
				else
				{
					_showRoomType = E_SHOW_ROOM_TYPE.All;
					SetShowRoomToggle();
				}
			}
			else
			{
				_showRoomType = E_SHOW_ROOM_TYPE.None;
				SetShowRoomToggle();
			}
		}
		else
		{
			_roomName = ModelFacade4All.GetModel<ModelPlayer>().RoleName;
			monoData.inputRoomName.text = string.Format(_roomNameStr, _roomName);
			_showId = true;
			_canCutIn = false;
			_canWatch = false;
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
		int num = 0;
		for (int i = 0; i < _modeList.Count; i++)
		{
			if (_modeList.get_Item(i) == _modeLobbyId)
			{
				num = i;
				break;
			}
		}
		monoData.dropdownMode.value = num;
		_modeLobbyId = 0;
		OnChangeMode(num);
	}

	private void GetModeDropDown()
	{
		List<GameModeLobby> dataList = PbConfigManager.GetTables().TbGameModeLobby.DataList;
		_modeList.Clear();
		List<string> list = CollectionPool<List<string>, string>.Get();
		for (int i = 0; i < dataList.Count; i++)
		{
			GameModeLobby gameModeLobby = dataList.get_Item(i);
			bool flag = Debug.isDebugBuild || !gameModeLobby.IsTest;
			if (!gameModeLobby.ModeLabel.Contains(1) && !gameModeLobby.ModeLabel.Contains(5) && flag && gameModeLobby.ModeLabel.Contains(4))
			{
				list.Add(LocalizationManager.Instance.GetLanguage((ulong)gameModeLobby.GameModeName.Value));
				_modeList.Add(gameModeLobby.Id);
			}
		}
		UIDropDown dropdownMode = monoData.dropdownMode;
		dropdownMode.ClearOptions();
		dropdownMode.AddOptions(list);
		dropdownMode.value = 0;
		CollectionPool<List<string>, string>.Release(list);
	}

	public void SetMapSelect(int mapId, int battleId)
	{
		if (mapId == _mapId && _battleId == battleId)
		{
			return;
		}
		for (int i = 0; i < _mapList.Count; i++)
		{
			if (_mapList.get_Item(i) == _battleId)
			{
				monoData.listMapList.GetItemByIndex(i).GetComponent<BattleMapBtnItemView>().Select(selected: false);
				break;
			}
		}
		_battleId = battleId;
		_mapId = mapId;
	}

	private void SetMapList()
	{
		monoData.listMapList.Clear();
		_mapList.Clear();
		_ = _modeLobbyId;
		matchType = E_Room_Match_Type.Normal;
		bool flag = false;
		BattleMapBtnItemView battleMapBtnItemView = null;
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
				_mapList.Add(num);
				if (i == 0)
				{
					battleMapBtnItemView = component;
				}
				if ((_mapId == 0 && _mapList.Count == 1) || _battleId == baseSceneConfig.Id)
				{
					component.OnClickItemBtn();
					flag = true;
				}
			}
		}
		if (!flag && battleMapBtnItemView != null)
		{
			battleMapBtnItemView.OnClickItemBtn();
		}
		UIUtils.SetActive(monoData.btnCreate.gameObject, monoData.listMapList.GetItemCount() > 0);
		LayoutRebuilder.ForceRebuildLayoutImmediate(monoData.transContent.GetComponent<RectTransform>());
	}

	private void OnShowRoomToggle(bool isShow)
	{
		if (isShow)
		{
			_showRoomType = E_SHOW_ROOM_TYPE.All;
		}
	}

	private void OnHideRoomToggle(bool isShow)
	{
		if (isShow)
		{
			_showRoomType = E_SHOW_ROOM_TYPE.None;
		}
	}

	private void OnShowRoomOnlyFansToggle(bool value)
	{
		if (value)
		{
			_showRoomType = E_SHOW_ROOM_TYPE.OnlyFans;
		}
	}

	private void OnShowRoomIdToggle(bool value)
	{
		if (!_showId)
		{
			_showId = true;
		}
	}

	private void OnHideRoomIdToggle(bool value)
	{
		if (_showId)
		{
			_showId = false;
		}
	}

	private void OnWatchEveryoneToggle(bool value)
	{
		if (value)
		{
			_canWatch = false;
		}
	}

	private void OnWatchOnlyFansToggle(bool value)
	{
		if (value)
		{
			_canWatch = false;
		}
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
		SubpackageDownloadUnitManager.Instance.CheckModeMapDownload(_modeLobbyId, (bool result) =>
		{
			int stageId = 0;
			if (_isInRoom)
			{
				RoomData curRoomData = _modelRoom.GetCurRoomData();
				_modelRoom.CS_ChangeBattleRoomSetting(curRoomData.roomId, _battleId, _modeLobbyId, matchType, modeParam, stageId, _showRoomType, _showId, _canWatch, _canCutIn);
			}
			else
			{
				_modelRoom.CS_CreateBattleRoom(_battleId, _modeLobbyId, _roomName, matchType, modeParam, stageId, _showRoomType, _showId, _canWatch, _canCutIn);
			}
		});
	}

	private void ShowGM()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("CreateRoomPanelControllerGM");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoCreateRoomPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.toggleShowRoom.onValueChanged.AddListener(OnShowRoomToggle);
		monoData.toggleHideRoom.onValueChanged.AddListener(OnHideRoomToggle);
		monoData.toggleShowRoomOnlyFans.onValueChanged.AddListener(OnShowRoomOnlyFansToggle);
		monoData.toggleShowRoomId.onValueChanged.AddListener(OnShowRoomIdToggle);
		monoData.toggleHideRoomId.onValueChanged.AddListener(OnHideRoomIdToggle);
		monoData.toggleWatchEveryone.onValueChanged.AddListener(OnWatchEveryoneToggle);
		monoData.toggleWatchOnlyFans.onValueChanged.AddListener(OnWatchOnlyFansToggle);
		monoData.btnCreate.onClick.AddListener(OnClickCreateBtn);
		monoData.dropdownMode.onValueChanged.AddListener(OnChangeMode);
		monoData.btnShowgm.onClick.AddListener(ShowGM);
	}

	protected override void RemoveListeners()
	{
		monoData.toggleShowRoom.onValueChanged.RemoveListener(OnShowRoomToggle);
		monoData.toggleHideRoom.onValueChanged.RemoveListener(OnHideRoomToggle);
		monoData.toggleShowRoomOnlyFans.onValueChanged.RemoveListener(OnShowRoomOnlyFansToggle);
		monoData.toggleShowRoomId.onValueChanged.RemoveListener(OnShowRoomIdToggle);
		monoData.toggleHideRoomId.onValueChanged.RemoveListener(OnHideRoomIdToggle);
		monoData.toggleWatchEveryone.onValueChanged.RemoveListener(OnWatchEveryoneToggle);
		monoData.toggleWatchOnlyFans.onValueChanged.RemoveListener(OnWatchOnlyFansToggle);
		monoData.btnCreate.onClick.RemoveListener(OnClickCreateBtn);
		monoData.dropdownMode.onValueChanged.RemoveListener(OnChangeMode);
		monoData.btnShowgm.onClick.RemoveListener(ShowGM);
	}
}
