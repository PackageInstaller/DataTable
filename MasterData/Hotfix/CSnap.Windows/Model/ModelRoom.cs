#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Setting;
using CustomGamePlay;
using Google.Protobuf;
using Main.Client;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using UnityEngine.SceneManagement;
using cfg.client;
using cfg.common;

namespace Model;

public class ModelRoom : ModelBase
{
	public enum LanguageId
	{
		ExchangePosSuccess = 975,
		ExchangeRequestSend = 976,
		PlayerKicked = 978,
		AIRemoved = 979,
		PlayerEntered = 980
	}

	private RoomData _roomData;

	private Dictionary<uint, RoomData> _dcRoomDatas;

	private CGameBattleTeamData _battleTeamData;

	private CAddMatchTeamUser _addMatchTeamUserData;

	private CReceiveTeamInvitation _receiveTeamInvitation;

	private bool _manualLevelMatchTeam;

	private SC_AllowJoinBattle _joinBattleInfo;

	private uint _inviteUser;

	private Dictionary<ulong, long> _exchangePosTimeDic;

	private ModelBattle _modelBattle;

	private int _roomListIndex;

	private int _roomMaxCount;

	private const int CONST_ROOMLIST_PAGE_NUM = 1000;

	private long _matchTimeStamp;

	private ModelBattle modelBattle
	{
		get
		{
			if (_modelBattle == null)
			{
				_modelBattle = ModelFacade4All.GetModel<ModelBattle>();
			}
			return _modelBattle;
		}
	}

	public int CurRoomNum => _dcRoomDatas.Count;

	public int RoomMaxCount => _roomMaxCount;

	public bool isChangeSkipMatch { get; set; }

	public FRIEND_INVITE_TYPE inviteType { get; set; }

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_CreateBattleRoom), On_SC_CreateBattleRoom);
		BindServerMessage(typeof(SC_ModifyBattleRoom), On_SC_ModifyBattleRoom);
		BindServerMessage(typeof(SC_StartBattle), On_SC_StartBattle);
		BindServerMessage(typeof(SC_AllowJoinBattle), On_SC_AllowJoinBattle);
		BindServerMessage(typeof(SC_PrepareBattle), On_SC_PrepareBattle);
		BindServerMessage(typeof(SC_CancelPrepareBattle), On_SC_CancelPrepareBattle);
		BindServerMessage(typeof(SC_UpdateBattleRoomUsers), On_SC_UpdateBattleRoomUsers);
		BindServerMessage(typeof(SC_LoginBattleRoomInfo), On_SC_LoginBattleRoomInfo);
		BindServerMessage(typeof(SC_ViewBattleRoom), On_SC_ViewBattleRoom);
		BindServerMessage(typeof(SC_EnterBattleRoom), On_SC_EnterBattleRoom);
		BindServerMessage(typeof(SC_ExchangeRoomPos), On_SC_ExchangeRoomPos);
		BindServerMessage(typeof(SC_ConfirmExchangeRoomPos), On_SC_ConfirmExchangeRoomPos);
		BindServerMessage(typeof(SC_LeaveBattleRoom), On_SC_LeaveBattleRoom);
		BindServerMessage(typeof(SC_UpdateBattleRoom), On_SC_UpdateBattleRoom);
		BindServerMessage(typeof(SC_TickRoomMember), On_SC_TickRoomMember);
		BindServerMessage(typeof(SC_RemoveViewBattleRoom), On_SC_RemoveViewBattleRoom);
		BindServerMessage(typeof(SC_UpdateViewBattleRoom), On_SC_UpdateViewBattleRoom);
		BindServerMessage(typeof(SC_AllotRobot), On_SC_AllotRobot);
		BindServerMessage(typeof(SC_RemoveAllotRobot), On_SC_RemoveAllotRobot);
		BindServerMessage(typeof(SC_CreateMatchTeam), On_SC_CreateMatchTeam);
		BindServerMessage(typeof(SC_CancelMatch), On_SC_CancelMatch);
		BindServerMessage(typeof(SC_LoginMatchTeamInfo), On_SC_LoginMatchTeamInfo);
		BindServerMessage(typeof(SC_PrepareTeam), On_SC_PrepareTeam);
		BindServerMessage(typeof(SC_StartMatch), On_SC_StartMatch);
		BindServerMessage(typeof(SC_AddMatchTeamUser), On_SC_AddMatchTeamUser);
		BindServerMessage(typeof(SC_RemoveMatchTeamUser), On_SC_RemoveMatchTeamUser);
		BindServerMessage(typeof(SC_UpdateMatchTeam), On_SC_UpdateMatchTeam);
		BindServerMessage(typeof(SC_EnterMatchTeam), On_SC_EnterMatchTeam);
		BindServerMessage(typeof(SC_TickTeamMember), On_SC_TickTeamMember);
		BindServerMessage(typeof(SC_UpdateMatchTeamUserState), On_SC_UpdateMatchTeamUserState);
		BindServerMessage(typeof(SC_LeaveMatchTeam), On_SC_LeaveMatchTeam);
		BindServerMessage(typeof(SC_MatchResult), On_SC_MatchResult);
		BindServerMessage(typeof(SC_ModifyMatchTeam), On_SC_ModifyMatchTeam);
		BindServerMessage(typeof(SC_InviteFriendToTeam), On_SC_InviteFriendToTeam);
		BindServerMessage(typeof(SC_InviteFriend), On_SC_InviteFriend);
		BindServerMessage(typeof(SC_ReceiveInvitation), On_SC_ReceiveInvitation);
		BindServerMessage(typeof(SC_DealReceiveInvitation), On_SC_DealReceiveInvitation);
		BindServerMessage(typeof(SC_EnterOfflineMode), On_SC_EnterOfflineMode);
		_dcRoomDatas = CollectionPool<Dictionary<uint, RoomData>, KeyValuePair<uint, RoomData>>.Get();
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_CreateBattleRoom), On_SC_CreateBattleRoom);
		UnbindServerMessage(typeof(SC_ModifyBattleRoom), On_SC_ModifyBattleRoom);
		UnbindServerMessage(typeof(SC_StartBattle), On_SC_StartBattle);
		UnbindServerMessage(typeof(SC_AllowJoinBattle), On_SC_AllowJoinBattle);
		UnbindServerMessage(typeof(SC_PrepareBattle), On_SC_PrepareBattle);
		UnbindServerMessage(typeof(SC_CancelPrepareBattle), On_SC_CancelPrepareBattle);
		UnbindServerMessage(typeof(SC_UpdateBattleRoomUsers), On_SC_UpdateBattleRoomUsers);
		UnbindServerMessage(typeof(SC_LoginBattleRoomInfo), On_SC_LoginBattleRoomInfo);
		UnbindServerMessage(typeof(SC_ViewBattleRoom), On_SC_ViewBattleRoom);
		UnbindServerMessage(typeof(SC_EnterBattleRoom), On_SC_EnterBattleRoom);
		UnbindServerMessage(typeof(SC_ExchangeRoomPos), On_SC_ExchangeRoomPos);
		UnbindServerMessage(typeof(SC_ConfirmExchangeRoomPos), On_SC_ConfirmExchangeRoomPos);
		UnbindServerMessage(typeof(SC_LeaveBattleRoom), On_SC_LeaveBattleRoom);
		UnbindServerMessage(typeof(SC_UpdateBattleRoom), On_SC_UpdateBattleRoom);
		UnbindServerMessage(typeof(SC_TickRoomMember), On_SC_TickRoomMember);
		UnbindServerMessage(typeof(SC_RemoveViewBattleRoom), On_SC_RemoveViewBattleRoom);
		UnbindServerMessage(typeof(SC_UpdateViewBattleRoom), On_SC_UpdateViewBattleRoom);
		UnbindServerMessage(typeof(SC_AllotRobot), On_SC_AllotRobot);
		UnbindServerMessage(typeof(SC_RemoveAllotRobot), On_SC_RemoveAllotRobot);
		UnbindServerMessage(typeof(SC_CreateMatchTeam), On_SC_CreateMatchTeam);
		UnbindServerMessage(typeof(SC_CancelMatch), On_SC_CancelMatch);
		UnbindServerMessage(typeof(SC_LoginMatchTeamInfo), On_SC_LoginMatchTeamInfo);
		UnbindServerMessage(typeof(SC_PrepareTeam), On_SC_PrepareTeam);
		UnbindServerMessage(typeof(SC_StartMatch), On_SC_StartMatch);
		UnbindServerMessage(typeof(SC_AddMatchTeamUser), On_SC_AddMatchTeamUser);
		UnbindServerMessage(typeof(SC_RemoveMatchTeamUser), On_SC_RemoveMatchTeamUser);
		UnbindServerMessage(typeof(SC_UpdateMatchTeam), On_SC_UpdateMatchTeam);
		UnbindServerMessage(typeof(SC_EnterMatchTeam), On_SC_EnterMatchTeam);
		UnbindServerMessage(typeof(SC_TickTeamMember), On_SC_TickTeamMember);
		UnbindServerMessage(typeof(SC_UpdateMatchTeamUserState), On_SC_UpdateMatchTeamUserState);
		UnbindServerMessage(typeof(SC_LeaveMatchTeam), On_SC_LeaveMatchTeam);
		UnbindServerMessage(typeof(SC_MatchResult), On_SC_MatchResult);
		UnbindServerMessage(typeof(SC_InviteFriendToTeam), On_SC_InviteFriendToTeam);
		UnbindServerMessage(typeof(SC_InviteFriend), On_SC_InviteFriend);
		UnbindServerMessage(typeof(SC_ReceiveTeamInvitation), On_SC_ReceiveInvitation);
		UnbindServerMessage(typeof(SC_DealReceiveTeamInvitation), On_SC_DealReceiveInvitation);
		UnbindServerMessage(typeof(SC_EnterOfflineMode), On_SC_EnterOfflineMode);
		if (_dcRoomDatas != null)
		{
			CollectionPool<Dictionary<uint, RoomData>, KeyValuePair<uint, RoomData>>.Release(_dcRoomDatas);
			_dcRoomDatas = null;
		}
		_joinBattleInfo = null;
	}

	protected override void OnReset()
	{
		_roomData = default;
		_battleTeamData = default;
		_manualLevelMatchTeam = false;
		_inviteUser = 0u;
		_matchTimeStamp = 0L;
		ClearRoomListData();
	}

	public SC_AllowJoinBattle GetJoinBattleData()
	{
		return _joinBattleInfo;
	}

	public RoomData GetCurRoomData()
	{
		return _roomData;
	}

	public void SetRecruitStatus(bool flag)
	{
		_battleTeamData.ChangeRecruit(flag);
	}

	public bool IsInRoom()
	{
		return !_roomData.Equals(default(RoomData));
	}

	public bool IsInRoom(ulong userId)
	{
		if (_roomData.roomUsers != null)
		{
			foreach (KeyValuePair<int, RoomUserData> roomUser in _roomData.roomUsers)
			{
				if (roomUser.Value.userId == userId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsRoomOwner(ulong userId)
	{
		if (_roomData.roomUsers != null)
		{
			foreach (KeyValuePair<int, RoomUserData> roomUser in _roomData.roomUsers)
			{
				if (roomUser.Value.userId == userId && roomUser.Value.isOwner)
				{
					return true;
				}
			}
		}
		return false;
	}

	public Dictionary<uint, RoomData> GetRoomMap()
	{
		return _dcRoomDatas;
	}

	public CGameBattleTeamData GetBattleTeam()
	{
		return _battleTeamData;
	}

	public CGameBattleTeamData GetSortBattleTeam()
	{
		return _battleTeamData.GetSortCopy();
	}

	public bool IsInBattleTeam()
	{
		return _battleTeamData.isInTeam;
	}

	public bool IsMultiBattleTeam()
	{
		if (IsInBattleTeam())
		{
			return GetBattleTeam().bTeamUp;
		}
		return false;
	}

	public bool IsSingleBattleTeam()
	{
		if (IsInBattleTeam())
		{
			return !GetBattleTeam().bTeamUp;
		}
		return false;
	}

	public bool IsInBattleTeam(ulong userId)
	{
		if (_battleTeamData.allUsers != null)
		{
			int i = 0;
			for (int num = _battleTeamData.allUsers.Length; i < num; i++)
			{
				if (_battleTeamData.allUsers[i].user_base.userId == userId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsInTeamRecruit()
	{
		return _battleTeamData.isRecruit;
	}

	public bool IsTeamInMatching()
	{
		return _battleTeamData.teamState > E_Battle_Team_State.BattleMatching;
	}

	public bool IsTeamInBattle()
	{
		return _battleTeamData.teamState >= E_Battle_Team_State.MatchedBattleFighting;
	}

	public CAddMatchTeamUser GetAddMatchTeamUser()
	{
		return _addMatchTeamUserData;
	}

	public CReceiveTeamInvitation GetCReceiveTeamInvitation()
	{
		return _receiveTeamInvitation;
	}

	public CUserMatchBattleInfo GetMatchTeamUserById(uint userid)
	{
		if (_battleTeamData.allUsers != null)
		{
			return _battleTeamData.allUsers.FirstOrDefault((CUserMatchBattleInfo r) => r.user_base.userId == userid);
		}
		return default;
	}

	public bool IsTeamOwner(uint userid)
	{
		return GetMatchTeamUserById(userid).owner;
	}

	public int GetTeamUserCount()
	{
		if (_battleTeamData.allUsers != null)
		{
			return _battleTeamData.allUsers.ToList().FindAll((CUserMatchBattleInfo u) => u.user_base.userId != 0).Count;
		}
		return 0;
	}

	public int GetTeamMaxCount()
	{
		if (_battleTeamData.allUsers != null)
		{
			return _battleTeamData.allUsers.ToList().Count;
		}
		return 0;
	}

	public void EnterRoomWindow()
	{
		if (LevelUtils.GetModeIdByIdMS(GetCurRoomData().mapId) == 3001)
		{
			if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("NDRoomWindowController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("NDRoomWindowController");
			}
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("RoomWindowController", null, isImmediate: true);
		}
	}

	public override bool OnCheckNavigateUI(int tbId)
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ClearWindowStack();
		ModelFacade4Lobby.GetModel<ModelLobby>().EnterLobbyMain();
		return true;
	}

	public void TryCreateRoom(E_Battle_Room_Type roomType, bool showTips = true, uint inviteUser = 0u)
	{
		ModelReputation model = ModelFacade4Lobby.GetModel<ModelReputation>();
		if ((model == null || inviteUser == 0 || model.CheckLimit(6)) && CanCreateRoom(roomType, showTips))
		{
			ModelTroop model2 = ModelFacade4All.GetModel<ModelTroop>();
			int curTroopOutIndex = model2.CurTroopOutIndex;
			model2.GetTroop(curTroopOutIndex);
			model2.TryTroopOut(roomType, curTroopOutIndex, showTips, _needCreateRoom: true);
			_inviteUser = inviteUser;
		}
	}

	private bool CanCreateRoom(E_Battle_Room_Type roomType, bool showTips = true)
	{
		switch (roomType)
		{
		case E_Battle_Room_Type.PvP:
			if (GetBattleTeam().teamId != 0L)
			{
				GameModeLobby gameModeLobby2 = PbConfigManager.GetTables().TbGameModeLobby.Get(GetBattleTeam().lobbyModeId);
				if (gameModeLobby2.ModeLabel.Contains(2) || gameModeLobby2.ModeLabel.Contains(3))
				{
					OnMatchRoom();
				}
				else
				{
					CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7204uL);
				}
				return false;
			}
			break;
		case E_Battle_Room_Type.PvE:
			if (!IsPVEAssetPrepared(showTips))
			{
				return false;
			}
			if (GetBattleTeam().teamId != 0L)
			{
				GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(GetBattleTeam().lobbyModeId);
				if (!gameModeLobby.ModeLabel.Contains(2) && !gameModeLobby.ModeLabel.Contains(3))
				{
					OnMatchRoom();
				}
				else
				{
					CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(7203uL);
				}
				return false;
			}
			break;
		}
		return true;
	}

	public bool IsPVEAssetPrepared(bool showTips)
	{
		return true;
	}

	public bool IsAllUserReady()
	{
		if (_battleTeamData.allUsers == null || _battleTeamData.allUsers.Length == 0)
		{
			return true;
		}
		int i = 0;
		for (int num = _battleTeamData.allUsers.Length; i < num; i++)
		{
			CUserMatchBattleInfo cUserMatchBattleInfo = _battleTeamData.allUsers[i];
			if (!cUserMatchBattleInfo.owner && cUserMatchBattleInfo.user_base.userId != 0L && cUserMatchBattleInfo.state < E_User_Match_State.MatchPrepare)
			{
				return false;
			}
		}
		return true;
	}

	private void OnMatchRoom()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("MatchRoomPanelController", "LobbyMainWindowController");
	}

	public long GetExchangeTime(ulong roleId)
	{
		if (_exchangePosTimeDic == null || !_exchangePosTimeDic.ContainsKey(roleId))
		{
			return 0L;
		}
		return _exchangePosTimeDic.get_Item(roleId);
	}

	public E_Battle_Room_Type ModeLobbyType(int modeLobbyId)
	{
		GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(modeLobbyId);
		if ((gameModeLobby.ModeLabel.Contains(1) || gameModeLobby.ModeLabel.Contains(5)) && !gameModeLobby.ModeLabel.Contains(2) && !gameModeLobby.ModeLabel.Contains(3))
		{
			return E_Battle_Room_Type.Single;
		}
		return (E_Battle_Room_Type)gameModeLobby.CombatType;
	}

	public void AutoCreateTeam(bool needPublish)
	{
		if (!IsInRoom() && !IsInBattleTeam())
		{
			if (PbConfigManager.GetTables().TbGameModeLobby.Get(ModelFacade4All.GetModel<ModelConfig>().selectGameMode).CombatType == 1)
			{
				ModelTower model = ModelFacade4Lobby.GetModel<ModelTower>();
				CS_CreateMatchTeam(E_Battle_Room_Type.PvE, ModelFacade4All.GetModel<ModelConfig>().selectGameMode, needPublish, model.GetDefaultInfinityModeLevel(), model.GetAutoMatch());
			}
			else
			{
				CS_CreateMatchTeam(E_Battle_Room_Type.PvP, ModelFacade4All.GetModel<ModelConfig>().selectGameMode, needPublish);
			}
		}
	}

	public string GetMatchingTimeForamt()
	{
		if (_battleTeamData.teamState == E_Battle_Team_State.MatchedBattleWaitingStart && _battleTeamData.startMatchTime > 0)
		{
			_matchTimeStamp = Util.GetServerTimeStampMs() - _battleTeamData.startMatchTime;
		}
		int num = Mathf.FloorToInt(_matchTimeStamp / 1000 / 60);
		int num2 = Mathf.FloorToInt(_matchTimeStamp / 1000 % 60);
		return $"{num:D2}:{num2:D2}";
	}

	public void CS_CreateBattleRoom(int mapId, int modeLobbyId, string roomName, E_Room_Match_Type matchType, int modeParam = 0, int stageId = 0, E_SHOW_ROOM_TYPE showRoomType = E_SHOW_ROOM_TYPE.All, bool showId = true, bool canWatch = true, bool canCutIn = false, int roomVisible = 0)
	{
		CS_CreateBattleRoom cS_CreateBattleRoom = GenericPool<ProtoCsmsg.CS_CreateBattleRoom>.Get();
		cS_CreateBattleRoom.Params = new CreateRoomParam();
		cS_CreateBattleRoom.Params.MapId = mapId;
		cS_CreateBattleRoom.Params.LobbyModeId = modeLobbyId;
		cS_CreateBattleRoom.Params.RoomType = (int)matchType;
		cS_CreateBattleRoom.Params.MapGroupId = stageId;
		cS_CreateBattleRoom.Params.ModeParam = 1001;
		switch (showRoomType)
		{
		case E_SHOW_ROOM_TYPE.All:
			cS_CreateBattleRoom.Params.Setting.Add(1, 1);
			break;
		case E_SHOW_ROOM_TYPE.OnlyFans:
			cS_CreateBattleRoom.Params.Setting.Add(1, 1);
			cS_CreateBattleRoom.Params.Setting.Add(4, 1);
			break;
		}
		cS_CreateBattleRoom.Params.Setting.Add(0, showId ? 1 : 0);
		cS_CreateBattleRoom.Params.Setting.Add(5, canWatch ? 1 : 0);
		cS_CreateBattleRoom.Params.Setting.Add(2, canCutIn ? 1 : 0);
		cS_CreateBattleRoom.Params.Setting.Add(3, roomVisible);
		NetManager.Instance.Send(cS_CreateBattleRoom);
		cS_CreateBattleRoom.Params.Setting.Clear();
		GenericPool<ProtoCsmsg.CS_CreateBattleRoom>.Release(cS_CreateBattleRoom, collectionCheck: false);
	}

	public void CS_CreateBattleRoom(int mapId, int modeLobbyId, string roomName, E_Room_Match_Type matchType, int modeParam = 0, int stageId = 0, bool showId = true, E_SHOW_ROOM_TYPE showRoomType = E_SHOW_ROOM_TYPE.All, bool canCutIn = false, int roomVisible = 0)
	{
		CS_CreateBattleRoom cS_CreateBattleRoom = GenericPool<ProtoCsmsg.CS_CreateBattleRoom>.Get();
		cS_CreateBattleRoom.Params = new CreateRoomParam();
		cS_CreateBattleRoom.Params.MapId = mapId;
		cS_CreateBattleRoom.Params.LobbyModeId = modeLobbyId;
		cS_CreateBattleRoom.Params.RoomType = (int)matchType;
		cS_CreateBattleRoom.Params.MapGroupId = stageId;
		cS_CreateBattleRoom.Params.ModeParam = 1001;
		cS_CreateBattleRoom.Params.Setting.Add(0, showId ? 1 : 0);
		switch (showRoomType)
		{
		case E_SHOW_ROOM_TYPE.All:
			cS_CreateBattleRoom.Params.Setting.Add(1, 1);
			break;
		case E_SHOW_ROOM_TYPE.OnlyFans:
			cS_CreateBattleRoom.Params.Setting.Add(1, 1);
			cS_CreateBattleRoom.Params.Setting.Add(4, 1);
			break;
		}
		cS_CreateBattleRoom.Params.Setting.Add(2, canCutIn ? 1 : 0);
		cS_CreateBattleRoom.Params.Setting.Add(3, roomVisible);
		NetManager.Instance.Send(cS_CreateBattleRoom);
		cS_CreateBattleRoom.Params.Setting.Clear();
		GenericPool<ProtoCsmsg.CS_CreateBattleRoom>.Release(cS_CreateBattleRoom, collectionCheck: false);
	}

	public void CS_ChangeBattleRoomSetting(uint roomId, int mapId, int modeLobbyId, E_Room_Match_Type matchType, int modeParam = 0, int stageId = 0, E_SHOW_ROOM_TYPE showRoomType = E_SHOW_ROOM_TYPE.All, bool showId = true, bool canWatch = true, bool canCutIn = false)
	{
		CS_ModifyBattleRoom cS_ModifyBattleRoom = GenericPool<CS_ModifyBattleRoom>.Get();
		cS_ModifyBattleRoom.Params = new CreateRoomParam();
		cS_ModifyBattleRoom.Params.MapId = mapId;
		cS_ModifyBattleRoom.Params.LobbyModeId = modeLobbyId;
		cS_ModifyBattleRoom.Params.MapGroupId = stageId;
		cS_ModifyBattleRoom.Params.RoomType = (int)matchType;
		cS_ModifyBattleRoom.Params.ModeParam = 1001;
		cS_ModifyBattleRoom.Params.Name = _roomData.roomName;
		switch (showRoomType)
		{
		case E_SHOW_ROOM_TYPE.All:
			cS_ModifyBattleRoom.Params.Setting.Add(1, 1);
			break;
		case E_SHOW_ROOM_TYPE.OnlyFans:
			cS_ModifyBattleRoom.Params.Setting.Add(1, 1);
			cS_ModifyBattleRoom.Params.Setting.Add(4, 1);
			break;
		}
		if (showId)
		{
			cS_ModifyBattleRoom.Params.Setting.Add(0, 1);
		}
		if (canWatch)
		{
			cS_ModifyBattleRoom.Params.Setting.Add(5, 1);
		}
		if (canCutIn)
		{
			cS_ModifyBattleRoom.Params.Setting.Add(2, 1);
		}
		NetManager.Instance.Send(cS_ModifyBattleRoom);
		cS_ModifyBattleRoom.Params.Setting.Clear();
		GenericPool<CS_ModifyBattleRoom>.Release(cS_ModifyBattleRoom, collectionCheck: false);
	}

	public void CS_ChangeBattleRoomSetting(uint roomId, int mapId, int modeLobbyId, E_Room_Match_Type matchType, int modeParam = 0, int stageId = 0, bool showId = true, bool show = true, bool canCutIn = false)
	{
		CS_ModifyBattleRoom cS_ModifyBattleRoom = GenericPool<CS_ModifyBattleRoom>.Get();
		cS_ModifyBattleRoom.Params = new CreateRoomParam();
		cS_ModifyBattleRoom.Params.MapId = mapId;
		cS_ModifyBattleRoom.Params.LobbyModeId = modeLobbyId;
		cS_ModifyBattleRoom.Params.MapGroupId = stageId;
		cS_ModifyBattleRoom.Params.RoomType = (int)matchType;
		cS_ModifyBattleRoom.Params.ModeParam = 1001;
		cS_ModifyBattleRoom.Params.Name = _roomData.roomName;
		if (showId)
		{
			cS_ModifyBattleRoom.Params.Setting.Add(0, 1);
		}
		if (show)
		{
			cS_ModifyBattleRoom.Params.Setting.Add(1, 1);
		}
		if (canCutIn)
		{
			cS_ModifyBattleRoom.Params.Setting.Add(2, 1);
		}
		NetManager.Instance.Send(cS_ModifyBattleRoom);
		cS_ModifyBattleRoom.Params.Setting.Clear();
		GenericPool<CS_ModifyBattleRoom>.Release(cS_ModifyBattleRoom, collectionCheck: false);
	}

	public void CS_StartBattle(bool fillAllAi = false, int fillAiNum = 0)
	{
		CS_StartBattle cS_StartBattle = GenericPool<ProtoCsmsg.CS_StartBattle>.Get();
		if (int.TryParse(AssetFacade4Lobby.LoadAsset<TextAsset>("Assets/GameRes/Configs/Server/DsVersion.txt").text, out var result))
		{
			cS_StartBattle.Params = GenericPool<StartBattleParam>.Get();
			cS_StartBattle.Params.Version = result;
			cS_StartBattle.Params.FillCampAiMaxCount = fillAiNum;
			cS_StartBattle.Params.MapGroupId = 0;
			cS_StartBattle.RoomId = (uint)_roomData.mapId;
			cS_StartBattle.FillAi = fillAllAi;
			NetManager.Instance.Send(cS_StartBattle);
			GenericPool<StartBattleParam>.Release(cS_StartBattle.Params, collectionCheck: false);
			GenericPool<ProtoCsmsg.CS_StartBattle>.Release(cS_StartBattle, collectionCheck: false);
		}
		else
		{
			GenericPool<ProtoCsmsg.CS_StartBattle>.Release(cS_StartBattle, collectionCheck: false);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9042uL);
		}
	}

	public void CS_PrepareBattle(bool prepare)
	{
		if (prepare)
		{
			CS_PrepareBattle cS_PrepareBattle = GenericPool<ProtoCsmsg.CS_PrepareBattle>.Get();
			cS_PrepareBattle.RoomId = _roomData.roomId;
			NetManager.Instance.Send(cS_PrepareBattle);
			GenericPool<ProtoCsmsg.CS_PrepareBattle>.Release(cS_PrepareBattle, collectionCheck: false);
		}
		else
		{
			CS_CancelPrepareBattle cS_CancelPrepareBattle = GenericPool<CS_CancelPrepareBattle>.Get();
			cS_CancelPrepareBattle.RoomId = _roomData.roomId;
			NetManager.Instance.Send(cS_CancelPrepareBattle);
			GenericPool<CS_CancelPrepareBattle>.Release(cS_CancelPrepareBattle, collectionCheck: false);
		}
	}

	public void ClearRoomListData()
	{
		_roomListIndex = 0;
		_roomMaxCount = 0;
		_dcRoomDatas?.Clear();
	}

	public void CS_ViewBattleRoom(bool refresh = true, int roomId = 0)
	{
		if (refresh)
		{
			ClearRoomListData();
		}
		_roomListIndex++;
		CS_ViewBattleRoom cS_ViewBattleRoom = GenericPool<ProtoCsmsg.CS_ViewBattleRoom>.Get();
		cS_ViewBattleRoom.RoomId = roomId;
		cS_ViewBattleRoom.Count = 1000;
		cS_ViewBattleRoom.StartIndex = _roomListIndex + 1000 * (_roomListIndex - 1);
		NetManager.Instance.Send(cS_ViewBattleRoom);
		GenericPool<ProtoCsmsg.CS_ViewBattleRoom>.Release(cS_ViewBattleRoom, collectionCheck: false);
	}

	public void CS_EnterBattleRoom(uint roomId)
	{
		CS_EnterBattleRoom cS_EnterBattleRoom = GenericPool<ProtoCsmsg.CS_EnterBattleRoom>.Get();
		cS_EnterBattleRoom.RoomId = roomId;
		NetManager.Instance.Send(cS_EnterBattleRoom);
		GenericPool<ProtoCsmsg.CS_EnterBattleRoom>.Release(cS_EnterBattleRoom, collectionCheck: false);
	}

	public void CS_ExchangeRoomPos(int pos)
	{
		CS_ExchangeRoomPos cS_ExchangeRoomPos = GenericPool<ProtoCsmsg.CS_ExchangeRoomPos>.Get();
		cS_ExchangeRoomPos.PosIndex = pos;
		NetManager.Instance.Send(cS_ExchangeRoomPos);
		GenericPool<ProtoCsmsg.CS_ExchangeRoomPos>.Release(cS_ExchangeRoomPos, collectionCheck: false);
	}

	public void CS_ExchangeRoomPos2Watch()
	{
		int posIndex = _roomData.maxUserNum + _roomData.curWatcherNum;
		CS_ExchangeRoomPos cS_ExchangeRoomPos = GenericPool<ProtoCsmsg.CS_ExchangeRoomPos>.Get();
		cS_ExchangeRoomPos.PosIndex = posIndex;
		NetManager.Instance.Send(cS_ExchangeRoomPos);
		GenericPool<ProtoCsmsg.CS_ExchangeRoomPos>.Release(cS_ExchangeRoomPos, collectionCheck: false);
	}

	public void CS_ConfirmExchangeRoomPos(int pos, bool agree)
	{
		CS_ConfirmExchangeRoomPos cS_ConfirmExchangeRoomPos = GenericPool<ProtoCsmsg.CS_ConfirmExchangeRoomPos>.Get();
		cS_ConfirmExchangeRoomPos.LaunchPosIndex = pos;
		cS_ConfirmExchangeRoomPos.Agree = agree;
		NetManager.Instance.Send(cS_ConfirmExchangeRoomPos);
		GenericPool<ProtoCsmsg.CS_ConfirmExchangeRoomPos>.Release(cS_ConfirmExchangeRoomPos, collectionCheck: false);
	}

	public void CS_LeaveBattleRoom(bool quitRoom)
	{
		if (quitRoom)
		{
			CS_LeaveBattleRoom cS_LeaveBattleRoom = GenericPool<ProtoCsmsg.CS_LeaveBattleRoom>.Get();
			cS_LeaveBattleRoom.RetLobby = quitRoom;
			NetManager.Instance.Send(cS_LeaveBattleRoom);
			GenericPool<ProtoCsmsg.CS_LeaveBattleRoom>.Release(cS_LeaveBattleRoom, collectionCheck: false);
			if (_exchangePosTimeDic != null)
			{
				_exchangePosTimeDic.Clear();
			}
		}
	}

	public void CS_TickRoomMember(ulong userId, bool disallowEnter)
	{
		CS_TickRoomMember cS_TickRoomMember = GenericPool<ProtoCsmsg.CS_TickRoomMember>.Get();
		cS_TickRoomMember.UserId = userId;
		cS_TickRoomMember.DisallowEnter = disallowEnter;
		NetManager.Instance.Send(cS_TickRoomMember);
		GenericPool<ProtoCsmsg.CS_TickRoomMember>.Release(cS_TickRoomMember, collectionCheck: false);
	}

	public void CS_ExitViewBattleRoom()
	{
		ClearRoomListData();
		CS_ExitViewBattleRoom cS_ExitViewBattleRoom = GenericPool<ProtoCsmsg.CS_ExitViewBattleRoom>.Get();
		NetManager.Instance.Send(cS_ExitViewBattleRoom);
		GenericPool<ProtoCsmsg.CS_ExitViewBattleRoom>.Release(cS_ExitViewBattleRoom, collectionCheck: false);
	}

	public void CS_AllotRobot(int index, int aiCfgId)
	{
		CS_AllotRobot cS_AllotRobot = GenericPool<ProtoCsmsg.CS_AllotRobot>.Get();
		cS_AllotRobot.Index = index;
		cS_AllotRobot.AiConfId = aiCfgId;
		NetManager.Instance.Send(cS_AllotRobot);
		GenericPool<ProtoCsmsg.CS_AllotRobot>.Release(cS_AllotRobot, collectionCheck: false);
	}

	public void CS_RemoveAllotRobot(int index)
	{
		CS_RemoveAllotRobot cS_RemoveAllotRobot = GenericPool<ProtoCsmsg.CS_RemoveAllotRobot>.Get();
		cS_RemoveAllotRobot.Index = index;
		NetManager.Instance.Send(cS_RemoveAllotRobot);
		GenericPool<ProtoCsmsg.CS_RemoveAllotRobot>.Release(cS_RemoveAllotRobot, collectionCheck: false);
	}

	public void CS_CreateMatchTeam(E_Battle_Room_Type type, int modelobbyid, bool needPublish = false, int modeParam = 0, bool autoMatch = true)
	{
		CS_CreateMatchTeam cS_CreateMatchTeam = GenericPool<ProtoCsmsg.CS_CreateMatchTeam>.Get();
		if (PbConfigManager.GetTables().TbGameModeLobby.Get(modelobbyid).ModeLabel.Contains(3))
		{
			ModelReputation model = ModelFacade4Lobby.GetModel<ModelReputation>();
			if (model != null && !model.CheckLimit(5))
			{
				return;
			}
		}
		cS_CreateMatchTeam.LobbyModeId = modelobbyid;
		if (int.TryParse(AssetFacade4Lobby.LoadAsset<TextAsset>("Assets/GameRes/Configs/Server/DsVersion.txt").text, out var result))
		{
			cS_CreateMatchTeam.Version = result;
		}
		if (modeParam != 0)
		{
			cS_CreateMatchTeam.ModeParam = modeParam;
		}
		cS_CreateMatchTeam.SkipMatch = !autoMatch;
		cS_CreateMatchTeam.Recruit = needPublish;
		NetManager.Instance.Send(cS_CreateMatchTeam);
		GenericPool<ProtoCsmsg.CS_CreateMatchTeam>.Release(cS_CreateMatchTeam, collectionCheck: false);
	}

	public void CS_CancelMatch()
	{
		CS_CancelMatch cS_CancelMatch = GenericPool<ProtoCsmsg.CS_CancelMatch>.Get();
		NetManager.Instance.Send(cS_CancelMatch);
		GenericPool<ProtoCsmsg.CS_CancelMatch>.Release(cS_CancelMatch, collectionCheck: false);
	}

	public void CS_PrepareTeam(bool prepare)
	{
		CS_PrepareTeam cS_PrepareTeam = GenericPool<ProtoCsmsg.CS_PrepareTeam>.Get();
		cS_PrepareTeam.Prepare = prepare;
		NetManager.Instance.Send(cS_PrepareTeam);
		GenericPool<ProtoCsmsg.CS_PrepareTeam>.Release(cS_PrepareTeam, collectionCheck: false);
	}

	public void CS_StartMatch()
	{
		CS_StartMatch cS_StartMatch = GenericPool<ProtoCsmsg.CS_StartMatch>.Get();
		cS_StartMatch.DsaAreaId = modelBattle.BattleAreaId;
		NetManager.Instance.Send(cS_StartMatch);
		GenericPool<ProtoCsmsg.CS_StartMatch>.Release(cS_StartMatch, collectionCheck: false);
	}

	public void CS_EnterMatchTeam()
	{
		CS_EnterMatchTeam cS_EnterMatchTeam = GenericPool<ProtoCsmsg.CS_EnterMatchTeam>.Get();
		cS_EnterMatchTeam.TeamId = _battleTeamData.teamId;
		NetManager.Instance.Send(cS_EnterMatchTeam);
		GenericPool<ProtoCsmsg.CS_EnterMatchTeam>.Release(cS_EnterMatchTeam, collectionCheck: false);
	}

	public void CS_EnterMatchTeam(ulong teamid)
	{
		CS_EnterMatchTeam cS_EnterMatchTeam = GenericPool<ProtoCsmsg.CS_EnterMatchTeam>.Get();
		cS_EnterMatchTeam.TeamId = teamid;
		NetManager.Instance.Send(cS_EnterMatchTeam);
		GenericPool<ProtoCsmsg.CS_EnterMatchTeam>.Release(cS_EnterMatchTeam, collectionCheck: false);
	}

	public void CS_TickTeamMember(ulong userId)
	{
		CS_TickTeamMember cS_TickTeamMember = GenericPool<ProtoCsmsg.CS_TickTeamMember>.Get();
		cS_TickTeamMember.UserId = (uint)userId;
		NetManager.Instance.Send(cS_TickTeamMember);
		GenericPool<ProtoCsmsg.CS_TickTeamMember>.Release(cS_TickTeamMember, collectionCheck: false);
	}

	public void CS_LeaveMatchTeam()
	{
		CS_LeaveMatchTeam cS_LeaveMatchTeam = GenericPool<ProtoCsmsg.CS_LeaveMatchTeam>.Get();
		NetManager.Instance.Send(cS_LeaveMatchTeam);
		GenericPool<ProtoCsmsg.CS_LeaveMatchTeam>.Release(cS_LeaveMatchTeam, collectionCheck: false);
		_manualLevelMatchTeam = true;
	}

	public void CS_ModifyMatchTeam(int modelobbyid, int modeParam = 0, bool autoMatch = true)
	{
		CS_ModifyMatchTeam cS_ModifyMatchTeam = GenericPool<ProtoCsmsg.CS_ModifyMatchTeam>.Get();
		cS_ModifyMatchTeam.LobbyModeId = modelobbyid;
		cS_ModifyMatchTeam.ModeParam = modeParam;
		cS_ModifyMatchTeam.SkipMatch = !autoMatch;
		NetManager.Instance.Send(cS_ModifyMatchTeam);
		GenericPool<ProtoCsmsg.CS_ModifyMatchTeam>.Release(cS_ModifyMatchTeam, collectionCheck: false);
	}

	public void CS_InviteFriendToTeam(uint user_id, bool applyJoin)
	{
		CS_InviteFriend cS_InviteFriend = GenericPool<CS_InviteFriend>.Get();
		cS_InviteFriend.TargetUserId = user_id;
		cS_InviteFriend.InviteType = (int)inviteType;
		cS_InviteFriend.ApplyJoin = applyJoin;
		NetManager.Instance.Send(cS_InviteFriend);
		GenericPool<CS_InviteFriend>.Release(cS_InviteFriend, collectionCheck: false);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips((ulong)(applyJoin ? 110156 : 110157));
	}

	public void CS_DealReceiveTeamInvitation(uint userid, ulong teamid, bool agree, int _inviteType)
	{
		CS_DealReceiveInvitation cS_DealReceiveInvitation = GenericPool<CS_DealReceiveInvitation>.Get();
		cS_DealReceiveInvitation.FromUserId = userid;
		cS_DealReceiveInvitation.InviteType = _inviteType;
		cS_DealReceiveInvitation.InviteTo = teamid;
		cS_DealReceiveInvitation.Agree = agree;
		cS_DealReceiveInvitation.ApplyJoin = _receiveTeamInvitation.applyJoin;
		NetManager.Instance.Send(cS_DealReceiveInvitation);
		GenericPool<CS_DealReceiveInvitation>.Release(cS_DealReceiveInvitation, collectionCheck: false);
	}

	public void Req_EnterOfflineMode(int modeId)
	{
		CS_EnterOfflineMode cS_EnterOfflineMode = GenericPool<CS_EnterOfflineMode>.Get();
		cS_EnterOfflineMode.LobbyModeId = modeId;
		NetManager.Instance.Send(cS_EnterOfflineMode);
		GenericPool<CS_EnterOfflineMode>.Release(cS_EnterOfflineMode, collectionCheck: false);
	}

	public void Req_ExitOfflineMode()
	{
		CS_ExitOfflineMode cS_ExitOfflineMode = GenericPool<CS_ExitOfflineMode>.Get();
		NetManager.Instance.Send(cS_ExitOfflineMode);
		GenericPool<CS_ExitOfflineMode>.Release(cS_ExitOfflineMode, collectionCheck: false);
	}

	private void On_SC_CreateBattleRoom(IMessage iMsg)
	{
		SC_CreateBattleRoom sC_CreateBattleRoom = (SC_CreateBattleRoom)iMsg;
		if (sC_CreateBattleRoom.ErrorCode != 0)
		{
			CSnapLogInstance.Error("SC_CreateBattleRoom Error:{0}", sC_CreateBattleRoom.ErrorCode.ToString());
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_CreateBattleRoom.ErrorCode);
		}
		else
		{
			_roomData = new RoomData(sC_CreateBattleRoom.Room);
			NotifyRoomChange(roomExisted: true, isLogin: false);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("CreateRoomPanelController");
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("CreateRoomPanelControllerGM");
			EnterRoomWindow();
		}
	}

	private void On_SC_ModifyBattleRoom(IMessage iMsg)
	{
		SC_ModifyBattleRoom sC_ModifyBattleRoom = (SC_ModifyBattleRoom)iMsg;
		if (sC_ModifyBattleRoom.ErrorCode != 0)
		{
			CSnapLogInstance.Error("SC_ModifyBattleRoom Error:{0}", sC_ModifyBattleRoom.ErrorCode.ToString());
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ModifyBattleRoom.ErrorCode);
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("CreateRoomPanelController");
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("CreateRoomPanelControllerGM");
		}
	}

	private void On_SC_StartBattle(IMessage iMsg)
	{
		SC_StartBattle sC_StartBattle = (SC_StartBattle)iMsg;
		if (sC_StartBattle.ErrorCode != 0)
		{
			CSnapLogInstance.Error("SC_StartBattle Error:{0}", sC_StartBattle.ErrorCode.ToString());
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_StartBattle.ErrorCode);
		}
	}

	private void On_SC_AllowJoinBattle(IMessage iMsg)
	{
		_joinBattleInfo = (SC_AllowJoinBattle)iMsg;
		if (modelBattle.IsInBattle)
		{
			CSnapLogInstance.Publish("[ModelRoom] ModelBattle is InBattle, Return!");
			return;
		}
		modelBattle.EnterBattle(E_Battle_Room_Type.PvP);
		if (!RuntimeSetting<GameSetting>.inst.enableGuide)
		{
			ModelGuide model = ModelFacade4All.GetModel<ModelGuide>();
			if (!model.PassGuidePVP)
			{
				model.CS_PassModeGuide();
			}
		}
		if (!_joinBattleInfo.Reconnect)
		{
			EGameMode modeIdByIdMS = (EGameMode)LevelUtils.GetModeIdByIdMS(_joinBattleInfo.MapId);
			bool flag = GameModeUtils.IsPVEMode(modeIdByIdMS);
			CSnapLogInstance.Publish($"[ModelRoom] 匹配成功 mode:{modeIdByIdMS} mapId:{_joinBattleInfo.MapId} isPVE:{flag} 引导中：{CSnap.Core.MonoSingleton<GuideManager>.Instance.Guiding}");
			if (flag && !CSnap.Core.MonoSingleton<GuideManager>.Instance.Guiding)
			{
				CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.DAMicaEvent_PVE_Match();
			}
		}
		ModelFacade4All.GetModel<ModelSetting>().SetMatchType((E_Room_Match_Type)_joinBattleInfo.RoomType);
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMotionBlur(OnShowMotionBlur);
	}

	private void OnShowMotionBlur()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.StartMatchLoadingFadeIn(OnEnterBattle, _joinBattleInfo);
	}

	private void OnEnterBattle()
	{
		Debug.Log("[Loading][ModelRoom] OnEnterBattle....");
		if (_joinBattleInfo == null)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.HideLoadingSceneMask();
			return;
		}
		int battleId = _joinBattleInfo.BattleId;
		int mapId = _joinBattleInfo.MapId;
		int extendModeId = _joinBattleInfo.ExtendModeId;
		uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
		string[] array = _joinBattleInfo.DsAddr.Split(":");
		string text = array[0];
		ushort num = ushort.Parse(array[1]);
		bool reconnect = _joinBattleInfo.Reconnect;
		bool spectator = _joinBattleInfo.Spectator;
		int modeIdByIdMS = LevelUtils.GetModeIdByIdMS(mapId);
		ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(modeIdByIdMS);
		DSConnectionBlackBoard.Reset();
		if (modeSceneConfig != null)
		{
			string text2 = (DSConnectionBlackBoard.SpecifyGameTypeStr = modeSceneConfig.GameTypeClient);
			string text3 = (DSConnectionBlackBoard.SpecifyEntryTypeStr = modeSceneConfig.GameEntryClient);
			Debug.Log($"On_SC_AllowJoinBattle :{mapId},extendModeId:{extendModeId}, EntryType:{text3},GameType:{text2}");
		}
		else
		{
			Debug.LogWarning($"On_SC_AllowJoinBattle Warning:{mapId},extendModeId:{extendModeId} withOut isMsConfig");
		}
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_InGameLoading>();
		DSConnectionBlackBoard.PlayerId = roleId;
		CSnapLogInstance.Publish($"[OnEnterBattle]: SetDsInfomation :kMultiGame,reconnectBattle:{reconnect},ip:{text},port {num}" + $",battleid {battleId},mapid:{mapId},extendModeId:{extendModeId},isObPlayer:{spectator}");
		DSConnectionBlackBoard.SetDsInformation(KGameEntryType.kMultiGame, text, num, (uint)battleId, (uint)mapId, (uint)extendModeId, 0, isStandaloneFormal: false, reconnect, spectator);
		Signals.Get<OnEnterBattleSignal>().Dispatch();
	}

	private void On_SC_PrepareBattle(IMessage iMsg)
	{
		SC_PrepareBattle sC_PrepareBattle = (SC_PrepareBattle)iMsg;
		if (sC_PrepareBattle.ErrorCode != 0)
		{
			CSnapLogInstance.Error("SC_PrepareBattle Error:{0}", sC_PrepareBattle.ErrorCode.ToString());
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_PrepareBattle.ErrorCode);
		}
	}

	private void On_SC_CancelPrepareBattle(IMessage iMsg)
	{
		SC_CancelPrepareBattle sC_CancelPrepareBattle = (SC_CancelPrepareBattle)iMsg;
		if (sC_CancelPrepareBattle.ErrorCode != 0)
		{
			CSnapLogInstance.Error("SC_CancelPrepareBattle Error:{0}", sC_CancelPrepareBattle.ErrorCode.ToString());
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_CancelPrepareBattle.ErrorCode);
		}
	}

	private void On_SC_UpdateBattleRoomUsers(IMessage iMsg)
	{
		SC_UpdateBattleRoomUsers sC_UpdateBattleRoomUsers = (SC_UpdateBattleRoomUsers)iMsg;
		if (_roomData.roomId == 0)
		{
			return;
		}
		int num = -1;
		uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
		HashSet<ulong> hashSet = new HashSet<ulong>();
		if (_roomData.roomUsers != null)
		{
			for (int i = 0; i < _roomData.roomUsers.Count; i++)
			{
				if (_roomData.roomUsers.get_Item(i).userId == roleId)
				{
					num = i;
				}
				hashSet.Add(_roomData.roomUsers.get_Item(i).userId);
			}
		}
		int num2 = -1;
		_roomData.roomUsers = new Dictionary<int, RoomUserData>();
		_roomData.realUserNum = 0;
		for (int j = 0; j < sC_UpdateBattleRoomUsers.AllUsers.Count; j++)
		{
			UserBattleShowInfo userBattleShowInfo = sC_UpdateBattleRoomUsers.AllUsers.get_Item(j);
			if (userBattleShowInfo.UserBaseSimpleShow != null)
			{
				RoomUserData value = new RoomUserData(userBattleShowInfo, watcher: false);
				_roomData.roomUsers.Add(j, value);
				if (!value.isAi)
				{
					_roomData.realUserNum++;
				}
			}
			else
			{
				_roomData.roomUsers.Add(j, default);
			}
			if (_roomData.roomUsers.get_Item(j).userId == roleId)
			{
				num2 = j;
			}
			if (hashSet.Contains(roleId) && _roomData.roomUsers.get_Item(j).userId != 0L && !hashSet.Contains(_roomData.roomUsers.get_Item(j).userId) && !_roomData.roomUsers.get_Item(j).isAi)
			{
				LocalizationManager.Instance.TryGetLanguage(980uL, out var value2);
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(string.Format(value2, _roomData.roomUsers.get_Item(j).userName));
			}
		}
		_roomData.roomWatchers = new Dictionary<int, RoomUserData>();
		for (int k = 0; k < sC_UpdateBattleRoomUsers.AllSpectator.Count; k++)
		{
			UserBattleShowInfo userBattleShowInfo2 = sC_UpdateBattleRoomUsers.AllSpectator.get_Item(k);
			if (userBattleShowInfo2.UserBaseSimpleShow != null)
			{
				RoomUserData value3 = new RoomUserData(userBattleShowInfo2, watcher: true);
				_roomData.roomWatchers.Add(k, value3);
			}
			else
			{
				_roomData.roomWatchers.Add(k, default);
			}
			if (_roomData.roomWatchers.get_Item(k).userId == roleId)
			{
				num2 = k;
			}
		}
		if (num != -1 && num != num2)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(975uL);
		}
		Signals.Get<RefreshRoomWindowSignal>().Dispatch(XSingleton<RoomWindowData>.Instance.RefreshUserList());
	}

	private void On_SC_LoginBattleRoomInfo(IMessage iMsg)
	{
		if (modelBattle.IsInBattle)
		{
			CSnapLogInstance.Publish("[ModelRoom] ModelBattle is InBattle, Return!");
			return;
		}
		SC_LoginBattleRoomInfo sC_LoginBattleRoomInfo = (SC_LoginBattleRoomInfo)iMsg;
		if (sC_LoginBattleRoomInfo.Room != null && sC_LoginBattleRoomInfo.Room.RoomId >= 0)
		{
			_roomData = new RoomData(sC_LoginBattleRoomInfo.Room);
			NotifyRoomChange(roomExisted: true, isLogin: true);
			ModelBattleSettle model = ModelFacade4All.GetModel<ModelBattleSettle>();
			if ((model != null && model.Source != eBattleSettleSource.None) || Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3)
			{
				return;
			}
			if (_roomData.matchType == E_Room_Match_Type.NewMatch)
			{
				if (sC_LoginBattleRoomInfo.DsEntryForbidden)
				{
					CS_LeaveMatchTeam();
					return;
				}
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageBox(868uL, 711uL, 2, () =>
				{
					CS_EnterBattleRoom(_roomData.roomId);
				}, null, null, null, 0uL);
			}
			else
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ClearWindowStack();
				EnterRoomWindow();
			}
		}
		else
		{
			NotifyRoomChange(roomExisted: false, isLogin: true);
		}
	}

	private void On_SC_ViewBattleRoom(IMessage iMsg)
	{
		SC_ViewBattleRoom sC_ViewBattleRoom = (SC_ViewBattleRoom)iMsg;
		foreach (GameBattleRoomOverview item in sC_ViewBattleRoom.Room)
		{
			_dcRoomDatas.set_Item(item.RoomId, new RoomData(item));
		}
		_roomMaxCount = sC_ViewBattleRoom.TotalCount;
		Signals.Get<RefreshRoomListSignal>().Dispatch();
	}

	private void On_SC_UpdateViewBattleRoom(IMessage iMsg)
	{
		foreach (GameBattleRoomOverview item in ((SC_UpdateViewBattleRoom)iMsg).Room)
		{
			if (!_dcRoomDatas.ContainsKey(item.RoomId))
			{
				_roomMaxCount++;
			}
			_dcRoomDatas.set_Item(item.RoomId, new RoomData(item));
		}
		Signals.Get<RefreshRoomListSignal>().Dispatch();
	}

	private void On_SC_AllotRobot(IMessage iMsg)
	{
		SC_AllotRobot sC_AllotRobot = (SC_AllotRobot)iMsg;
		if (sC_AllotRobot.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_AllotRobot.ErrorCode);
		}
	}

	private void On_SC_RemoveAllotRobot(IMessage iMsg)
	{
		SC_RemoveAllotRobot sC_RemoveAllotRobot = (SC_RemoveAllotRobot)iMsg;
		if (sC_RemoveAllotRobot.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_RemoveAllotRobot.ErrorCode);
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(979uL);
		}
	}

	private void On_SC_RemoveViewBattleRoom(IMessage iMsg)
	{
		SC_RemoveViewBattleRoom sC_RemoveViewBattleRoom = (SC_RemoveViewBattleRoom)iMsg;
		bool flag = false;
		foreach (uint item in sC_RemoveViewBattleRoom.RoomId)
		{
			if (_dcRoomDatas.ContainsKey(item))
			{
				_roomMaxCount--;
				_dcRoomDatas.Remove(item);
				flag = true;
			}
		}
		if (flag)
		{
			Signals.Get<RefreshRoomListSignal>().Dispatch();
		}
	}

	private void On_SC_EnterBattleRoom(IMessage iMsg)
	{
		if (modelBattle.IsInBattle)
		{
			CSnapLogInstance.Publish("[ModelRoom] ModelBattle is InBattle, Return!");
			return;
		}
		SC_EnterBattleRoom sC_EnterBattleRoom = (SC_EnterBattleRoom)iMsg;
		if (sC_EnterBattleRoom.ErrorCode != 0)
		{
			return;
		}
		ModelFacade4All.GetModel<ModelConfig>().DownloadGameModePackage(sC_EnterBattleRoom.Room.LobbyModeId);
		_roomData = new RoomData(sC_EnterBattleRoom.Room);
		NotifyRoomChange(roomExisted: true, isLogin: false);
		if (_roomData.state == E_Battle_Room_State.Created)
		{
			if (!CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("RoomListWindowController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.OpenScreen("RoomListWindowController");
			}
			else
			{
				EnterRoomWindow();
			}
		}
	}

	private void On_SC_ExchangeRoomPos(IMessage iMsg)
	{
		SC_ExchangeRoomPos sC_ExchangeRoomPos = (SC_ExchangeRoomPos)iMsg;
		if (sC_ExchangeRoomPos.ErrorCode != 0)
		{
			CSnapLogInstance.Error("SC_ExchangeRoomPos Error:{0}", sC_ExchangeRoomPos.ErrorCode.ToString());
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ExchangeRoomPos.ErrorCode);
			return;
		}
		bool flag = false;
		uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
		int num = -1;
		foreach (int key in _roomData.roomUsers.Keys)
		{
			RoomUserData roomUserData = _roomData.roomUsers.get_Item(key);
			if (roomUserData.userId == roleId)
			{
				flag = roomUserData.isOwner;
				num = key;
				break;
			}
		}
		if (sC_ExchangeRoomPos.TargetPosIndex < _roomData.maxUserNum)
		{
			if (num == sC_ExchangeRoomPos.LaunchPosIndex && _roomData.roomUsers.get_Item(sC_ExchangeRoomPos.TargetPosIndex).userId != 0L && !_roomData.roomUsers.get_Item(sC_ExchangeRoomPos.TargetPosIndex).isAi)
			{
				if (_exchangePosTimeDic == null)
				{
					_exchangePosTimeDic = new Dictionary<ulong, long>();
				}
				_exchangePosTimeDic.set_Item(_roomData.roomUsers.get_Item(sC_ExchangeRoomPos.TargetPosIndex).userId, Util.GetServerTimeStampMs());
			}
			if (!flag && _roomData.roomUsers.get_Item(sC_ExchangeRoomPos.TargetPosIndex).userId != 0L && !_roomData.roomUsers.get_Item(sC_ExchangeRoomPos.TargetPosIndex).isAi)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(976uL);
			}
		}
		Signals.Get<RefreshRoomWindowSignal>().Dispatch(XSingleton<RoomWindowData>.Instance.ExchangePos(sC_ExchangeRoomPos.LaunchPosIndex, sC_ExchangeRoomPos.TargetPosIndex, sC_ExchangeRoomPos.TimeLimit));
	}

	private void On_SC_ConfirmExchangeRoomPos(IMessage iMsg)
	{
		SC_ConfirmExchangeRoomPos sC_ConfirmExchangeRoomPos = (SC_ConfirmExchangeRoomPos)iMsg;
		if (sC_ConfirmExchangeRoomPos.ErrorCode != 0)
		{
			CSnapLogInstance.Error("SC_ConfirmExchangeRoomPos Error:{0}", sC_ConfirmExchangeRoomPos.ErrorCode.ToString());
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ConfirmExchangeRoomPos.ErrorCode);
			return;
		}
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		if (!sC_ConfirmExchangeRoomPos.Agree && !IsRoomOwner(model.UserData.userId))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(991uL);
		}
	}

	private void On_SC_LeaveBattleRoom(IMessage iMsg)
	{
		SC_LeaveBattleRoom sC_LeaveBattleRoom = (SC_LeaveBattleRoom)iMsg;
		if (sC_LeaveBattleRoom.ErrorCode != 0)
		{
			CSnapLogInstance.Error("SC_LeaveBattleRoom Error:{0}", sC_LeaveBattleRoom.ErrorCode.ToString());
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_LeaveBattleRoom.ErrorCode);
		}
		else if (sC_LeaveBattleRoom.RetLobby)
		{
			_roomData = default;
			NotifyRoomChange(roomExisted: false, isLogin: false);
			if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("RoomWindowController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("RoomWindowController");
			}
			if (CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("NDRoomWindowController"))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseScreen("NDRoomWindowController");
			}
		}
	}

	private void On_SC_UpdateBattleRoom(IMessage iMsg)
	{
		SC_UpdateBattleRoom sC_UpdateBattleRoom = (SC_UpdateBattleRoom)iMsg;
		_roomData.type = (E_Battle_Room_Type)sC_UpdateBattleRoom.Room.BattleType;
		_roomData.mapId = sC_UpdateBattleRoom.Room.MapId;
		_roomData.mapCfgId = LevelUtils.GetSceneIdByIdMS(sC_UpdateBattleRoom.Room.MapId);
		_roomData.modeId = LevelUtils.GetModeIdByIdMS(sC_UpdateBattleRoom.Room.MapId);
		_roomData.state = (E_Battle_Room_State)sC_UpdateBattleRoom.Room.RoomState;
		_roomData.matchType = (E_Room_Match_Type)sC_UpdateBattleRoom.Room.RoomType;
		_roomData.lobbyModeId = sC_UpdateBattleRoom.Room.LobbyModeId;
		if (_roomData.roomSetting != null)
		{
			_roomData.roomSetting.Clear();
			foreach (KeyValuePair<int, int> item in sC_UpdateBattleRoom.Room.Setting)
			{
				if (item.Value == 1)
				{
					_roomData.roomSetting.Add(item.Key, 1);
				}
			}
		}
		Signals.Get<RefreshRoomWindowSignal>().Dispatch(XSingleton<RoomWindowData>.Instance.RefreshWindow());
	}

	private void On_SC_TickRoomMember(IMessage iMsg)
	{
		SC_TickRoomMember sC_TickRoomMember = (SC_TickRoomMember)iMsg;
		if (sC_TickRoomMember.ErrorCode != 0)
		{
			CSnapLogInstance.Error("SC_TickRoomMember Error:{0}", sC_TickRoomMember.ErrorCode.ToString());
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_TickRoomMember.ErrorCode);
			return;
		}
		uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
		if (ModelFacade4All.GetModel<ModelPlayer>().RoleId == sC_TickRoomMember.UserId)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(9043uL);
			_roomData = default;
			NotifyRoomChange(roomExisted: false, isLogin: false);
			ModelFacade4Lobby.GetModel<ModelLobby>().EnterLobbyMain();
			return;
		}
		Dictionary<int, RoomUserData>.ValueCollection values = GetCurRoomData().roomUsers.Values;
		bool flag = false;
		RoomUserData roomUserData = default;
		foreach (RoomUserData item in values)
		{
			if (item.userId == sC_TickRoomMember.UserId)
			{
				roomUserData = item;
			}
			if (item.userId == roleId)
			{
				flag = item.isOwner;
			}
		}
		if ((roomUserData.userId != 0) & flag)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(978uL);
		}
	}

	private void On_SC_CreateMatchTeam(IMessage iMsg)
	{
		SC_CreateMatchTeam sC_CreateMatchTeam = (SC_CreateMatchTeam)iMsg;
		if (sC_CreateMatchTeam.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_CreateMatchTeam.ErrorCode);
			return;
		}
		_battleTeamData = new CGameBattleTeamData(sC_CreateMatchTeam.Team);
		Signals.Get<MatchRoomWindowSignal>().Dispatch();
		if (_inviteUser != 0)
		{
			CS_InviteFriendToTeam(_inviteUser, applyJoin: false);
			_inviteUser = 0u;
		}
	}

	private void On_SC_CancelMatch(IMessage iMsg)
	{
		SC_CancelMatch sC_CancelMatch = (SC_CancelMatch)iMsg;
		if (sC_CancelMatch.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_CancelMatch.ErrorCode);
			return;
		}
		_battleTeamData.ChangeStartTime(0L);
		_matchTimeStamp = 0L;
		Signals.Get<CancelMatchSignal>().Dispatch();
		if (!_battleTeamData.bTeamUp)
		{
			CS_LeaveMatchTeam();
		}
	}

	private void On_SC_LoginMatchTeamInfo(IMessage iMsg)
	{
		SC_LoginMatchTeamInfo sC_LoginMatchTeamInfo = (SC_LoginMatchTeamInfo)iMsg;
		_battleTeamData = new CGameBattleTeamData(sC_LoginMatchTeamInfo.Team);
		Signals.Get<LogInMatchTeamSignal>().Dispatch();
	}

	private void On_SC_PrepareTeam(IMessage iMsg)
	{
		SC_PrepareTeam sC_PrepareTeam = (SC_PrepareTeam)iMsg;
		if (sC_PrepareTeam.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_PrepareTeam.ErrorCode);
		}
	}

	private void On_SC_StartMatch(IMessage iMsg)
	{
		SC_StartMatch sC_StartMatch = iMsg as SC_StartMatch;
		if (sC_StartMatch.ErrorCode != 0 && sC_StartMatch.ErrorCode != 69)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_StartMatch.ErrorCode);
		}
	}

	private void On_SC_AddMatchTeamUser(IMessage iMsg)
	{
		SC_AddMatchTeamUser sC_AddMatchTeamUser = (SC_AddMatchTeamUser)iMsg;
		_addMatchTeamUserData = new CAddMatchTeamUser(sC_AddMatchTeamUser);
		_addMatchTeamUserData.index = sC_AddMatchTeamUser.Index;
		if (_battleTeamData.allUsers != null)
		{
			_battleTeamData.allUsers[_addMatchTeamUserData.index] = _addMatchTeamUserData.user;
			_battleTeamData.bTeamUp = GetTeamUserCount() > 1;
		}
		Signals.Get<AddMatchTeamUserSignal>().Dispatch();
	}

	private void On_SC_RemoveMatchTeamUser(IMessage iMsg)
	{
		SC_RemoveMatchTeamUser sC_RemoveMatchTeamUser = (SC_RemoveMatchTeamUser)iMsg;
		if (_battleTeamData.allUsers != null)
		{
			for (int i = 0; i < _battleTeamData.allUsers.Length; i++)
			{
				if (_battleTeamData.allUsers[i].user_base.userId == sC_RemoveMatchTeamUser.UserId)
				{
					_battleTeamData.allUsers[i] = default;
					break;
				}
			}
		}
		if (sC_RemoveMatchTeamUser.UserId == ModelFacade4All.GetModel<ModelPlayer>().RoleId)
		{
			_battleTeamData = default;
		}
		Signals.Get<RemoveMatchTeamUserSignal>().Dispatch(sC_RemoveMatchTeamUser.UserId);
	}

	private void On_SC_UpdateMatchTeam(IMessage iMsg)
	{
		SC_UpdateMatchTeam sC_UpdateMatchTeam = (SC_UpdateMatchTeam)iMsg;
		if (_battleTeamData.teamState <= E_Battle_Team_State.BattleMatching && sC_UpdateMatchTeam.TeamState == 2)
		{
			_battleTeamData.ChangeStartTime(Util.GetServerTimeStampMs());
		}
		_battleTeamData.ChangeState((E_Battle_Team_State)sC_UpdateMatchTeam.TeamState);
		_battleTeamData.ChangeModeLobbyId(sC_UpdateMatchTeam.LobbyModeId);
		_battleTeamData.ChangeModeParam(sC_UpdateMatchTeam.ModeParam);
		_battleTeamData.ChangeRecruit(sC_UpdateMatchTeam.Recruit);
		if (sC_UpdateMatchTeam.Team != null)
		{
			_battleTeamData.ChangeUserList(sC_UpdateMatchTeam.Team.AllUsers);
		}
		ModelConfig model = ModelFacade4All.GetModel<ModelConfig>();
		if (model.selectGameMode != sC_UpdateMatchTeam.LobbyModeId)
		{
			model.selectGameMode = sC_UpdateMatchTeam.LobbyModeId;
			model.DownloadGameModePackage(sC_UpdateMatchTeam.LobbyModeId);
			Signals.Get<LobbyGameModeChangeSignal>().Dispatch(model.selectGameMode, arg2: true);
		}
		ModelFacade4Lobby.GetModel<ModelTower>().SetAutoMatch(!sC_UpdateMatchTeam.SkipMatch);
		Signals.Get<UpdateMatchTeamSignal>().Dispatch();
		if (sC_UpdateMatchTeam.Team == null)
		{
			return;
		}
		for (int i = 0; i < sC_UpdateMatchTeam.Team.AllUsers.Count; i++)
		{
			UserMatchBattleInfo userMatchBattleInfo = sC_UpdateMatchTeam.Team.AllUsers.get_Item(i);
			if (userMatchBattleInfo.UserBaseSimpleShow != null)
			{
				UpdateUserState(userMatchBattleInfo.UserBaseSimpleShow.UserId, userMatchBattleInfo.UserTroopShowBase, userMatchBattleInfo.State, userMatchBattleInfo.Owner);
			}
		}
	}

	private void On_SC_EnterMatchTeam(IMessage iMsg)
	{
		SC_EnterMatchTeam sC_EnterMatchTeam = (SC_EnterMatchTeam)iMsg;
		if (sC_EnterMatchTeam.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_EnterMatchTeam.ErrorCode);
			return;
		}
		_battleTeamData = new CGameBattleTeamData(sC_EnterMatchTeam.Team);
		ModelConfig model = ModelFacade4All.GetModel<ModelConfig>();
		model.selectGameMode = _battleTeamData.lobbyModeId;
		model.DownloadGameModePackage(_battleTeamData.lobbyModeId);
		ModelFacade4Lobby.GetModel<ModelLobby>().EnterLobbyMain();
		Signals.Get<MatchEnterTeamSignal>().Dispatch();
	}

	private void On_SC_TickTeamMember(IMessage iMsg)
	{
		SC_TickTeamMember sC_TickTeamMember = (SC_TickTeamMember)iMsg;
		if (sC_TickTeamMember.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_TickTeamMember.ErrorCode);
			return;
		}
		if (sC_TickTeamMember.UserId == ModelFacade4All.GetModel<ModelPlayer>().RoleId)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(396uL);
			_battleTeamData = default;
		}
		Signals.Get<TickTeamMember>().Dispatch(sC_TickTeamMember.UserId);
	}

	private void On_SC_UpdateMatchTeamUserState(IMessage iMsg)
	{
		SC_UpdateMatchTeamUserState sC_UpdateMatchTeamUserState = (SC_UpdateMatchTeamUserState)iMsg;
		UpdateUserState(sC_UpdateMatchTeamUserState.UserId, sC_UpdateMatchTeamUserState.TroopBase, sC_UpdateMatchTeamUserState.State, sC_UpdateMatchTeamUserState.Owner);
	}

	private void UpdateUserState(uint userId, UserTroopShowBase troopData, int state, bool owner)
	{
		if (_battleTeamData.allUsers == null)
		{
			CSnapLogInstance.Error("_battleTeamData.allUsers is null");
			return;
		}
		for (int i = 0; i < _battleTeamData.allUsers.Length; i++)
		{
			if (_battleTeamData.allUsers[i].user_base.userId == userId)
			{
				_battleTeamData.allUsers[i].ChangeState((E_User_Match_State)state);
				if (troopData != null)
				{
					_battleTeamData.allUsers[i].troop = new CUserTroop(troopData);
					Signals.Get<UpdateMatchTeamUserSignal>().Dispatch();
				}
				_battleTeamData.allUsers[i].owner = owner;
				break;
			}
		}
		Signals.Get<UpdateMatchTeamUserStateSignal>().Dispatch(userId, state);
	}

	private void On_SC_LeaveMatchTeam(IMessage iMsg)
	{
		SC_LeaveMatchTeam sC_LeaveMatchTeam = (SC_LeaveMatchTeam)iMsg;
		if (sC_LeaveMatchTeam.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_LeaveMatchTeam.ErrorCode);
			return;
		}
		if (IsInTeamRecruit() && _battleTeamData.isOwner)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(110019uL);
		}
		_battleTeamData = default;
		Signals.Get<LeaveMatchTeamSignal>().Dispatch();
	}

	private void On_SC_MatchResult(IMessage iMsg)
	{
		SC_MatchResult sC_MatchResult = (SC_MatchResult)iMsg;
		_battleTeamData.ChangeStartTime(0L);
		_matchTimeStamp = 0L;
		if (sC_MatchResult.Code == 604)
		{
			_manualLevelMatchTeam = false;
			return;
		}
		cfg.client.ErrorCode errorCode = PbConfigManager.GetTables().TbErrorCode.Get(sC_MatchResult.Code);
		if (errorCode == null)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_MatchResult.Code);
			return;
		}
		if (sC_MatchResult.Code == 605)
		{
			if (_manualLevelMatchTeam)
			{
				_battleTeamData = default;
				_manualLevelMatchTeam = false;
				return;
			}
			_battleTeamData = default;
			Signals.Get<MatchResultSignal>().Dispatch(sC_MatchResult.Code);
			Signals.Get<LeaveMatchTeamSignal>().Dispatch();
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageBox((ulong)errorCode.Text.Value, 104uL, 2, ReturnToLobby, null, null, null, 0uL);
			return;
		}
		_manualLevelMatchTeam = false;
		if (sC_MatchResult.Code == 600)
		{
			if (_battleTeamData.isOwner)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageBox((ulong)errorCode.Text.Value, 104uL, 0, RequestPrepareTeam, ReturnToMatchWindow, null, null, 0uL);
			}
		}
		else
		{
			Signals.Get<MatchResultSignal>().Dispatch(sC_MatchResult.Code);
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageBox((ulong)errorCode.Text.Value, 104uL, 2, null, null, null, null, 0uL);
		}
	}

	private void ReturnToLobby()
	{
		ModelFacade4Lobby.GetModel<ModelLobby>().EnterLobbyMain();
	}

	private void ReturnToMatchWindow()
	{
		if (IsSingleBattleTeam())
		{
			CS_LeaveMatchTeam();
		}
	}

	private void RequestPrepareTeam()
	{
		CS_PrepareTeam(prepare: true);
	}

	private void On_SC_ModifyMatchTeam(IMessage iMsg)
	{
		SC_ModifyMatchTeam sC_ModifyMatchTeam = (SC_ModifyMatchTeam)iMsg;
		if (sC_ModifyMatchTeam.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_ModifyMatchTeam.ErrorCode);
		}
		else
		{
			Signals.Get<ModifyMatchTeamSignal>().Dispatch();
		}
	}

	private void On_SC_InviteFriendToTeam(IMessage iMsg)
	{
		SC_InviteFriendToTeam sC_InviteFriendToTeam = (SC_InviteFriendToTeam)iMsg;
		if (sC_InviteFriendToTeam.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_InviteFriendToTeam.ErrorCode);
		}
	}

	private void On_SC_InviteFriend(IMessage iMsg)
	{
		SC_InviteFriend sC_InviteFriend = (SC_InviteFriend)iMsg;
		if (sC_InviteFriend.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_InviteFriend.ErrorCode);
		}
	}

	private void On_SC_ReceiveInvitation(IMessage iMsg)
	{
		SC_ReceiveInvitation sC_ReceiveInvitation = (SC_ReceiveInvitation)iMsg;
		_receiveTeamInvitation = new CReceiveTeamInvitation(sC_ReceiveInvitation);
		inviteType = (FRIEND_INVITE_TYPE)sC_ReceiveInvitation.InviteType;
		Signals.Get<ReceiveTeamInvitationSignal>().Dispatch();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 3 && !CSnap.Core.MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("SettingWindowController"))
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("TeamReceiveInvitationPanelController");
		}
	}

	private void On_SC_DealReceiveInvitation(IMessage iMsg)
	{
		SC_DealReceiveInvitation sC_DealReceiveInvitation = (SC_DealReceiveInvitation)iMsg;
		if (sC_DealReceiveInvitation.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_DealReceiveInvitation.ErrorCode);
		}
		else
		{
			Signals.Get<DealReceiveTeamInvitationSignal>().Dispatch(sC_DealReceiveInvitation.InviteType, sC_DealReceiveInvitation.InviteTo);
		}
	}

	private void On_SC_EnterOfflineMode(IMessage iMsg)
	{
		if (modelBattle.IsInBattle)
		{
			CSnapLogInstance.Publish("[ModelRoom] ModelBattle is InBattle, Return!");
			return;
		}
		SC_EnterOfflineMode sC_EnterOfflineMode = (SC_EnterOfflineMode)iMsg;
		if (sC_EnterOfflineMode.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_EnterOfflineMode.ErrorCode);
			return;
		}
		E_Battle_Mode_Lobby lobbyModeId = (E_Battle_Mode_Lobby)sC_EnterOfflineMode.LobbyModeId;
		EnterOfflineMode(lobbyModeId);
	}

	private void NotifyRoomChange(bool roomExisted, bool isLogin)
	{
		Signals.Get<OnBattleRoomDataChange>().Dispatch(roomExisted, isLogin);
	}

	public void EnterOfflineMode(E_Battle_Mode_Lobby mode)
	{
		switch (mode)
		{
		case E_Battle_Mode_Lobby.Tutorial:
			EnterTutorialScene();
			break;
		case E_Battle_Mode_Lobby.Prologue:
			EnterPrologueScene();
			break;
		case E_Battle_Mode_Lobby.ShootingRange:
			EnterFiringRangeScene();
			break;
		case E_Battle_Mode_Lobby.Replay:
			EnterReplayScene();
			break;
		default:
			Log.Error($"[ModelRoom] Mode error, {mode} is not offlineMode.");
			break;
		}
		ModelFacade4All.GetModel<ModelBattle>().EnterSingleBattle(mode);
	}

	public void EnterProfilerStandAlone()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.StartMatchLoadingFadeIn(OnEnterProfilerStandAlone, null, 10091004);
		ModelFacade4All.GetModel<ModelBattle>().EnterSingleBattle(E_Battle_Mode_Lobby.Prologue);
	}

	private void OnEnterProfilerStandAlone()
	{
		DSConnectionBlackBoard.Reset();
		DSConnectionBlackBoard.SpecifyGameTypeStr = "NewGuideStandalone_Client";
		DSConnectionBlackBoard.SpecifyEntryTypeStr = "CustomStandaloneEntry";
		_ = PbConfigManager.GetTables().TbGameModeLobby.Get(50002).MapPool;
		int mapid = 50021004;
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_InGameLoading>();
		DSConnectionBlackBoard.PlayerId = 1u;
		DSConnectionBlackBoard.SetDsInformation(KGameEntryType.kStandalone, "127.0.0.1", 60000, 1u, (uint)mapid, 0u, 0, isStandaloneFormal: true);
		ModelFacade4All.GetModel<ModelGM>().IsTestPrologue = true;
	}

	private void EnterReplayScene()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() >= 2)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMotionBlur(OnShowMotionBlurEnterReplay);
		}
		else
		{
			OnShowMotionBlurEnterReplay();
		}
	}

	private void OnShowMotionBlurEnterReplay()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.StartMatchLoadingFadeIn(OnEnterReplay, 20021005);
	}

	private void EnterFiringRangeScene()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() >= 2)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMotionBlur(OnShowMotionBlurEnterFiringRange);
		}
		else
		{
			OnShowMotionBlurEnterFiringRange();
		}
	}

	private void OnShowMotionBlurEnterFiringRange()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.StartMatchLoadingFadeIn(OnEnterFiringRange, 20021005);
	}

	private void OnEnterReplay()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseAll(animate: false, clearCache: true);
		AssetBundleManager.LoadScene("Assets/GameRes/Scenes/SimpleScene/03_GamePlay_Playback.unity", LoadSceneMode.Single);
	}

	private void OnEnterFiringRange()
	{
		DSConnectionBlackBoard.Reset();
		DSConnectionBlackBoard.SpecifyGameTypeStr = "TPSGameFiringRange_Client";
		DSConnectionBlackBoard.SpecifyEntryTypeStr = "CustomFiringRangeEntry";
		Dictionary<int, int> mapPool = PbConfigManager.GetTables().TbGameModeLobby.Get(50003).MapPool;
		int num = 0;
		foreach (int key in mapPool.Keys)
		{
			if (num == 0)
			{
				num = key;
				break;
			}
		}
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_InGameLoading>();
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		int num2 = 0;
		num2 |= 1;
		num2 |= 2;
		DSConnectionBlackBoard.SetStandaloneSimulatePlayerInfo(model.SimulateBattlePlayerSyncInfo(num2, 1u, 1u));
		DSConnectionBlackBoard.PlayerId = model.UserData.userId;
		DSConnectionBlackBoard.SetDsInformation(KGameEntryType.kStandalone, "127.0.0.1", 60000, 1u, (uint)num, 0u, 0, isStandaloneFormal: true);
		ModelFacade4All.GetModel<ModelGM>().IsTestPrologue = true;
	}

	private void EnterPrologueScene()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() >= 2)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMotionBlur(OnShowMotionBlurEnterPrologue);
		}
		else
		{
			OnShowMotionBlurEnterPrologue();
		}
	}

	private void OnShowMotionBlurEnterPrologue()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.StartMatchLoadingFadeIn(OnEnterPrologue, 10091004);
	}

	private void OnEnterPrologue()
	{
		DSConnectionBlackBoard.Reset();
		DSConnectionBlackBoard.SpecifyGameTypeStr = "NewGuideStandalone_Client";
		DSConnectionBlackBoard.SpecifyEntryTypeStr = "CustomStandaloneEntry";
		Dictionary<int, int> mapPool = PbConfigManager.GetTables().TbGameModeLobby.Get(50002).MapPool;
		int num = 0;
		foreach (int key in mapPool.Keys)
		{
			if (num == 0)
			{
				num = key;
				break;
			}
		}
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_InGameLoading>();
		DSConnectionBlackBoard.PlayerId = 1u;
		DSConnectionBlackBoard.SetDsInformation(KGameEntryType.kStandalone, "127.0.0.1", 60000, 1u, (uint)num, 0u, 0, isStandaloneFormal: true);
		ModelFacade4All.GetModel<ModelGM>().IsTestPrologue = true;
	}

	private void EnterTutorialScene()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() >= 2)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMotionBlur(OnShowMotionBlurEnterTutorial);
		}
		else
		{
			OnShowMotionBlurEnterTutorial();
		}
	}

	private void OnShowMotionBlurEnterTutorial()
	{
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.StartMatchLoadingFadeIn(OnEnterTutorial, 10081002);
	}

	private void OnEnterTutorial()
	{
		Signals.Get<EnterOfflineModeSignal>().Dispatch(50001);
		DSConnectionBlackBoard.Reset();
		DSConnectionBlackBoard.SpecifyGameTypeStr = "NewGuideStandalone_Client";
		DSConnectionBlackBoard.SpecifyEntryTypeStr = "CustomStandaloneEntry";
		Dictionary<int, int> mapPool = PbConfigManager.GetTables().TbGameModeLobby.Get(50001).MapPool;
		int num = 0;
		foreach (int key in mapPool.Keys)
		{
			if (num == 0)
			{
				num = key;
				break;
			}
		}
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_InGameLoading>();
		DSConnectionBlackBoard.PlayerId = 1u;
		DSConnectionBlackBoard.SetDsInformation(KGameEntryType.kStandalone, "127.0.0.1", 60000, 1u, (uint)num, 0u, 0, isStandaloneFormal: true);
		ModelFacade4All.GetModel<ModelGM>().IsTestPrologue = true;
	}
}
