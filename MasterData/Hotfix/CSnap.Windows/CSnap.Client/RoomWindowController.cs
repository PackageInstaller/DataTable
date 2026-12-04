#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class RoomWindowController : AWindowController
{
	private enum LanguageID
	{
		AddAllAi = 965,
		RemoveAllAi
	}

	private List<RoomUserData> _lstUsers;

	private List<RoomUserData> _lstWatchers;

	private int _selectWatcherIndex;

	private RoomData _curRoomData;

	private RoomUserItemView _curRoomUserItem;

	private ModelRoom _modelRoom;

	private ulong _userId;

	private bool _isOwner;

	private bool _isPrepare;

	private int _curPos;

	private bool _isWatcher;

	private int _launchPos;

	private int _targetPos;

	private float _timeLimit;

	private float _deltaTime;

	private MonoRoomWindowController monoData;

	private uint _timerId;

	private Animation _exchangeAnim;

	private const string ANIM_EXCHANGE_IN = "Ani_RoomWindowController_Exchange_In";

	private const string ANIM_EXCHANGE_OUT = "Ani_RoomWindowController_Exchange_Out";

	private float _exchangeInLength;

	private float _exchangeOutLength;

	private int _maxUserCountOneSide = 5;

	private List<UIList_New> _lstUserList = new List<UIList_New>();

	private bool _isFullUser;

	private E_ADDAI_TYPE _addAiType;

	private string _roomNameStr;

	private bool _isFirstIn;

	private GameModeLobby _modeLobbyCfg;

	private int _userIndex;

	private bool _disallowEnter;

	internal ModelRoom modelRoom
	{
		get
		{
			if (_modelRoom != null)
			{
				return _modelRoom;
			}
			_modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
			return _modelRoom;
		}
	}

	private int AddAiType
	{
		get
		{
			return PlayerPrefsManager.GetInt("AddAiType", 1);
		}
		set
		{
			_addAiType = (E_ADDAI_TYPE)value;
			PlayerPrefsManager.SetInt("AddAiType", value);
		}
	}

	public bool IsWatcher => _isWatcher;

	private GameModeLobby ModeLobbyCfg
	{
		get
		{
			if (_modeLobbyCfg == null && _curRoomData.lobbyModeId > 0)
			{
				_modeLobbyCfg = PbConfigManager.GetTables().TbGameModeLobby.Get(_curRoomData.lobbyModeId);
			}
			return _modeLobbyCfg;
		}
	}

	protected override void OnInit()
	{
		GetAddAiDropDown();
		LoadUserList();
		LoadUserItems();
		LoadAddWatcherItems();
		LocalizationManager.Instance.TryGetLanguage(32uL, out _roomNameStr);
	}

	protected override void OnOpen()
	{
		_isFirstIn = true;
		_lstUsers = CollectionPool<List<RoomUserData>, RoomUserData>.Get();
		int value = (int)(_addAiType = (E_ADDAI_TYPE)AddAiType);
		monoData.dropdownAddAI.value = value;
		_userId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
		_exchangeAnim = monoData.transExchange.GetComponent<Animation>();
		Signals.Get<RefreshRoomWindowSignal>().AddListener(OnRefreshWindow);
		Signals.Get<SelectWatcherSignal>().AddListener(OnGetSelectWatcherSignal);
		Signals.Get<OnGMEPlayerMicStatusChanged>().AddListener(RefreshAudioButtonStates);
		Signals.Get<OnGMEPlayerSpeakerStatusChanged>().AddListener(RefreshAudioButtonStates);
		monoData.ComTitleBar.SetReturnCallBack(OnClickReturnBtn);
		_exchangeInLength = _exchangeAnim.get_Item("Ani_RoomWindowController_Exchange_In").length;
		_exchangeOutLength = _exchangeAnim.get_Item("Ani_RoomWindowController_Exchange_Out").length;
		modelRoom.inviteType = FRIEND_INVITE_TYPE.InviteRoom;
		UIUtils.SetActive(monoData.grpWatcherMask.gameObject, flag: false);
	}

	protected override void OnClose()
	{
		Signals.Get<RefreshRoomWindowSignal>().RemoveListener(OnRefreshWindow);
		Signals.Get<SelectWatcherSignal>().RemoveListener(OnGetSelectWatcherSignal);
		Signals.Get<OnGMEPlayerMicStatusChanged>().RemoveListener(RefreshAudioButtonStates);
		Signals.Get<OnGMEPlayerSpeakerStatusChanged>().RemoveListener(RefreshAudioButtonStates);
		HideExchangeTrans();
		ClearTimer();
		if (_lstUsers != null)
		{
			CollectionPool<List<RoomUserData>, RoomUserData>.Release(_lstUsers);
			_lstUsers = null;
		}
		ClearWatchers();
		_modeLobbyCfg = null;
	}

	protected override void OnShow()
	{
		base.OnShow();
		RefreshAudioButtonStates();
	}

	protected override void OnClear()
	{
		foreach (UIList_New lstUser in _lstUserList)
		{
			lstUser.IdleAll();
		}
		_lstUserList.Clear();
		monoData.scrollWatchList.Clear();
	}

	private void ClearTimer()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	private void ClearWatchers()
	{
		if (_lstWatchers != null)
		{
			CollectionPool<List<RoomUserData>, RoomUserData>.Release(_lstWatchers);
			_lstWatchers = null;
		}
	}

	public ModelRoom GetModelRoom()
	{
		return modelRoom;
	}

	protected override void OnReset()
	{
		if (!modelRoom.IsInRoom())
		{
			CloseUI();
			return;
		}
		_curRoomData = modelRoom.GetCurRoomData();
		string text = string.Format(_roomNameStr, _curRoomData.roomName);
		monoData.txtRoomName.SetText(text);
		if (_curRoomData.roomSetting != null)
		{
			if (_curRoomData.roomSetting.ContainsKey(0))
			{
				monoData.txtRoomID.SetText($"ROOM ID:{_curRoomData.roomId.ToString()}");
			}
			else
			{
				monoData.txtRoomID.SetText(string.Empty);
			}
			UIUtils.SetActive(monoData.transWatch.gameObject, flag: false);
			ClearWatchers();
			ResetMapInfo();
			HideExchangeTrans();
			OnRefreshData();
			OnRefreshUserList();
			OnRefreshWatcherList();
			bool flag = _isOwner && _curRoomData.state <= E_Battle_Room_State.Created;
			monoData.btnRoomName.interactable = flag;
			UIUtils.SetActive(monoData.imgSetIcon.gameObject, flag);
			UIUtils.SetActive(monoData.dropdownAddAI.gameObject, _isOwner && _curRoomData.type == E_Battle_Room_Type.PvP);
		}
	}

	private void GetAddAiDropDown()
	{
		List<string> list = CollectionPool<List<string>, string>.Get();
		LocalizationManager.Instance.TryGetLanguage(110102uL, out var value);
		LocalizationManager.Instance.TryGetLanguage(110103uL, out var value2);
		list.Add(value);
		list.Add(value2);
		UIDropDown dropdownAddAI = monoData.dropdownAddAI;
		dropdownAddAI.ClearOptions();
		dropdownAddAI.AddOptions(list);
		dropdownAddAI.value = 0;
		CollectionPool<List<string>, string>.Release(list);
	}

	private void LoadUserList()
	{
		_lstUserList.Clear();
		UIList_New[] array = new UIList_New[7] { monoData.listSelf, monoData.listEnemy, monoData.listA, monoData.listB, monoData.listC, monoData.listD, monoData.listE };
		foreach (UIList_New uIList_New in array)
		{
			if (uIList_New != null)
			{
				_lstUserList.Add(uIList_New);
			}
		}
		_curRoomData = modelRoom.GetCurRoomData();
		_maxUserCountOneSide = ((_lstUserList.Count <= 2) ? 5 : 0);
		foreach (int item in ModeLobbyCfg.Team)
		{
			if (item > _maxUserCountOneSide)
			{
				_maxUserCountOneSide = item;
			}
		}
	}

	private void LoadUserItems()
	{
		foreach (UIList_New lstUser in _lstUserList)
		{
			lstUser.IdleAll();
		}
		for (int i = 0; i < _maxUserCountOneSide; i++)
		{
			foreach (UIList_New lstUser2 in _lstUserList)
			{
				lstUser2.AddListItem();
			}
		}
	}

	private void LoadAddWatcherItems()
	{
		List<RoomUserData> list = CollectionPool<List<RoomUserData>, RoomUserData>.Get();
		list.Clear();
		for (int i = 0; i < 10; i++)
		{
			list.Add(default);
		}
		monoData.scrollWatchList.ClearSelect();
		monoData.scrollWatchList.UpdateScrollView(list);
	}

	private void ResetMapInfo()
	{
		BaseSceneConfig baseSceneConfig = PbConfigManager.GetTables().TbBaseSceneConfig.Get(_curRoomData.mapCfgId);
		if (baseSceneConfig == null)
		{
			Log.Error("No map in config! id:{0}.", _curRoomData.mapCfgId);
			return;
		}
		string value = string.Empty;
		if (_curRoomData.matchType == E_Room_Match_Type.Match)
		{
			LocalizationManager.Instance.TryGetLanguage(118uL, out value);
		}
		else
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)baseSceneConfig.Name.Value, out value);
		}
		monoData.txtMapDesc.text = value;
		Texture texture = AssetFacade4Lobby.LoadAsset<Texture>(baseSceneConfig.Icon2);
		monoData.rawimgMap.texture = texture;
		ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(_curRoomData.modeId);
		if (modeSceneConfig == null)
		{
			Log.Error("No Mode in config! id:{0}.", _curRoomData.modeId);
			return;
		}
		monoData.txtMapTitle.SetText((ulong)modeSceneConfig.GameModeName.Value);
		UIUtils.SetActive(monoData.dropdownAddAI.gameObject, _curRoomData.type == E_Battle_Room_Type.PvP);
		ComDownloadItemView component = monoData.goComDownloadItem.GetComponent<ComDownloadItemView>();
		if (component != null)
		{
			string text = SubpackageDownloadUnitManager.Instance.GetTag(baseSceneConfig);
			component.Refresh(text);
		}
	}

	public void OnRefreshData()
	{
		_isOwner = false;
		_isPrepare = false;
		_curRoomData = modelRoom.GetCurRoomData();
		_lstUsers.Clear();
		_lstUsers = new List<RoomUserData>(_curRoomData.roomUsers.Values);
		int num = 0;
		for (int i = 0; i < _lstUsers.Count; i++)
		{
			RoomUserData roomUserData = _lstUsers.get_Item(i);
			if (roomUserData.userId == _userId)
			{
				_isOwner = roomUserData.isOwner;
				_isPrepare = _isOwner || roomUserData.userState == E_User_Room_State.Prepare;
				_curPos = i;
			}
			if (roomUserData.userState >= E_User_Room_State.Prepare || roomUserData.isOwner)
			{
				num++;
			}
		}
		_isWatcher = false;
		_selectWatcherIndex = -1;
		_lstWatchers = new List<RoomUserData>(_curRoomData.roomWatchers.Values);
		for (int j = 0; j < _lstWatchers.Count; j++)
		{
			RoomUserData roomUserData2 = _lstWatchers.get_Item(j);
			if (roomUserData2.userId == _userId)
			{
				_isOwner = roomUserData2.isOwner;
				_isWatcher = true;
				break;
			}
		}
	}

	public void OnRefreshUserList()
	{
		_userIndex = 0;
		for (int i = 0; i < _lstUserList.Count; i++)
		{
			UIList_New list = _lstUserList.get_Item(i);
			RefreshUserItemList(list, i);
		}
		RefreshAddAiBtn();
		_isFirstIn = false;
	}

	private void RefreshUserItemList(UIList_New list, int teamIndex)
	{
		int itemCount = list.GetItemCount();
		int num = ((ModeLobbyCfg.Team.Count > teamIndex) ? ModeLobbyCfg.Team.get_Item(teamIndex) : 0);
		for (int i = 0; i < itemCount; i++)
		{
			RoomUserItemView component = list.GetItemByIndex(i).GetComponent<RoomUserItemView>();
			component.Init(_userIndex, _curRoomData.state, _isFirstIn);
			component.ResetType(_curRoomData.type);
			if (i >= num || _userIndex >= _lstUsers.Count)
			{
				component.ResetStatus();
				continue;
			}
			component.RefreshUser(_lstUsers.get_Item(_userIndex));
			_userIndex++;
		}
	}

	public void OnRefreshWatcherList()
	{
		bool buttonStates = _curRoomData.state == E_Battle_Room_State.Fighting;
		SetButtonStates(buttonStates);
	}

	private void SetButtonStates(bool isFighting)
	{
		if (isFighting)
		{
			SetActiveStates(enterBtn: true, prepareBtn: false, cancelPrepareBtn: false, disableBtn: false);
			return;
		}
		bool prepareBtn = !_isOwner && !_isPrepare && !_isWatcher;
		bool cancelPrepareBtn = !_isOwner && _isPrepare && !_isWatcher;
		bool disableBtn = !_isOwner && _isWatcher;
		SetActiveStates(_isOwner, prepareBtn, cancelPrepareBtn, disableBtn);
	}

	private void SetActiveStates(bool enterBtn, bool prepareBtn, bool cancelPrepareBtn, bool disableBtn)
	{
		UIUtils.SetActive(monoData.goBtnGo, enterBtn);
		UIUtils.SetActive(monoData.btnPrepare.gameObject, prepareBtn);
		UIUtils.SetActive(monoData.btnCancelPrepare.gameObject, cancelPrepareBtn);
		UIUtils.SetActive(monoData.btnDisable.gameObject, disableBtn);
	}

	private void RefreshAudioButtonStates()
	{
		ModelGME model = ModelFacade4All.GetModel<ModelGME>();
		int cfgId;
		if (model.currentSpeakerState != ModelGME.AudioState.Off)
		{
			cfgId = ((model.currentSpeakerState == ModelGME.AudioState.Team) ? 2636 : 2637);
		}
		else
		{
			cfgId = 2635;
		}
		int cfgId2;
		if (model.currentMicState != ModelGME.AudioState.Off)
		{
			cfgId2 = ((model.currentMicState == ModelGME.AudioState.Team) ? 2633 : 2634);
		}
		else
		{
			cfgId2 = 2632;
		}
		UIUtils.SetImageAsync(cfgId, monoData.imgIconVoice);
		UIUtils.SetImageAsync(cfgId2, monoData.imgIconMic);
	}

	public bool IsOwner()
	{
		return _isOwner;
	}

	public ulong GetUserId()
	{
		return _userId;
	}

	public void SelectUserItem(RoomUserItemView item)
	{
		_curRoomUserItem?.HideMenuTrans();
		_curRoomUserItem = item;
	}

	public void UnselectUserItem()
	{
		_curRoomUserItem = null;
		OnClickBtnWatcherMash();
	}

	public void ShowExchangeTrans(RoomWindowData data)
	{
		_launchPos = data.launchPos;
		_targetPos = data.targetPos;
		if (_curPos == _targetPos)
		{
			_timeLimit = (float)((data.timeLimit - Util.GetServerTimeStampMs()) / 1000) + _exchangeInLength;
			RoomUserData roomUserData = ((_launchPos >= _curRoomData.maxUserNum) ? _lstWatchers.get_Item(_launchPos - _curRoomData.maxUserNum) : _lstUsers.get_Item(_launchPos));
			string userName = roomUserData.userName;
			int num = ((_launchPos >= _curRoomData.maxUserNum) ? 110098 : 110099);
			LocalizationManager.Instance.TryGetLanguage((ulong)num, out var value);
			monoData.txtExchange.SetText(57uL, userName, value);
			monoData.transExchange.gameObject.SetActive(value: true);
			monoData.UserHeadItemView.GetComponent<UserHeadItemView>()?.Refresh(roomUserData.head.headId, roomUserData.head.frameId);
			_exchangeAnim.Play("Ani_RoomWindowController_Exchange_In", PlayMode.StopAll);
			_deltaTime = 0f;
			ClearTimer();
			_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTime, 0f, -1);
			OnClickBtnWatcherMash();
		}
	}

	private void RefreshTime()
	{
		if (_deltaTime >= _timeLimit)
		{
			HideExchangeTrans(playAnim: true);
			return;
		}
		double num = System.Math.Ceiling(_timeLimit - _deltaTime);
		monoData.txtTimeLeft.SetText($"{num}s");
		_deltaTime += Time.deltaTime;
	}

	public void HideExchangeTrans(bool playAnim = false)
	{
		ClearTimer();
		if (!playAnim)
		{
			monoData.transExchange.gameObject.SetActive(value: false);
			return;
		}
		_exchangeAnim.Play("Ani_RoomWindowController_Exchange_Out", PlayMode.StopAll);
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnHideExchangeTrans, 0f, 1, _exchangeOutLength);
	}

	private void OnHideExchangeTrans()
	{
		ClearTimer();
		monoData.transExchange.gameObject.SetActive(value: false);
	}

	private void OnRefreshWindow(RoomWindowData data)
	{
		switch (data.refreshType)
		{
		case E_RoomWindow_Refresh_Type.RefreshWindow:
			OnReset();
			break;
		case E_RoomWindow_Refresh_Type.UserList:
		{
			bool isOwner = _isOwner;
			OnRefreshData();
			OnRefreshUserList();
			OnRefreshWatcherList();
			if (isOwner != _isOwner && _isOwner)
			{
				ResetMapInfo();
				bool flag = _isOwner && _curRoomData.state <= E_Battle_Room_State.Created;
				monoData.btnRoomName.interactable = flag;
				UIUtils.SetActive(monoData.imgSetIcon.gameObject, flag);
				UIUtils.SetActive(monoData.dropdownAddAI.gameObject, _isOwner && _curRoomData.type == E_Battle_Room_Type.PvP);
			}
			break;
		}
		case E_RoomWindow_Refresh_Type.Exchange:
			ShowExchangeTrans(data);
			break;
		}
	}

	private void RefreshAddAiBtn()
	{
		_isFullUser = true;
		bool flag = false;
		for (int i = 0; i < _lstUsers.Count; i++)
		{
			RoomUserData roomUserData = _lstUsers.get_Item(i);
			if (roomUserData.Equals(default(RoomUserData)))
			{
				_isFullUser = false;
				if (flag)
				{
					break;
				}
			}
			if (roomUserData.isAi)
			{
				flag = true;
			}
		}
	}

	private bool CheckUserCount(bool showTips = true)
	{
		if (ModeLobbyCfg == null)
		{
			return true;
		}
		int count = ModeLobbyCfg.Team.Count;
		List<int> list = new List<int>(new int[count]);
		foreach (KeyValuePair<int, RoomUserData> roomUser in _curRoomData.roomUsers)
		{
			int index = roomUser.Key % count;
			if (roomUser.Value.userId != 0L)
			{
				list.get_Item(index)++;
			}
		}
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i) > 0)
			{
				num++;
			}
		}
		if (num < ModeLobbyCfg.CampLimit)
		{
			if (showTips)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110063uL);
			}
			return false;
		}
		for (int j = 0; j < count; j++)
		{
			if (list.get_Item(j) < ModeLobbyCfg.MinTeamPerson.get_Item(j))
			{
				if (showTips)
				{
					MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110063uL);
				}
				return false;
			}
		}
		return true;
	}

	private void AddAiToBalance()
	{
		if (ModeLobbyCfg == null)
		{
			return;
		}
		int count = ModeLobbyCfg.Team.Count;
		List<int> list = new List<int>(new int[count]);
		foreach (KeyValuePair<int, RoomUserData> roomUser in _curRoomData.roomUsers)
		{
			if (roomUser.Value.userId == 0L && !roomUser.Value.isAi)
			{
				continue;
			}
			int index = 0;
			int num = 0;
			for (int i = 0; i < ModeLobbyCfg.Team.Count; i++)
			{
				num += ModeLobbyCfg.Team.get_Item(i);
				if (roomUser.Key < num)
				{
					index = i;
					break;
				}
			}
			list.get_Item(index)++;
		}
		int num2 = 0;
		for (int j = 0; j < list.Count; j++)
		{
			if (list.get_Item(j) > num2)
			{
				num2 = list.get_Item(j);
			}
		}
		for (int k = 0; k < count; k++)
		{
			List<int> list2 = new List<int>();
			int num3 = Mathf.Max(num2 - list.get_Item(k), ModeLobbyCfg.MinTeamPerson.get_Item(k) - list.get_Item(k));
			int num4 = ModeLobbyCfg.Team.get_Item(k);
			if (num3 <= 0)
			{
				continue;
			}
			for (int l = 0; l < num4; l++)
			{
				int num5 = l + k * num4;
				if (!_curRoomData.roomUsers.ContainsKey(num5) || _curRoomData.roomUsers.get_Item(num5).Equals(default(RoomUserData)))
				{
					if (list2.Count >= num3)
					{
						break;
					}
					list2.Add(num5);
				}
			}
			for (int m = 0; m < list2.Count; m++)
			{
				modelRoom.CS_AllotRobot(list2.get_Item(m), GetRandomAiCfgId());
			}
		}
	}

	private void OnClickEnterBtn()
	{
		OnClickBtnWatcherMash();
		if (_curRoomData.state >= E_Battle_Room_State.Fighting)
		{
			modelRoom.CS_EnterBattleRoom(_curRoomData.roomId);
			return;
		}
		foreach (RoomUserData value in _curRoomData.roomUsers.Values)
		{
			if (value.userState != E_User_Room_State.Prepare && !value.isOwner && !value.Equals(default(RoomUserData)))
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9068uL);
				return;
			}
		}
		bool fillAllAi = _curRoomData.type == E_Battle_Room_Type.PvP && _addAiType == E_ADDAI_TYPE.FillUp;
		if (_curRoomData.state == E_Battle_Room_State.Created)
		{
			modelRoom.CS_StartBattle(fillAllAi);
		}
	}

	private void OnClickPrepareBtn()
	{
		OnClickBtnWatcherMash();
		modelRoom.CS_PrepareBattle(prepare: true);
	}

	private void OnClickCancelPrepareBtn()
	{
		OnClickBtnWatcherMash();
		modelRoom.CS_PrepareBattle(prepare: false);
	}

	private void OnClickReturnBtn()
	{
		MonoSingleton<UIViewManager>.Instance.ShowMessageBox(30071uL, 711uL, 1, DoClickReturnBtn, null, null, null, 0uL);
	}

	private void DoClickReturnBtn()
	{
		OnClickBtnWatcherMash();
		modelRoom.CS_LeaveBattleRoom(quitRoom: true);
	}

	private void OnClickAgressBtn()
	{
		modelRoom.CS_ConfirmExchangeRoomPos(_launchPos, agree: true);
		HideExchangeTrans(playAnim: true);
	}

	private void OnClickRefuseBtn()
	{
		modelRoom.CS_ConfirmExchangeRoomPos(_launchPos, agree: false);
		HideExchangeTrans(playAnim: true);
	}

	private void OnClickBtnSet()
	{
		OnClickBtnWatcherMash();
		MonoSingleton<UIViewManager>.Instance.OpenScreen("CreateRoomPanelController", ScreenId);
	}

	private void OnChangeAddAi(int value)
	{
		OnClickBtnWatcherMash();
		if (IsVisible)
		{
			AddAiType = value;
		}
	}

	private void OnClickBtnWatcherMash()
	{
		_selectWatcherIndex = -1;
		UIUtils.SetActive(monoData.grpWatcherMask.gameObject, flag: false);
	}

	private void OnClickBtnUserInfo()
	{
		if (_selectWatcherIndex < _lstWatchers.Count)
		{
			RoomUserData roomUserData = _lstWatchers.get_Item(_selectWatcherIndex);
			UserBaseSimpleShow userBaseSimpleShow = new UserBaseSimpleShow();
			userBaseSimpleShow.UserId = (uint)roomUserData.userId;
			userBaseSimpleShow.Head = new ProtoObject.UserHead();
			userBaseSimpleShow.Head.HeadId = roomUserData.head.headId;
			userBaseSimpleShow.Head.FrameId = roomUserData.head.frameId;
			userBaseSimpleShow.Head.ProfileCardId = roomUserData.head.cardId;
			userBaseSimpleShow.Head.ChatBubbleId = roomUserData.head.bubbleId;
			userBaseSimpleShow.Level = roomUserData.level;
			userBaseSimpleShow.UserName = roomUserData.userName;
			userBaseSimpleShow.ShowUserParams.Add(2);
			AUILoopCell item = monoData.scrollWatchList.GetItem(_selectWatcherIndex);
			ModelFacade4All.GetModel<ModelFriend>().OpenFriendInfoWindow(userBaseSimpleShow, item.transform);
		}
		OnClickBtnWatcherMash();
	}

	private void OnClickbBnKickOut()
	{
		if (_selectWatcherIndex < _lstWatchers.Count)
		{
			RoomUserData roomUserData = _lstWatchers.get_Item(_selectWatcherIndex);
			LocalizationManager.Instance.TryGetLanguage(110096uL, out var value);
			int num = ((_launchPos >= _curRoomData.maxUserNum) ? 110098 : 110099);
			LocalizationManager.Instance.TryGetLanguage((ulong)num, out var value2);
			LocalizationManager.Instance.TryGetLanguage(110097uL, out var value3);
			MonoSingleton<UIViewManager>.Instance.ShowMessageBox(string.Format(value, roomUserData.userName, value2), "", 1, OnTickRoomMember, null, null, OnDisallowEnter, value3);
		}
		OnClickBtnWatcherMash();
	}

	private void OnTickRoomMember()
	{
		RoomUserData roomUserData = _lstWatchers.get_Item(_selectWatcherIndex);
		modelRoom.CS_TickRoomMember(roomUserData.userId, _disallowEnter);
	}

	private void OnDisallowEnter(bool value)
	{
		_disallowEnter = value;
	}

	private void OnClickBtnChange()
	{
		if (_curRoomData.realUserNum <= 1 && !_isWatcher && _lstWatchers.get_Item(_selectWatcherIndex).Equals(default(RoomUserData)))
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110105uL);
			OnClickBtnWatcherMash();
			return;
		}
		_ = _curRoomData;
		_ = _selectWatcherIndex;
		modelRoom.CS_ExchangeRoomPos2Watch();
		OnClickBtnWatcherMash();
	}

	private void OnClickAddAiBtn()
	{
		if (_isFullUser)
		{
			for (int i = 0; i < _lstUsers.Count; i++)
			{
				if (_lstUsers.get_Item(i).isAi)
				{
					modelRoom.CS_RemoveAllotRobot(i);
				}
			}
			return;
		}
		for (int j = 0; j < _lstUsers.Count; j++)
		{
			if (_lstUsers.get_Item(j).Equals(default(RoomUserData)))
			{
				modelRoom.CS_AllotRobot(j, GetRandomAiCfgId());
			}
		}
	}

	private void OnClickChatBtn()
	{
		OnClickBtnWatcherMash();
	}

	private void OnClickVoiceBtn()
	{
		OnClickBtnWatcherMash();
		ModelGME.OpenChangeAudioModePanel(monoData.btnVoice.transform as RectTransform, showTeamButton: false, editMic: false);
	}

	private void OnClickMicrophoneBtn()
	{
		OnClickBtnWatcherMash();
		ModelGME.OpenChangeAudioModePanel(monoData.btnMicrophone.transform as RectTransform, showTeamButton: false, editMic: true);
	}

	private void OnGetSelectWatcherSignal(int index)
	{
		RoomUserData roomUserData = _lstWatchers.get_Item(index);
		bool flag = !roomUserData.Equals(default(RoomUserData));
		if (!_isWatcher || flag)
		{
			RectTransform component = monoData.scrollWatchList.GetItem(index).GetComponent<RectTransform>();
			RectTransform component2 = monoData.grpWatcherMenu.GetComponent<RectTransform>();
			Vector2 size = component.rect.size;
			Vector2 vector = new Vector2(size.x * 0.5f, size.y);
			vector -= new Vector2(size.x * component.pivot.x, size.y * component.pivot.y);
			component2.position = component.TransformPoint(vector);
			if (index >= _lstWatchers.Count)
			{
				UIUtils.SetActive(monoData.btnUserInfo.gameObject, flag: false);
				UIUtils.SetActive(monoData.btnKickOut.gameObject, flag: false);
				UIUtils.SetActive(monoData.btnChange.gameObject, flag: true);
				UIUtils.SetActive(monoData.grpWatcherMask.gameObject, flag: true);
			}
			else
			{
				UIUtils.SetActive(monoData.btnUserInfo.gameObject, flag && _userId != roomUserData.userId);
				UIUtils.SetActive(monoData.btnKickOut.gameObject, flag && _isOwner && _userId != roomUserData.userId);
				UIUtils.SetActive(monoData.btnChange.gameObject, !flag || !_isWatcher);
				_selectWatcherIndex = index;
				UIUtils.SetActive(monoData.grpWatcherMask.gameObject, flag: true);
			}
		}
	}

	private int GetRandomAiCfgId()
	{
		List<AITeamConfig> dataList = PbConfigManager.GetTables().TbAITeamConfig.DataList;
		if (dataList == null || dataList.Count == 0)
		{
			return 0;
		}
		int index = UnityEngine.Random.Range(0, dataList.Count);
		return dataList.get_Item(index).Id;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoRoomWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnEnter.onClick.AddListener(OnClickEnterBtn);
		monoData.btnPrepare.onClick.AddListener(OnClickPrepareBtn);
		monoData.btnCancelPrepare.onClick.AddListener(OnClickCancelPrepareBtn);
		monoData.btnAgree.onClick.AddListener(OnClickAgressBtn);
		monoData.btnRefuse.onClick.AddListener(OnClickRefuseBtn);
		monoData.btnRoomName.onClick.AddListener(OnClickBtnSet);
		monoData.dropdownAddAI.onValueChanged.AddListener(OnChangeAddAi);
		monoData.dropdownAddAI.onClick.AddListener(OnClickBtnWatcherMash);
		monoData.btnWatcherMash.onClick.AddListener(OnClickBtnWatcherMash);
		monoData.btnUserInfo.onClick.AddListener(OnClickBtnUserInfo);
		monoData.btnKickOut.onClick.AddListener(OnClickbBnKickOut);
		monoData.btnChange.onClick.AddListener(OnClickBtnChange);
		monoData.btnVoice.onClick.AddListener(OnClickVoiceBtn);
		monoData.btnMicrophone.onClick.AddListener(OnClickMicrophoneBtn);
	}

	protected override void RemoveListeners()
	{
		monoData.btnEnter.onClick.RemoveListener(OnClickEnterBtn);
		monoData.btnPrepare.onClick.RemoveListener(OnClickPrepareBtn);
		monoData.btnCancelPrepare.onClick.AddListener(OnClickCancelPrepareBtn);
		monoData.btnAgree.onClick.RemoveListener(OnClickAgressBtn);
		monoData.btnRefuse.onClick.RemoveListener(OnClickRefuseBtn);
		monoData.btnRoomName.onClick.RemoveListener(OnClickBtnSet);
		monoData.dropdownAddAI.onValueChanged.RemoveListener(OnChangeAddAi);
		monoData.dropdownAddAI.onClick.RemoveListener(OnClickBtnWatcherMash);
		monoData.btnWatcherMash.onClick.RemoveListener(OnClickBtnWatcherMash);
		monoData.btnUserInfo.onClick.RemoveListener(OnClickBtnUserInfo);
		monoData.btnKickOut.onClick.RemoveListener(OnClickbBnKickOut);
		monoData.btnChange.onClick.RemoveListener(OnClickBtnChange);
		monoData.btnVoice.onClick.RemoveListener(OnClickVoiceBtn);
		monoData.btnMicrophone.onClick.RemoveListener(OnClickMicrophoneBtn);
	}
}
