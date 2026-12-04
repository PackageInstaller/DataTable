#define LOG_WARNING
#define LOG_PUBLISH
using System.Linq;
using CSnap.Client;
using CSnap.Core;
using CSnap.Setting;
using CustomGamePlay;
using Google.Protobuf;
using Main.Client;
using ProtoCsmsg;

namespace Model;

public class ModelBattle : ModelBase
{
	private E_Battle_Room_Type _battleType;

	private E_Battle_Mode_Lobby _singleModeLobby;

	private bool _isInBattleRoom;

	private bool _isInBattleTeam;

	private bool _isInBattleSettle;

	private uint _roomId;

	private PlayerQuitBattleReason _quitReason = PlayerQuitBattleReason.kQuitByPlayerSelf;

	private DsaPingManager _dsaPingMgr;

	public bool IsInBattle => _battleType != E_Battle_Room_Type.None;

	public int BattleAreaId => _dsaPingMgr.AreaId;

	public bool IsInBattleSettle => _isInBattleSettle;

	protected override void Ctor()
	{
		_battleType = E_Battle_Room_Type.None;
		BindServerMessage(typeof(SC_AllowJoinBattle), On_SC_AllowJoinBattle);
		BindServerMessage(typeof(SC_LoginBattleRoomInfo), On_SC_LoginBattleRoomInfo);
		BindServerMessage(typeof(SC_EnterBattleRoom), On_SC_EnterBattleRoom);
		BindServerMessage(typeof(SC_EnterOfflineMode), On_SC_EnterOfflineMode);
		BindServerMessage(typeof(SC_UpdateBattleRoom), On_SC_UpdateBattleRoom);
		BindServerMessage(typeof(SC_UpdateMatchTeam), On_SC_UpdateMatchTeam);
		BindServerMessage(typeof(SC_LeaveBattleRoom), On_SC_LeaveBattleRoom);
		BindServerMessage(typeof(SC_DsaPingServerList), On_SC_DsaPingServerList);
		Signals.Get<PlayerForceLogoutGameSignal>().RemoveListener(OnPlayerForceLogoutGameSignal);
		_dsaPingMgr = new DsaPingManager();
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_AllowJoinBattle), On_SC_AllowJoinBattle);
		UnbindServerMessage(typeof(SC_LoginBattleRoomInfo), On_SC_LoginBattleRoomInfo);
		UnbindServerMessage(typeof(SC_EnterBattleRoom), On_SC_EnterBattleRoom);
		UnbindServerMessage(typeof(SC_EnterOfflineMode), On_SC_EnterOfflineMode);
		UnbindServerMessage(typeof(SC_UpdateBattleRoom), On_SC_UpdateBattleRoom);
		UnbindServerMessage(typeof(SC_UpdateMatchTeam), On_SC_UpdateMatchTeam);
		UnbindServerMessage(typeof(SC_LeaveBattleRoom), On_SC_LeaveBattleRoom);
		UnbindServerMessage(typeof(SC_DsaPingServerList), On_SC_DsaPingServerList);
		Signals.Get<PlayerForceLogoutGameSignal>().RemoveListener(OnPlayerForceLogoutGameSignal);
		_dsaPingMgr?.Dispose();
		_dsaPingMgr = null;
	}

	protected override void OnReset()
	{
		_isInBattleRoom = false;
		_isInBattleTeam = false;
		_isInBattleSettle = false;
		_roomId = 0u;
		_quitReason = PlayerQuitBattleReason.kQuitByPlayerSelf;
	}

	public void EnterSingleBattle(E_Battle_Mode_Lobby mode)
	{
		if (_battleType == E_Battle_Room_Type.None)
		{
			_battleType = E_Battle_Room_Type.Single;
			Signals.Get<PlayerForceLogoutGameSignal>().AddListener(OnPlayerForceLogoutGameSignal);
		}
		_battleType = E_Battle_Room_Type.Single;
		_singleModeLobby = mode;
	}

	public void EnterBattle(E_Battle_Room_Type type)
	{
		if (_battleType == E_Battle_Room_Type.None)
		{
			_battleType = type;
			Signals.Get<PlayerForceLogoutGameSignal>().AddListener(OnPlayerForceLogoutGameSignal);
		}
	}

	public void ExitBattle()
	{
		_battleType = E_Battle_Room_Type.None;
		_singleModeLobby = E_Battle_Mode_Lobby.None;
		Signals.Get<PlayerForceLogoutGameSignal>().RemoveListener(OnPlayerForceLogoutGameSignal);
	}

	public void OnEnterBattleSettle()
	{
		_isInBattleSettle = true;
	}

	public void OnExitBattleSettle()
	{
		_isInBattleSettle = false;
	}

	public void TryEnterBattle()
	{
		if (_battleType != E_Battle_Room_Type.None)
		{
			switch (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState())
			{
			case 2:
			case 7:
				break;
			case 3:
				break;
			case 5:
			case 6:
			case 10:
				DoEnterBattle();
				break;
			default:
				CSnapLogInstance.Warning("[ModelBattle] TryEnterBattle Other GameState Type：{0}, Return!", _battleType.ToString());
				break;
			}
		}
	}

	public void DoEnterBattle()
	{
		switch (_battleType)
		{
		case E_Battle_Room_Type.PvE:
		case E_Battle_Room_Type.PvP:
			CS_EnterBattleRoom(_roomId);
			break;
		case E_Battle_Room_Type.Single:
			CS_EnterOfflineMode((int)_singleModeLobby);
			break;
		default:
			CSnapLogInstance.Warning("[ModelBattle] No Battle Type, Return!");
			break;
		}
	}

	public void TryExitBattle()
	{
		if (_battleType != E_Battle_Room_Type.None)
		{
			switch (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState())
			{
			case 2:
			case 7:
				break;
			case 3:
				ModelFacade4Lobby.GetModel<ModelLobby>().EnterLobbyMain();
				ModelFacade4Lobby.GetModel<ModelAnnouncement>().RefreshRedDot();
				Signals.Get<ReLoginSignal>().Dispatch(arg1: true);
				break;
			case 5:
			case 6:
			case 10:
				DoExitBattle();
				break;
			default:
				CSnapLogInstance.Warning("[ModelBattle] TryExitBattle Other GameState Type：{0}, Return!", _battleType.ToString());
				break;
			}
		}
	}

	public void DoExitBattle()
	{
		Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_ExitGameLoading>();
	}

	public void CheckPing()
	{
		if (_dsaPingMgr.CanCheckPing)
		{
			CS_DsaPingServerList();
		}
	}

	private void OnPlayerForceLogoutGameSignal()
	{
		if (IsAFKKick())
		{
			_quitReason = PlayerQuitBattleReason.kQuitByClientAFKKick;
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(18156uL, 711uL, 8, OnConfirm);
		}
		else if (IsAntiAddictionKick())
		{
			_quitReason = PlayerQuitBattleReason.kQuitByPlayerSelf;
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(11532uL, 711uL, 8, OnConfirm);
		}
		else
		{
			_quitReason = PlayerQuitBattleReason.kQuitByPlayerSelf;
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowSystemMessageBox(9110uL, 711uL, 8, OnConfirm);
		}
	}

	private bool IsAFKKick()
	{
		World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world != null)
		{
			AFKComponent singletonComponent = world.GetSingletonComponent<AFKComponent>();
			if (singletonComponent != null && singletonComponent.receiveKick)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsAntiAddictionKick()
	{
		return ModelFacade4All.GetModel<ModelLogin>()?.isAntiAddictionKick ?? false;
	}

	private void OnConfirm()
	{
		ModelFacade4All.GetModel<ModelLogin>().ForceLogoutGame();
		NetManager.Instance.TcpDisconnect("PlayerForceLogoutGame");
		CommonClientEntryBase.QuitGame(_quitReason);
		if (RuntimeSetting<GameSetting>.inst.EnterLocalDS)
		{
			PlatformAPI.Restart();
		}
		else
		{
			Main.Client.MonoSingleton<GameStateMgr>.Instance.SetGameState<GameState_ExitGameLoading>();
		}
	}

	public void CS_EnterOfflineMode(int modeId)
	{
		CS_EnterOfflineMode cS_EnterOfflineMode = GenericPool<ProtoCsmsg.CS_EnterOfflineMode>.Get();
		cS_EnterOfflineMode.LobbyModeId = modeId;
		NetManager.Instance.Send(cS_EnterOfflineMode);
		GenericPool<ProtoCsmsg.CS_EnterOfflineMode>.Release(cS_EnterOfflineMode, collectionCheck: false);
	}

	public void CS_EnterBattleRoom(uint roomId)
	{
		CS_EnterBattleRoom cS_EnterBattleRoom = GenericPool<ProtoCsmsg.CS_EnterBattleRoom>.Get();
		cS_EnterBattleRoom.RoomId = roomId;
		NetManager.Instance.Send(cS_EnterBattleRoom);
		GenericPool<ProtoCsmsg.CS_EnterBattleRoom>.Release(cS_EnterBattleRoom, collectionCheck: false);
	}

	public void CS_LeaveMatchTeam()
	{
		CS_LeaveMatchTeam cS_LeaveMatchTeam = GenericPool<ProtoCsmsg.CS_LeaveMatchTeam>.Get();
		NetManager.Instance.Send(cS_LeaveMatchTeam);
		GenericPool<ProtoCsmsg.CS_LeaveMatchTeam>.Release(cS_LeaveMatchTeam, collectionCheck: false);
	}

	public void CS_LeaveBattleRoom(bool quitRoom)
	{
		CS_LeaveBattleRoom cS_LeaveBattleRoom = GenericPool<ProtoCsmsg.CS_LeaveBattleRoom>.Get();
		cS_LeaveBattleRoom.RetLobby = quitRoom;
		NetManager.Instance.Send(cS_LeaveBattleRoom);
		GenericPool<ProtoCsmsg.CS_LeaveBattleRoom>.Release(cS_LeaveBattleRoom, collectionCheck: false);
	}

	public void CS_DsaPingServerList()
	{
		CS_DsaPingServerList cS_DsaPingServerList = GenericPool<ProtoCsmsg.CS_DsaPingServerList>.Get();
		NetManager.Instance.Send(cS_DsaPingServerList);
		GenericPool<ProtoCsmsg.CS_DsaPingServerList>.Release(cS_DsaPingServerList, collectionCheck: false);
	}

	private void On_SC_AllowJoinBattle(IMessage iMsg)
	{
		_ = ((SC_AllowJoinBattle)iMsg).Reconnect;
	}

	private void On_SC_LoginBattleRoomInfo(IMessage iMsg)
	{
		SC_LoginBattleRoomInfo sC_LoginBattleRoomInfo = (SC_LoginBattleRoomInfo)iMsg;
		if (sC_LoginBattleRoomInfo.Room != null && sC_LoginBattleRoomInfo.Room.RoomId >= 0)
		{
			_isInBattleRoom = true;
			_roomId = sC_LoginBattleRoomInfo.Room.RoomId;
			TryEnterBattle();
		}
		else if (_battleType == E_Battle_Room_Type.Single)
		{
			TryEnterBattle();
		}
		else
		{
			TryExitBattle();
		}
	}

	private void On_SC_EnterOfflineMode(IMessage iMsg)
	{
		SC_EnterOfflineMode sC_EnterOfflineMode = (SC_EnterOfflineMode)iMsg;
		if (sC_EnterOfflineMode.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_EnterOfflineMode.ErrorCode);
		}
		else if (sC_EnterOfflineMode.LobbyModeId == (int)_singleModeLobby)
		{
			CSnapLogInstance.Publish("[ModelBattle] Relogin ReEnter SingleModel:{0}!", _singleModeLobby.ToString());
		}
	}

	private void On_SC_EnterBattleRoom(IMessage iMsg)
	{
		SC_EnterBattleRoom sC_EnterBattleRoom = (SC_EnterBattleRoom)iMsg;
		if (sC_EnterBattleRoom.ErrorCode != 0)
		{
			CSnapLogInstance.Error("SC_EnterBattleRoom Error:{0}", sC_EnterBattleRoom.ErrorCode.ToString());
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_EnterBattleRoom.ErrorCode);
			CS_LeaveMatchTeam();
			TryExitBattle();
			if (sC_EnterBattleRoom.ErrorCode == 217)
			{
				CS_LeaveBattleRoom(quitRoom: true);
			}
			ModelFacade4Lobby.GetModel<ModelLobby>().SetReceiveCommandSingle(canReceive: true);
			Signals.Get<CommandUpdateSignal>().Dispatch(arg1: true);
		}
	}

	private void On_SC_UpdateBattleRoom(IMessage iMsg)
	{
		if (((SC_UpdateBattleRoom)iMsg).Room.RoomState <= 0)
		{
			switch (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState())
			{
			case 2:
			case 3:
			case 6:
			case 7:
				break;
			case 5:
			case 10:
				DoExitBattle();
				break;
			default:
				CSnapLogInstance.Warning("[ModelBattle] TryExitBattle Other GameState Type：{0}, Return!", _battleType.ToString());
				break;
			}
		}
	}

	private void On_SC_UpdateMatchTeam(IMessage iMsg)
	{
		if (((SC_UpdateMatchTeam)iMsg).TeamState <= 1)
		{
			switch (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState())
			{
			case 2:
			case 3:
			case 6:
			case 7:
				break;
			case 5:
			case 10:
				DoExitBattle();
				break;
			default:
				CSnapLogInstance.Warning("[ModelBattle] TryExitBattle Other GameState Type：{0}, Return!", _battleType.ToString());
				break;
			}
		}
	}

	private void On_SC_LeaveBattleRoom(IMessage iMsg)
	{
		_ = ((SC_LeaveBattleRoom)iMsg).ErrorCode;
	}

	private void On_SC_DsaPingServerList(IMessage iMsg)
	{
		SC_DsaPingServerList sC_DsaPingServerList = (SC_DsaPingServerList)iMsg;
		if (sC_DsaPingServerList.DsaServerList != null)
		{
			_dsaPingMgr.CheckPing(sC_DsaPingServerList.DsaServerList.ToList());
		}
	}
}
