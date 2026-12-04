using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoomListWindowController : AWindowController
{
	private const int _maxLength = 20;

	private Dictionary<uint, RoomData> dc_RoomData;

	private RoomData _curRoomData;

	private ModelRoom _modelRoom;

	private MonoRoomListWindowController monoData;

	private List<RoomData> roomList;

	private int _selectModeId;

	private int _selectMapId;

	private bool _onlyShowWait;

	private bool _searchStr;

	private int inputRoomId;

	private List<int> _modeList;

	private List<int> _mapList;

	private int _tmpSelectModeId;

	private int _tmpSelectMapId;

	private bool _tmpOnlyShowWait;

	private bool _firstUpdate;

	private bool _isLoaded;

	private int _curRoomNum;

	private int _itemCountOnePage;

	protected override void OnInit()
	{
		_modeList = CollectionPool<List<int>, int>.Get();
		_mapList = CollectionPool<List<int>, int>.Get();
		GetModeDropDown();
		GetMapDropDown();
		UISelectScrollView scrollRoomlist = monoData.scrollRoomlist;
		float y = scrollRoomlist.spacing.y;
		_itemCountOnePage = Mathf.FloorToInt(scrollRoomlist.GetComponent<RectTransform>().rect.height / (scrollRoomlist.itemTemplate.rect.height + y));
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
		ClearRoomList();
		_firstUpdate = true;
		_selectModeId = 0;
		_selectMapId = 0;
		_onlyShowWait = false;
		_searchStr = false;
		inputRoomId = 0;
		_tmpSelectModeId = 0;
		_tmpSelectMapId = 0;
		_tmpOnlyShowWait = false;
		_curRoomData = default;
		monoData.toggleOnlyWaiting.isOn = false;
		monoData.dropdownMode.value = 0;
		monoData.dropdownMap.value = 0;
		UIUtils.SetActive(monoData.dropdownMode.gameObject, flag: true);
		UIUtils.SetActive(monoData.dropdownMap.gameObject, flag: true);
		monoData.inputText.text = string.Empty;
		UIUtils.SetActive(monoData.btnDelete.gameObject, flag: false);
		UIUtils.SetActive(monoData.toggleOnlyWaiting.gameObject, flag: true);
		roomList = CollectionPool<List<RoomData>, RoomData>.Get();
		_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		_modelRoom.CS_ViewBattleRoom();
		dc_RoomData = CollectionPool<Dictionary<uint, RoomData>, KeyValuePair<uint, RoomData>>.Get();
		monoData.btnEnter.isGrey = false;
		Signals.Get<RefreshRoomListSignal>().AddListener(OnRefreshRoomList);
		monoData.btnDisabled.interactable = false;
		UIUtils.SetActive(monoData.goEmpty, flag: true);
		UIUtils.SetActive(monoData.transRoomList.gameObject, flag: false);
		monoData.scrollRoomlist.scrollView.onValueChanged.AddListener(OnScrollValueChange);
	}

	private void OnScrollValueChange(Vector2 value)
	{
		if (!_isLoaded && value.y < 0f && _modelRoom.CurRoomNum < _modelRoom.RoomMaxCount)
		{
			_curRoomNum = _modelRoom.CurRoomNum;
			_isLoaded = true;
			UIUtils.SetActive(monoData.transScrollMask.gameObject, flag: true);
			_modelRoom.CS_ViewBattleRoom(refresh: false);
		}
	}

	private void OnInTransitionFinished(IUIScreenController screen)
	{
	}

	protected override void OnClose()
	{
		monoData.scrollRoomlist.scrollView.onValueChanged.RemoveListener(OnScrollValueChange);
		_modelRoom.CS_ExitViewBattleRoom();
		Signals.Get<RefreshRoomListSignal>().RemoveListener(OnRefreshRoomList);
		ClearRoomList();
		if (dc_RoomData != null)
		{
			CollectionPool<Dictionary<uint, RoomData>, KeyValuePair<uint, RoomData>>.Release(dc_RoomData);
			dc_RoomData = null;
		}
	}

	protected override void OnReset()
	{
		if (_modelRoom.IsInRoom())
		{
			_modelRoom.EnterRoomWindow();
		}
	}

	private void GetModeDropDown()
	{
		List<GameModeLobby> dataList = PbConfigManager.GetTables().TbGameModeLobby.DataList;
		_modeList.Clear();
		List<string> list = CollectionPool<List<string>, string>.Get();
		string language = LocalizationManager.Instance.GetLanguage(84uL);
		list.Add(language);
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

	private void GetMapDropDown()
	{
		List<BaseSceneConfig> dataList = PbConfigManager.GetTables().TbBaseSceneConfig.DataList;
		_mapList.Clear();
		List<string> list = CollectionPool<List<string>, string>.Get();
		string language = LocalizationManager.Instance.GetLanguage(84uL);
		list.Add(language);
		for (int i = 0; i < dataList.Count; i++)
		{
			BaseSceneConfig baseSceneConfig = dataList.get_Item(i);
			if (baseSceneConfig.RoomShow != 0)
			{
				list.Add(LocalizationManager.Instance.GetLanguage((ulong)baseSceneConfig.Name.Value));
				_mapList.Add(baseSceneConfig.Id);
			}
		}
		UIDropDown dropdownMap = monoData.dropdownMap;
		dropdownMap.ClearOptions();
		dropdownMap.AddOptions(list);
		dropdownMap.value = 0;
		CollectionPool<List<string>, string>.Release(list);
	}

	private void ClearRoomList()
	{
		monoData.scrollRoomlist.Clear();
		if (dc_RoomData != null)
		{
			dc_RoomData.Clear();
		}
		if (roomList != null)
		{
			CollectionPool<List<RoomData>, RoomData>.Release(roomList);
			roomList = null;
		}
		_isLoaded = false;
		UIUtils.SetActive(monoData.transScrollMask.gameObject, flag: false);
	}

	private void RefreshRoomList()
	{
		uint selectRoomId = _curRoomData.roomId;
		_curRoomData = default;
		dc_RoomData.Clear();
		roomList.Clear();
		monoData.scrollRoomlist.Clear();
		foreach (RoomData value in _modelRoom.GetRoomMap().Values)
		{
			if (!value.roomSetting.ContainsKey(1) || value.roomSetting.get_Item(1) != 1 || (_selectModeId != 0 && value.lobbyModeId != _selectModeId) || (_selectMapId != 0 && value.mapCfgId != _selectMapId) || (_onlyShowWait && value.state >= E_Battle_Room_State.Fighting))
			{
				continue;
			}
			if (_searchStr)
			{
				uint roomId = value.roomId;
				if (!roomId.ToString().Contains(inputRoomId.ToString()))
				{
					continue;
				}
			}
			dc_RoomData.Add(value.roomId, value);
			roomList.Add(value);
		}
		if (roomList.Count > 0)
		{
			roomList.Sort((RoomData x, RoomData y) => x.roomId.CompareTo(y.roomId));
			int num = roomList.FindIndex((RoomData roomData) => roomData.roomId == selectRoomId);
			num = ((num != -1) ? num : 0);
			if (_firstUpdate)
			{
				_firstUpdate = false;
				monoData.scrollRoomlist.UpdateScrollView(roomList, num);
			}
			else
			{
				monoData.scrollRoomlist.UpdateScrollViewWithoutPos(roomList);
			}
			monoData.scrollRoomlist.SetSelectChangeCallback(OnSelectRoom);
			OnSelectRoom(-1, num);
		}
		bool flag = roomList.Count == 0;
		UIUtils.SetActive(monoData.goEmpty, flag);
		UIUtils.SetActive(monoData.transRoomList.gameObject, !flag);
		if (flag)
		{
			monoData.scrollRoomlist.Clear();
			UIUtils.SetActive(monoData.btnEnter.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnDisabled.gameObject, flag: true);
		}
	}

	private void OnRefreshRoomList()
	{
		if (!_isLoaded)
		{
			RefreshRoomList();
			return;
		}
		dc_RoomData.Clear();
		roomList.Clear();
		foreach (RoomData value in _modelRoom.GetRoomMap().Values)
		{
			if (!value.roomSetting.ContainsKey(1) || value.roomSetting.get_Item(1) != 1 || (_selectModeId != 0 && value.lobbyModeId != _selectModeId) || (_selectMapId != 0 && value.mapCfgId != _selectMapId) || (_onlyShowWait && value.state >= E_Battle_Room_State.Fighting))
			{
				continue;
			}
			if (_searchStr)
			{
				uint roomId = value.roomId;
				if (!roomId.ToString().Contains(inputRoomId.ToString()))
				{
					continue;
				}
			}
			dc_RoomData.Add(value.roomId, value);
			roomList.Add(value);
		}
		if (roomList.Count > 0)
		{
			roomList.Sort((RoomData x, RoomData y) => x.roomId.CompareTo(y.roomId));
			monoData.scrollRoomlist.UpdateScrollViewWithoutPos(roomList);
			_curRoomNum = 0;
		}
		bool flag = roomList.Count == 0;
		UIUtils.SetActive(monoData.goEmpty, flag);
		UIUtils.SetActive(monoData.transRoomList.gameObject, !flag);
		if (flag)
		{
			monoData.scrollRoomlist.Clear();
			UIUtils.SetActive(monoData.btnEnter.gameObject, flag: false);
			UIUtils.SetActive(monoData.btnDisabled.gameObject, flag: true);
		}
		UIUtils.SetActive(monoData.transScrollMask.gameObject, flag: false);
		_isLoaded = false;
	}

	public void OnSelectRoom(int oldIdx, int newIdx)
	{
		if (newIdx >= 0)
		{
			SelectRoom(roomList.get_Item(newIdx).roomId);
		}
	}

	public void SelectRoom(uint roomId)
	{
		if (dc_RoomData.TryGetValue(roomId, out var value))
		{
			_curRoomData = value;
			bool flag = _curRoomData.curUserNum >= _curRoomData.maxUserNum;
			bool flag2 = _curRoomData.curWatcherNum >= _curRoomData.maxWatcherNum;
			bool flag3 = _curRoomData.state == E_Battle_Room_State.Fighting;
			bool flag4 = false;
			bool flag5 = (!flag && !flag3) || (!flag2 & flag4);
			UIUtils.SetActive(monoData.btnEnter.gameObject, flag5);
			UIUtils.SetActive(monoData.btnDisabled.gameObject, !flag5);
		}
	}

	private void OnClickEnterBtn()
	{
		if (roomList.Count != 0)
		{
			if (_curRoomData.roomId == 0)
			{
				_curRoomData = roomList.get_Item(0);
			}
			if (_curRoomData.state == E_Battle_Room_State.Waiting || (_curRoomData.state == E_Battle_Room_State.Fighting && !_curRoomData.roomSetting.ContainsKey(2) && (!_curRoomData.roomSetting.ContainsKey(2) || _curRoomData.roomSetting.get_Item(2) != 0)))
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9037uL);
			}
			else if (_modelRoom.IsInBattleTeam())
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(18128uL);
			}
			else
			{
				_modelRoom.CS_EnterBattleRoom(_curRoomData.roomId);
			}
		}
	}

	private void OnClickCreateBtn()
	{
		if (_modelRoom.IsInBattleTeam())
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(18128uL);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("CreateRoomPanelController", "RoomListWindowController");
		}
	}

	private void OnClickRefreshBtn()
	{
		_modelRoom.CS_ViewBattleRoom();
	}

	private void OnClickAddDeleteBtn()
	{
		UIUtils.SetActive(monoData.btnDelete.gameObject, flag: false);
		if (!string.IsNullOrEmpty(monoData.inputText.text))
		{
			monoData.inputText.text = string.Empty;
			if (_tmpSelectModeId != 0)
			{
				_selectModeId = _tmpSelectModeId;
				_tmpSelectModeId = 0;
			}
			if (_tmpSelectMapId != 0)
			{
				_selectMapId = _tmpSelectMapId;
				_tmpSelectMapId = 0;
			}
			if (_tmpOnlyShowWait)
			{
				_onlyShowWait = _tmpOnlyShowWait;
				_tmpOnlyShowWait = false;
			}
			UIUtils.SetActive(monoData.toggleOnlyWaiting.gameObject, flag: true);
			UIUtils.SetActive(monoData.dropdownMode.gameObject, flag: true);
			UIUtils.SetActive(monoData.dropdownMap.gameObject, flag: true);
			if (_searchStr)
			{
				_modelRoom.CS_ViewBattleRoom();
				_searchStr = false;
				inputRoomId = 0;
			}
		}
	}

	private void OnClickAddSearchBtn()
	{
		string text = monoData.inputText.text;
		if (string.IsNullOrEmpty(text))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110104uL);
			return;
		}
		if (!int.TryParse(text, out inputRoomId))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110104uL);
			return;
		}
		_tmpSelectModeId = _selectModeId;
		_tmpSelectMapId = _selectMapId;
		_tmpOnlyShowWait = _onlyShowWait;
		_selectModeId = 0;
		_selectMapId = 0;
		_onlyShowWait = false;
		_searchStr = true;
		UIUtils.SetActive(monoData.toggleOnlyWaiting.gameObject, flag: false);
		UIUtils.SetActive(monoData.dropdownMode.gameObject, flag: false);
		UIUtils.SetActive(monoData.dropdownMap.gameObject, flag: false);
		_modelRoom.CS_ViewBattleRoom(refresh: true, inputRoomId);
	}

	private void OnClickOnlyWaiting(bool value)
	{
		if (IsVisible)
		{
			_onlyShowWait = value;
			Debug.Log($"_onlyShowWait = {_onlyShowWait}");
			RefreshRoomList();
		}
	}

	private void OnChangeMode(int index)
	{
		if (IsVisible)
		{
			if (index == 0)
			{
				Debug.Log($"_selectModeId = {_selectModeId}");
				_selectModeId = 0;
				RefreshRoomList();
			}
			else
			{
				_selectModeId = _modeList.get_Item(index - 1);
				RefreshRoomList();
				Debug.Log($"_selectModeId = {_selectModeId}");
			}
		}
	}

	private void OnChangeMap(int index)
	{
		if (IsVisible)
		{
			if (index == 0)
			{
				Debug.Log($"_selectMapId = {_selectMapId}");
				_selectMapId = 0;
				RefreshRoomList();
			}
			else
			{
				_selectMapId = _mapList.get_Item(index - 1);
				RefreshRoomList();
				Debug.Log($"_selectMapId = {_selectMapId}");
			}
		}
	}

	private void OnInputValueChanged(string newValue)
	{
		if (!IsVisible)
		{
			return;
		}
		if (string.IsNullOrEmpty(newValue))
		{
			UIUtils.SetActive(monoData.btnDelete.gameObject, flag: false);
			return;
		}
		UIUtils.SetActive(monoData.btnDelete.gameObject, flag: true);
		string text = newValue.Replace("\n", string.Empty).Replace(" ", string.Empty);
		if (text.Length > 20)
		{
			text = text.Substring(0, 20);
		}
		if (monoData.inputText.text != text)
		{
			monoData.inputText.text = text;
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoRoomListWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnEnter.onClick.AddListener(OnClickEnterBtn);
		monoData.btnCreate.onClick.AddListener(OnClickCreateBtn);
		monoData.btnRefresh.onClick.AddListener(OnClickRefreshBtn);
		monoData.btnDelete.onClick.AddListener(OnClickAddDeleteBtn);
		monoData.btnSearch.onClick.AddListener(OnClickAddSearchBtn);
		monoData.dropdownMode.onValueChanged.AddListener(OnChangeMode);
		monoData.dropdownMap.onValueChanged.AddListener(OnChangeMap);
		monoData.toggleOnlyWaiting.onValueChanged.AddListener(OnClickOnlyWaiting);
		monoData.inputText.onValueChanged.AddListener(OnInputValueChanged);
	}

	protected override void RemoveListeners()
	{
		monoData.btnEnter.onClick.RemoveListener(OnClickEnterBtn);
		monoData.btnCreate.onClick.RemoveListener(OnClickCreateBtn);
		monoData.btnRefresh.onClick.RemoveListener(OnClickRefreshBtn);
		monoData.btnDelete.onClick.RemoveListener(OnClickAddDeleteBtn);
		monoData.btnSearch.onClick.RemoveListener(OnClickAddSearchBtn);
		monoData.dropdownMode.onValueChanged.RemoveListener(OnChangeMode);
		monoData.dropdownMap.onValueChanged.RemoveListener(OnChangeMap);
		monoData.toggleOnlyWaiting.onValueChanged.RemoveListener(OnClickOnlyWaiting);
		monoData.inputText.onValueChanged.RemoveListener(OnInputValueChanged);
	}
}
