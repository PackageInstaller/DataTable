#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Main.Client;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace Model;

public class ModelBanPick : ModelBase
{
	public class TempData
	{
		public List<TempBanPickPlayerData> AllyPick = new List<TempBanPickPlayerData>();

		public List<(EBanPickPhase, long)> PhaseEndTime = new List<(EBanPickPhase, long)>();

		public int idMS;

		public int BanPickConfigId;

		public int SelfSeatIndex;

		public List<BanPickReadyEnterPlayerInfo> FinalPlayerInfoList = new List<BanPickReadyEnterPlayerInfo>();
	}

	public class TempBanPickPlayerData
	{
		public UserBaseSimpleShow PlayerInfo;

		public int RoleSelection;

		public bool Locked;

		public long AIPickTime;
	}

	public const int SelectionLockedTipsId = 2311;

	public const int TipsPickRole = 2312;

	public const int TipsWaitingTeammatePickRole = 2313;

	public const int TipsReadyEnterGame = 2314;

	public const int BtnContentLock = 2316;

	public const int BtnContentUnLock = 2317;

	public const int DesOpponentName = 2315;

	public const int DesTeammatePicking = 2318;

	public static readonly Color DefaultColor = Color.white;

	public static readonly Color SelfColor = new Color(11f / 15f, 253f / 255f, 39f / 255f);

	public const string AudioKeyCountdown = "play_ui_outside_banpick_countdown";

	public const string AudioKeyPickRoleConfirm = "play_ui_outside_banpick_lock";

	public const string AudioKeyPickRoleCancel = "play_ui_outside_banpick_unlock";

	private TempData _tempData;

	public bool IsInBattleBanPick
	{
		get
		{
			if (_tempData == null)
			{
				return false;
			}
			long serverTimeStampMs = Util.GetServerTimeStampMs();
			GetCurrentPhase(serverTimeStampMs, out var currentPhase, out var currentPhaseEndTime);
			if (currentPhase >= EBanPickPhase.ReadyEnterGame)
			{
				return currentPhaseEndTime > serverTimeStampMs;
			}
			return true;
		}
	}

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_BattleBanPickRoom), OnReceiveSC_BattleBanPickRoom);
		BindServerMessage(typeof(SC_UpdateUserBanPickInfo), OnReceiveSC_UpdateUserBanPickInfo);
		BindServerMessage(typeof(SC_ReadyToEnterGame), OnReceiveSC_ReadyToEnterGame);
		BindServerMessage(typeof(SC_PickBattleRole), OnReceiveSC_PickBattleRole);
		Signals.Get<RefreshLobbyTroopMemberSignal>().AddListener(OnRefreshTroop);
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_BattleBanPickRoom), OnReceiveSC_BattleBanPickRoom);
		UnbindServerMessage(typeof(SC_UpdateUserBanPickInfo), OnReceiveSC_UpdateUserBanPickInfo);
		UnbindServerMessage(typeof(SC_ReadyToEnterGame), OnReceiveSC_ReadyToEnterGame);
		UnbindServerMessage(typeof(SC_PickBattleRole), OnReceiveSC_PickBattleRole);
		Signals.Get<RefreshLobbyTroopMemberSignal>().RemoveListener(OnRefreshTroop);
	}

	protected override void OnReset()
	{
		_tempData = null;
		ModelChat model = ModelFacade4All.GetModel<ModelChat>();
		if (model != null)
		{
			model.IgnorWorldMsg = false;
		}
	}

	private void OnReceiveSC_BattleBanPickRoom(IMessage msg)
	{
		SC_BattleBanPickRoom sC_BattleBanPickRoom = msg as SC_BattleBanPickRoom;
		_tempData = new TempData();
		CSnap.Math.Random random = default;
		BanPickConfig banPickConfig = PbConfigManager.GetTables().TbBanPickConfig.Get(sC_BattleBanPickRoom.BanPickId);
		int num = banPickConfig.PrepareTime - banPickConfig.AiPickRoleDelayTimeMin;
		int num2 = banPickConfig.PrepareTime - banPickConfig.AiPickRoleDelayTimeMax;
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		int selfSeatIndex = 0;
		uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
		foreach (UserBpBattleShowInfo item in sC_BattleBanPickRoom.BpBattleInfo)
		{
			TempBanPickPlayerData tempBanPickPlayerData = new TempBanPickPlayerData
			{
				PlayerInfo = item.UserBaseSimpleShow,
				RoleSelection = item.PickRoleId,
				Locked = (item.PickRoleId != 0)
			};
			_tempData.AllyPick.Add(tempBanPickPlayerData);
			if (item.UserBaseSimpleShow.UserId == roleId)
			{
				selfSeatIndex = item.Index;
				tempBanPickPlayerData.RoleSelection = FindDefaultRoleId();
			}
			if (item.IsAi)
			{
				uint seed = item.UserBaseSimpleShow.UserId << item.Index;
				random.InitState(seed);
				float x = random.NextFloat(num, num2) * 1000f;
				tempBanPickPlayerData.Locked = (tempBanPickPlayerData.AIPickTime = sC_BattleBanPickRoom.BanPickEndTime - (int)math.floor(x)) < serverTimeStampMs;
			}
		}
		_tempData.SelfSeatIndex = selfSeatIndex;
		_tempData.idMS = sC_BattleBanPickRoom.MapId;
		_tempData.BanPickConfigId = sC_BattleBanPickRoom.BanPickId;
		_tempData.PhaseEndTime.Add((EBanPickPhase.MapDisplay, sC_BattleBanPickRoom.BanPickEndTime - banPickConfig.BanTime * 1000 - banPickConfig.PrepareTime * 1000));
		_tempData.PhaseEndTime.Add((EBanPickPhase.BanRole, sC_BattleBanPickRoom.BanPickEndTime - banPickConfig.PrepareTime * 1000));
		_tempData.PhaseEndTime.Add((EBanPickPhase.PickRole, sC_BattleBanPickRoom.BanPickEndTime));
		_tempData.PhaseEndTime.Add((EBanPickPhase.ReadyEnterGame, sC_BattleBanPickRoom.BanPickEndTime + banPickConfig.LockTime * 1000));
		EnterBanPickWindow();
	}

	private void OnReceiveSC_UpdateUserBanPickInfo(IMessage iMsg)
	{
		SC_UpdateUserBanPickInfo sC_UpdateUserBanPickInfo = iMsg as SC_UpdateUserBanPickInfo;
		TempBanPickPlayerData tempBanPickPlayerData = _tempData.AllyPick.get_Item(sC_UpdateUserBanPickInfo.Index);
		tempBanPickPlayerData.RoleSelection = sC_UpdateUserBanPickInfo.PickRoleId;
		tempBanPickPlayerData.Locked = sC_UpdateUserBanPickInfo.PickRoleId != 0;
		if (tempBanPickPlayerData.Locked)
		{
			Signals.Get<BanPickOnAllyPickRoleConfirmedSignal>().Dispatch(tempBanPickPlayerData.PlayerInfo.UserId);
		}
		else
		{
			Signals.Get<BanPickOnAllyPickRoleCanceledSignal>().Dispatch(tempBanPickPlayerData.PlayerInfo.UserId);
		}
	}

	public void AIFakeUpdateUserBanPickInfo(long currentTimeStamp)
	{
		if (_tempData == null || _tempData.AllyPick == null)
		{
			return;
		}
		foreach (TempBanPickPlayerData item in _tempData.AllyPick)
		{
			if (!item.Locked && item.AIPickTime != 0L && currentTimeStamp >= item.AIPickTime)
			{
				item.Locked = true;
				Signals.Get<BanPickOnAllyPickRoleConfirmedSignal>().Dispatch(item.PlayerInfo.UserId);
			}
		}
	}

	private void OnReceiveSC_ReadyToEnterGame(IMessage iMsg)
	{
		if (_tempData == null)
		{
			_tempData = new TempData();
		}
		SC_ReadyToEnterGame sC_ReadyToEnterGame = iMsg as SC_ReadyToEnterGame;
		RepeatedField<UserReadyEnterBattleInfo> teammateTroop = sC_ReadyToEnterGame.TeammateTroop;
		int num = 0;
		uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
		foreach (UserReadyEnterBattleInfo item2 in teammateTroop)
		{
			_tempData.FinalPlayerInfoList.Add(new BanPickReadyEnterPlayerInfo(item2.UserTroopShowBase.RolesShowBase.get_Item(0), item2.UserBaseSimpleShow));
			if (item2.UserBaseSimpleShow.UserId == roleId)
			{
				num = _tempData.FinalPlayerInfoList.Count - 1;
			}
		}
		if (num != 0)
		{
			BanPickReadyEnterPlayerInfo item = _tempData.FinalPlayerInfoList.get_Item(num);
			_tempData.FinalPlayerInfoList.RemoveAt(num);
			_tempData.FinalPlayerInfoList.Insert(0, item);
		}
		(EBanPickPhase, long) tuple = (EBanPickPhase.ReadyEnterGame, sC_ReadyToEnterGame.EnterGameTime);
		if (_tempData.PhaseEndTime.Count == 0)
		{
			_tempData.PhaseEndTime.Add(tuple);
		}
		for (int num2 = _tempData.PhaseEndTime.Count - 1; num2 >= 0; num2--)
		{
			if (_tempData.PhaseEndTime.get_Item(num2).Item1 == EBanPickPhase.ReadyEnterGame)
			{
				_tempData.PhaseEndTime.set_Item(num2, tuple);
				break;
			}
		}
		EnterBanPickWindow();
	}

	private void OnReceiveSC_PickBattleRole(IMessage iMsg)
	{
		SC_PickBattleRole sC_PickBattleRole = iMsg as SC_PickBattleRole;
		if (sC_PickBattleRole.ErrorCode != 0)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_PickBattleRole.ErrorCode);
			return;
		}
		uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
		TempBanPickPlayerData tempBanPickPlayerData = _tempData.AllyPick.get_Item(_tempData.SelfSeatIndex);
		tempBanPickPlayerData.RoleSelection = ((sC_PickBattleRole.PickRoleId == 0) ? FindDefaultRoleId() : sC_PickBattleRole.PickRoleId);
		tempBanPickPlayerData.Locked = sC_PickBattleRole.PickRoleId != 0;
		if (tempBanPickPlayerData.Locked)
		{
			Signals.Get<BanPickOnAllyPickRoleConfirmedSignal>().Dispatch(roleId);
		}
		else
		{
			Signals.Get<BanPickOnAllyPickRoleCanceledSignal>().Dispatch(roleId);
		}
	}

	public void InterruptBanPick()
	{
		Reset();
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("BanPickMainWindowController");
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeCloseScreen("BanPickMapDisplayPanelController");
	}

	private void OnRefreshTroop()
	{
		if (IsInBattleBanPick)
		{
			int roleSelection = FindDefaultRoleId();
			_tempData.AllyPick.get_Item(_tempData.SelfSeatIndex).RoleSelection = roleSelection;
			uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
			Signals.Get<BanPickOnAllyRoleSelectionChangedSignal>().Dispatch(roleId);
		}
	}

	public void TestInitBanPickData(bool readyEnterGame = false, int playerCount = 5, int banPickConfigId = 9999)
	{
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		int item = FindDefaultRoleId();
		(int, bool, UserBaseSimpleShow)[] array = new (int, bool, UserBaseSimpleShow)[5]
		{
			(2001005001, true, new UserBaseSimpleShow
			{
				UserId = 100001u,
				UserName = "testAI1"
			}),
			(2001004001, true, new UserBaseSimpleShow
			{
				UserId = 100002u,
				UserName = "testAI2"
			}),
			(2001003001, true, new UserBaseSimpleShow
			{
				UserId = 100003u,
				UserName = "testAI3"
			}),
			(2001002001, true, new UserBaseSimpleShow
			{
				UserId = 100004u,
				UserName = "testAI4"
			}),
			(2001008001, true, new UserBaseSimpleShow
			{
				UserId = 100005u,
				UserName = "testAI5"
			})
		};
		(int, bool, UserBaseSimpleShow) tuple = (item, false, new UserBaseSimpleShow
		{
			UserId = model.RoleId,
			UserName = model.RoleName
		});
		Array.Resize(ref array, playerCount);
		int num = UnityEngine.Random.Range(0, playerCount);
		array[num] = tuple;
		int mapId = 50024001;
		BanPickConfig banPickConfig = PbConfigManager.GetTables().TbBanPickConfig.Get(banPickConfigId);
		long num2 = Util.GetServerTimeStampMs();
		if (!readyEnterGame)
		{
			num2 = num2 + banPickConfig.PrepareTime * 1000 + banPickConfig.BanTime * 1000 + banPickConfig.DisplayTime * 1000;
		}
		long enterGameTime = num2 + banPickConfig.LockTime * 1000;
		int num3 = 0;
		RepeatedField<UserBpBattleShowInfo> repeatedField = new RepeatedField<UserBpBattleShowInfo>();
		(int, bool, UserBaseSimpleShow)[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(int, bool, UserBaseSimpleShow) tuple2 = array2[i];
			UserBpBattleShowInfo userBpBattleShowInfo = new UserBpBattleShowInfo
			{
				Index = num3,
				UserBaseSimpleShow = tuple2.Item3,
				IsAi = tuple2.Item2
			};
			(userBpBattleShowInfo.PickRoleId, _, _) = tuple2;
			repeatedField.Add(userBpBattleShowInfo);
			num3++;
		}
		ModelFacade4All.GetModel<ModelSkin>();
		SC_BattleBanPickRoom sC_BattleBanPickRoom = new SC_BattleBanPickRoom
		{
			MapId = mapId,
			BanPickId = banPickConfigId,
			BanPickEndTime = num2
		};
		sC_BattleBanPickRoom.BpBattleInfo.AddRange(repeatedField);
		OnReceiveSC_BattleBanPickRoom(sC_BattleBanPickRoom);
		SC_ReadyToEnterGame sC_ReadyToEnterGame = new SC_ReadyToEnterGame
		{
			EnterGameTime = enterGameTime
		};
		if (_tempData == null)
		{
			_tempData = new TempData();
		}
		_ = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
		array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			(int, bool, UserBaseSimpleShow) tuple4 = array2[i];
			UserTroopRoleShowInfoBase troopInfo = new UserTroopRoleShowInfoBase
			{
				CfgId = tuple4.Item1,
				RoleSkin = new ProtoObject.RoleSkinShow
				{
					Id = ModelFacade4All.GetModel<ModelRole>().GetDefaultRoleSkin(tuple4.Item1)
				},
				WeaponSkin = new WeaponSkinShow
				{
					Id = ModelFacade4All.GetModel<ModelRole>().GetDefaultWeaponSkin(tuple4.Item1)
				}
			};
			_tempData.FinalPlayerInfoList.Add(new BanPickReadyEnterPlayerInfo(troopInfo, tuple4.Item3));
		}
		if (num != 0)
		{
			BanPickReadyEnterPlayerInfo item2 = _tempData.FinalPlayerInfoList.get_Item(num);
			_tempData.FinalPlayerInfoList.RemoveAt(num);
			_tempData.FinalPlayerInfoList.Insert(0, item2);
		}
		(EBanPickPhase, long) tuple5 = (EBanPickPhase.ReadyEnterGame, sC_ReadyToEnterGame.EnterGameTime);
		if (_tempData.PhaseEndTime.Count == 0)
		{
			_tempData.PhaseEndTime.Add(tuple5);
		}
		for (int num4 = _tempData.PhaseEndTime.Count - 1; num4 >= 0; num4--)
		{
			if (_tempData.PhaseEndTime.get_Item(num4).Item1 == EBanPickPhase.ReadyEnterGame)
			{
				_tempData.PhaseEndTime.set_Item(num4, tuple5);
				break;
			}
		}
		EnterBanPickWindow();
	}

	private int FindDefaultRoleId()
	{
		ModelTroop model = ModelFacade4All.GetModel<ModelTroop>();
		TroopUserData troop = model.GetTroop(model.CurTroopOutIndex);
		int i = 0;
		for (int num = troop.aryTroopInfo.Length; i < num; i++)
		{
			TroopMemberInfo troopMemberInfo = troop.aryTroopInfo[i];
			if (troopMemberInfo.id != 0)
			{
				return troopMemberInfo.id;
			}
		}
		return 0;
	}

	public int GetOpponentPlayerAmount()
	{
		return _tempData.AllyPick.Count;
	}

	public int GetAllyPlayerAmount()
	{
		return _tempData.AllyPick.Count;
	}

	public int GetFinalPlayerCount()
	{
		return _tempData.FinalPlayerInfoList.Count;
	}

	public BanPickReadyEnterPlayerInfo GetFinalPlayerInfo(int index)
	{
		return _tempData.FinalPlayerInfoList.get_Item(index);
	}

	public TempBanPickPlayerData GetAllyPlayerData(int index)
	{
		return _tempData.AllyPick.get_Item(index);
	}

	public void ReqSelectRole(int itemId)
	{
		GetSelfRoleSelection(out var roleId, out var _);
		if (roleId != itemId)
		{
			if (!GetRoleAvailable(itemId, out var _))
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.ShowMessageTips(2311uL);
			}
			else
			{
				ModelFacade4All.GetModel<ModelTroop>().On_CS_ReplaceTroop(0, 0, itemId);
			}
		}
	}

	public void ReqConfirmPickRole()
	{
		CS_PickBattleRole cS_PickBattleRole = GenericPool<CS_PickBattleRole>.Get();
		cS_PickBattleRole.PickRoleId = _tempData.AllyPick.get_Item(_tempData.SelfSeatIndex).RoleSelection;
		NetManager.Instance.Send(cS_PickBattleRole);
		GenericPool<CS_PickBattleRole>.Release(cS_PickBattleRole);
	}

	public void ReqCancelPickRole()
	{
		CS_PickBattleRole cS_PickBattleRole = GenericPool<CS_PickBattleRole>.Get();
		cS_PickBattleRole.PickRoleId = 0;
		NetManager.Instance.Send(cS_PickBattleRole);
		GenericPool<CS_PickBattleRole>.Release(cS_PickBattleRole);
	}

	public void EnterBanPickWindow()
	{
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3 || ModelFacade4All.GetModel<ModelBattle>().IsInBattle)
		{
			return;
		}
		if (_tempData == null)
		{
			Log.Error("[EnterBanPickWindow] data is null");
			return;
		}
		CSnap.Core.MonoSingleton<UIViewManager>.Instance.CloseExcept(new string[1] { "SystemMessageBoxPanelController" }, animate: false, clearCache: true);
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		GetCurrentPhase(serverTimeStampMs, out var currentPhase, out var _);
		if (currentPhase > EBanPickPhase.MapDisplay)
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("BanPickMainWindowController");
		}
		else
		{
			CSnap.Core.MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("BanPickMapDisplayPanelController");
		}
		Signals.Get<RefreshLastChatMsg>().Dispatch();
		ModelChat model = ModelFacade4All.GetModel<ModelChat>();
		if (model != null)
		{
			model.IgnorWorldMsg = true;
		}
	}

	public int GetRolePickAmount(int itemId)
	{
		int num = 0;
		foreach (TempBanPickPlayerData item in _tempData.AllyPick)
		{
			if (item.RoleSelection == itemId && item.Locked)
			{
				num++;
			}
		}
		return num;
	}

	public void GetSelfRoleSelection(out int roleId, out bool locked)
	{
		TempBanPickPlayerData tempBanPickPlayerData = _tempData.AllyPick.get_Item(_tempData.SelfSeatIndex);
		roleId = tempBanPickPlayerData.RoleSelection;
		locked = tempBanPickPlayerData.Locked;
	}

	public int FindPlayerIndex(uint uid)
	{
		for (int i = 0; i < _tempData.AllyPick.Count; i++)
		{
			if (_tempData.AllyPick.get_Item(i).PlayerInfo.UserId == uid)
			{
				return i;
			}
		}
		return -1;
	}

	public bool GetRoleAvailable(int itemId, out bool isInTrial)
	{
		if (ModelFacade4All.GetModel<ModelRole>().TryGetRole(itemId, out var role))
		{
			isInTrial = role.IsInTrial();
			return true;
		}
		isInTrial = false;
		return false;
	}

	public bool GetRoleSkinAvailable(int itemId, out bool isInTrial)
	{
		RoleSkinData roleSkinData = ModelFacade4All.GetModel<ModelSkin>().GetRoleSkinData(itemId);
		if (roleSkinData != null && roleSkinData.IsAvailable())
		{
			isInTrial = roleSkinData.IsInTrial();
			return true;
		}
		isInTrial = false;
		return false;
	}

	public bool GetWeaponSkinAvailable(int itemId, out bool isInTrial)
	{
		WeaponSkinData weaponSkin = ModelFacade4All.GetModel<ModelSkin>().GetWeaponSkin(itemId);
		if (weaponSkin != null && weaponSkin.IsAvailable())
		{
			isInTrial = weaponSkin.IsInTrial();
			return true;
		}
		isInTrial = false;
		return false;
	}

	public void GetCurrentPhase(long currentTimeStamp, out EBanPickPhase currentPhase, out long currentPhaseEndTime)
	{
		currentPhase = EBanPickPhase.None;
		currentPhaseEndTime = 0L;
		if (_tempData == null)
		{
			return;
		}
		for (int i = 0; i < _tempData.PhaseEndTime.Count; i++)
		{
			currentPhase = _tempData.PhaseEndTime.get_Item(i).Item1;
			currentPhaseEndTime = _tempData.PhaseEndTime.get_Item(i).Item2;
			if (currentPhaseEndTime > currentTimeStamp)
			{
				break;
			}
		}
	}

	public int GetGameModeSceneId()
	{
		return _tempData.idMS;
	}

	public int GetBanPickConfigId()
	{
		return _tempData.BanPickConfigId;
	}

	public bool GetIsPVE()
	{
		E_Battle_Room_Type e_Battle_Room_Type = E_Battle_Room_Type.None;
		if (_tempData != null && _tempData.idMS != 0)
		{
			int modeIdByIdMS = LevelUtils.GetModeIdByIdMS(_tempData.idMS);
			ModeSceneConfig modeSceneConfig = PbConfigManager.GetTables().TbModeSceneConfig.Get(modeIdByIdMS);
			if (modeSceneConfig != null)
			{
				e_Battle_Room_Type = (E_Battle_Room_Type)modeSceneConfig.CombatType;
			}
		}
		if (e_Battle_Room_Type == E_Battle_Room_Type.None)
		{
			ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
			if (model != null)
			{
				int num = (model.IsInRoom() ? model.GetCurRoomData().lobbyModeId : model.GetBattleTeam().lobbyModeId);
				if (num != 0)
				{
					GameModeLobby gameModeLobby = PbConfigManager.GetTables().TbGameModeLobby.Get(num);
					if (gameModeLobby != null)
					{
						e_Battle_Room_Type = (E_Battle_Room_Type)gameModeLobby.CombatType;
					}
				}
			}
		}
		return e_Battle_Room_Type == E_Battle_Room_Type.PvE;
	}
}
