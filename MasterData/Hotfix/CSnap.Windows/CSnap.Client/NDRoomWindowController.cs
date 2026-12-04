#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class NDRoomWindowController : AWindowController
{
	private List<RoomUserItemView> lst_userItem = new List<RoomUserItemView>();

	private List<RoomUserData> userList = new List<RoomUserData>();

	private RoomData _curRoomData;

	private RoomUserItemView _curRoomUserItem;

	internal ModelRoom modelRoom;

	private ulong _userId;

	private bool _isOwner;

	private bool _isPrepare;

	private int _curPos;

	private int _launchPos;

	private int _targetPos;

	private float _timeLimit;

	private float _deltaTime;

	private MonoNDRoomWindowController monoData;

	private uint _timerId;

	private Animation _exchangeAnim;

	private const string ANIM_EXCHANGE_IN = "Ani_RoomWindowController_Exchange_In";

	private const string ANIM_EXCHANGE_OUT = "Ani_RoomWindowController_Exchange_Out";

	private float _exchangeInLength;

	private float _exchangeOutLength;

	private bool _inited;

	private string _roomNameStr;

	protected override void OnInit()
	{
		LocalizationManager.Instance.TryGetLanguage(32uL, out _roomNameStr);
	}

	protected override void OnOpen()
	{
		modelRoom = ModelFacade4Lobby.GetModel<ModelRoom>();
		_userId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
		if (!_inited)
		{
			LoadUserItemList();
		}
		_inited = true;
		Signals.Get<RefreshRoomWindowSignal>().AddListener(OnRefreshWindow);
		monoData.btnReturn.GetComponent<ReturnButtonCommonItemView>().Refresh(OnClickReturnBtn, 0uL);
		_exchangeAnim = monoData.transExchange.GetComponent<Animation>();
		_exchangeInLength = _exchangeAnim.get_Item("Ani_RoomWindowController_Exchange_In").length;
		_exchangeOutLength = _exchangeAnim.get_Item("Ani_RoomWindowController_Exchange_Out").length;
	}

	protected override void OnClose()
	{
		Signals.Get<RefreshRoomWindowSignal>().RemoveListener(OnRefreshWindow);
		HideExchangeTrans();
		ClearTimer();
	}

	protected override void OnClear()
	{
		ClearUserItem();
	}

	public ModelRoom GetModelRoom()
	{
		return modelRoom;
	}

	private void ClearTimer()
	{
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	private void ClearUserItem()
	{
		for (int i = 0; i < lst_userItem.Count; i++)
		{
			Object.Destroy(lst_userItem.get_Item(i).gameObject);
		}
		lst_userItem.Clear();
	}

	private void LoadUserItemList()
	{
		lst_userItem.Clear();
		int num = 3;
		int num2 = 5 * num;
		Transform[] array = new Transform[5] { monoData.contentTeam1, monoData.contentTeam2, monoData.contentTeam3, monoData.contentTeam4, monoData.contentTeam5 };
		for (int i = 0; i < num2; i++)
		{
			int num3 = i / num;
			GameObject gameObject = AssetFacade4Lobby.InstantiateGameObject("RoomUserLeftItem", array[num3]);
			if (gameObject != null)
			{
				RoomUserItemView component = gameObject.GetComponent<RoomUserItemView>();
				component.Init(i, _curRoomData.state, playAnim: false);
				lst_userItem.Add(component);
			}
		}
	}

	protected override void OnReset()
	{
		_curRoomData = modelRoom.GetCurRoomData();
		string text = string.Format(_roomNameStr, _curRoomData.roomName);
		monoData.txtRoomName.SetText(text);
		if (_curRoomData.roomSetting.ContainsKey(0))
		{
			monoData.txtRoomId.SetText($"id:{_curRoomData.roomId.ToString()}");
			monoData.transRoomId.gameObject.SetActive(value: true);
		}
		else
		{
			monoData.transRoomId.gameObject.SetActive(value: false);
		}
		ResetMapInfo();
		HideExchangeTrans();
		OnRefreshUserList();
		monoData.btnSet.gameObject.SetActive(_isOwner && _curRoomData.state <= E_Battle_Room_State.Created);
		monoData.btnSet2.gameObject.SetActive(_isOwner && _curRoomData.state <= E_Battle_Room_State.Created);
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
		monoData.txtMapName.text = value;
		Texture texture = AssetFacade4Lobby.LoadAsset<Texture>(baseSceneConfig.Icon2);
		monoData.rawimgMap.texture = texture;
		ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(_curRoomData.modeId);
		if (modeSceneConfig == null)
		{
			Log.Error("No Mode in config! id:{0}.", _curRoomData.modeId);
		}
		else
		{
			monoData.txtPlayingMethod.SetText((ulong)modeSceneConfig.GameModeName.Value);
		}
	}

	public void OnRefreshUserList()
	{
		_isOwner = false;
		_isPrepare = false;
		_curRoomData = modelRoom.GetCurRoomData();
		userList.Clear();
		userList = new List<RoomUserData>(_curRoomData.roomUsers.Values);
		int num = 0;
		for (int i = 0; i < userList.Count; i++)
		{
			RoomUserData roomUserData = userList.get_Item(i);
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
		for (int j = 0; j < lst_userItem.Count; j++)
		{
			RoomUserItemView roomUserItemView = lst_userItem.get_Item(j);
			roomUserItemView.ResetType(_curRoomData.type);
			roomUserItemView.RefreshUser(userList.get_Item(j));
		}
		if (_curRoomData.state == E_Battle_Room_State.Fighting)
		{
			monoData.btnEnter.gameObject.SetActive(value: true);
			monoData.btnPrepare.gameObject.SetActive(value: false);
			return;
		}
		monoData.btnEnter.gameObject.SetActive(_isOwner);
		monoData.btnPrepare.gameObject.SetActive(!_isOwner);
		if (!_isOwner)
		{
			monoData.txtPrepare.SetText((ulong)(_isPrepare ? 48 : 49));
		}
		monoData.txtPlayerNumber.text = $"[{num}/{userList.Count}]";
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
	}

	public void ShowExchangeTrans(RoomWindowData data)
	{
		_launchPos = data.launchPos;
		_targetPos = data.targetPos;
		if (_curPos == _targetPos)
		{
			_timeLimit = (float)((data.timeLimit - Util.GetServerTimeStampMs()) / 1000) + _exchangeInLength;
			string userName = userList.get_Item(_launchPos).userName;
			monoData.txtExchange.SetText(57uL, userName);
			monoData.transExchange.gameObject.SetActive(value: true);
			_exchangeAnim.Play("Ani_RoomWindowController_Exchange_In", PlayMode.StopAll);
			_deltaTime = 0f;
			ClearTimer();
			_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTime, 0f, -1);
		}
	}

	private void RefreshTime()
	{
		if (_deltaTime >= _timeLimit)
		{
			HideExchangeTrans(playAnim: true);
			return;
		}
		monoData.sliderTimeline.value = 1f - _deltaTime / _timeLimit;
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
			OnRefreshUserList();
			break;
		case E_RoomWindow_Refresh_Type.Exchange:
			ShowExchangeTrans(data);
			break;
		}
	}

	private void OnClickEnterBtn()
	{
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
		if (_curRoomData.state == E_Battle_Room_State.Created)
		{
			modelRoom.CS_StartBattle();
		}
	}

	private void OnClickPrepareBtn()
	{
		modelRoom.CS_PrepareBattle(!_isPrepare);
	}

	private void OnClickReturnBtn()
	{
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
		MonoSingleton<UIViewManager>.Instance.OpenScreen("CreateRoomPanelController", "NDRoomWindowController");
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoNDRoomWindowController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnEnter.onClick.AddListener(OnClickEnterBtn);
		monoData.btnPrepare.onClick.AddListener(OnClickPrepareBtn);
		monoData.btnReturn.onClick.AddListener(OnClickReturnBtn);
		monoData.btnAgree.onClick.AddListener(OnClickAgressBtn);
		monoData.btnRefuse.onClick.AddListener(OnClickRefuseBtn);
		monoData.btnSet.onClick.AddListener(OnClickBtnSet);
		monoData.btnSet2.onClick.AddListener(OnClickBtnSet);
	}

	protected override void RemoveListeners()
	{
		monoData.btnEnter.onClick.RemoveListener(OnClickEnterBtn);
		monoData.btnPrepare.onClick.RemoveListener(OnClickPrepareBtn);
		monoData.btnReturn.onClick.RemoveListener(OnClickReturnBtn);
		monoData.btnAgree.onClick.AddListener(OnClickAgressBtn);
		monoData.btnRefuse.onClick.AddListener(OnClickRefuseBtn);
		monoData.btnSet.onClick.RemoveListener(OnClickBtnSet);
		monoData.btnSet2.onClick.RemoveListener(OnClickBtnSet);
	}
}
