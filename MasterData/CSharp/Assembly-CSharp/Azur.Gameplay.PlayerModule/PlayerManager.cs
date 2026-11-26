using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Log;
using Azur.Gameplay.World.Proxy;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ErrCode;
using Protocal.ProtoID;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using XLua;

namespace Azur.Gameplay.PlayerModule;

public class PlayerManager : BasePlay<EPlayerEvent>
{
	private PlayerDataCenter m_PlayerDataCenter = new PlayerDataCenter();

	public readonly Dictionary<long, PlayerUnit> otherPlayerUnits = new Dictionary<long, PlayerUnit>();

	private ControllerBox m_ControllerBox;

	private MultiPlayerCityComp m_MultiCityComp = new MultiPlayerCityComp();

	private AzurPlayCommonDegradeItem m_degradeItem;

	private readonly Dictionary<uint, uint> m_CampaignPingMap = new Dictionary<uint, uint>();

	private bool m_EnableActivityNameHud;

	public uint myPlayerId => m_PlayerDataCenter.myPlayerId;

	public ulong myDisplayPlayerId => m_PlayerDataCenter.myDisplayPlayerId;

	public MyPlayerData myPlayerData => m_PlayerDataCenter.myPlayerData;

	public PlayerDataCenter playerDataCenter => m_PlayerDataCenter;

	public MyPlayerUnit myPlayerUnit { get; private set; }

	public PlayerUnitAdapter myPlayerUnitAdapter => m_ControllerBox.GetBaseController<PlayerAdapterController>().adapter;

	public bool IsActivityNameHudEnabled => m_EnableActivityNameHud;

	public OtherPlayerData GetOtherPlayerData(uint playerId)
	{
		return m_PlayerDataCenter.GetOtherPlayerData(playerId);
	}

	public AzurPlayerData GetPlayerData(uint playerId)
	{
		return m_PlayerDataCenter.GetPlayerData(playerId);
	}

	public ulong EncodePlayerId(uint playerId)
	{
		return PlayerHelper.EncodePlayerId(myPlayerData.globalZoneId, playerId);
	}

	public uint DecodeDisplayPlayerId(ulong displayPlayerId)
	{
		return PlayerHelper.DecodeDisplayPlayerId(myPlayerData.globalZoneId, displayPlayerId);
	}

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		base.OnCreate();
		CreateController();
		ClearCampaignPing();
		m_MultiCityComp.Init(this, m_PlayerDataCenter);
		RegisterActivityNameHudEvents();
		RegisterFriendRemarkHudEvents();
	}

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		ClearCampaignPing();
		SetActivityNameHudEnabled(enable: false);
		UnregisterActivityNameHudEvents();
		UnregisterFriendRemarkHudEvents();
		DisposeMyPlayer();
		playerDataCenter.OnDispose();
		m_ControllerBox.OnDestroy();
		base.OnDispose();
		m_MultiCityComp.Dispose();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime))
		{
			base.OnUpdate(deltaTime);
			m_MultiCityComp.Update(deltaTime);
			myPlayerUnit?.Update(deltaTime);
		}
	}

	public void CreateMyPlayer()
	{
		if (myPlayerUnit == null)
		{
			myPlayerUnit = new MyPlayerUnit();
			MyPlayerData myPlayerData = playerDataCenter.CreateMyPlayer();
			myPlayerUnit.Create(VarList.Get() < myPlayerData);
		}
	}

	private void DisposeMyPlayer()
	{
		Dispatch(EPlayerEvent.EPlayerUnitDispose, VarList.Get() < myPlayerId);
		WorldAdapter.PlayerUnitLua(isCreate: false);
		myPlayerUnit?.Dispose();
		myPlayerUnit = null;
	}

	private void CreateController()
	{
		m_ControllerBox = new ControllerBox();
		m_PlayerDataCenter = new PlayerDataCenter();
		m_PlayerDataCenter.OnCreate();
		m_ControllerBox.OnCreate(m_PlayerDataCenter);
		m_ControllerBox.OnInit();
	}

	public bool TriggerEvent(long playerId, EPlayerInternalEvent prop, VarList value = null)
	{
		PlayerUnit playerUnit = GetPlayerUnit(playerId);
		if (playerUnit == null)
		{
			return false;
		}
		playerUnit.TriggerEvent(prop, value);
		return true;
	}

	public void SyncMapViewOtherPlayerInfo(MapViewOtherPlayerInfo info)
	{
		m_ControllerBox.GetBaseController<MultiPlayerService>().SyncMapViewOtherPlayerInfo(info);
	}

	public void RefreshOtherPlayerLod()
	{
		int count = otherPlayerUnits.Count;
		AzurCharacterLodSettings lodSetting = AvatarLodUtility.LodSetting;
		int num = 0;
		if (count >= (int)lodSetting.PlayerCountForLod2)
		{
			num += 2;
		}
		else if (count >= (int)lodSetting.PlayerCountForLod1)
		{
			num++;
		}
		AvatarLodUtility.RefreshOtherPlayerOffset(num);
	}

	public void SyncMyPlayerMoveOnEnterScene(WorldMapNotify notifyData)
	{
		AzurWorld.positionMgr.SyncMyPlayerMoveOnEnterScene(notifyData);
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("PlayerManager.OnUpdate", Macro.EWorldDegradeSlot.PlayerManager);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}

	public void SyncCampaignPing(CampaignPingSync sync)
	{
		if (sync == null)
		{
			return;
		}
		m_CampaignPingMap.Clear();
		if (sync.pings != null)
		{
			foreach (CampaignPlayerPing ping in sync.pings)
			{
				if (ping != null && ping.playerId != 0)
				{
					m_CampaignPingMap.set_Item(ping.playerId, ping.ping);
				}
			}
		}
		Dispatch(EPlayerEvent.ECampaignPingSync);
	}

	public uint GetCampaignPing(uint playerId)
	{
		if (!m_CampaignPingMap.TryGetValue(playerId, out var value))
		{
			return 0u;
		}
		return value;
	}

	public bool TryGetCampaignPing(uint playerId, out uint ping)
	{
		return m_CampaignPingMap.TryGetValue(playerId, out ping);
	}

	public void ClearCampaignPing()
	{
		m_CampaignPingMap.Clear();
	}

	private void RegisterFriendRemarkHudEvents()
	{
		EventAdapter<EFriendStoreEvent>.instance.Listen(EFriendStoreEvent.RefreshFriendIDList, OnFriendInfoRefreshForRemarkHud);
	}

	private void UnregisterFriendRemarkHudEvents()
	{
		EventAdapter<EFriendStoreEvent>.instance.Cancel(EFriendStoreEvent.RefreshFriendIDList, OnFriendInfoRefreshForRemarkHud);
	}

	private void OnFriendInfoRefreshForRemarkHud(EFriendStoreEvent id, VarList var)
	{
		RefreshFriendRemarkHudForAllOtherPlayers();
	}

	private void RefreshFriendRemarkHudForAllOtherPlayers()
	{
		if (!AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity() || otherPlayerUnits == null || otherPlayerUnits.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<long, PlayerUnit> otherPlayerUnit in otherPlayerUnits)
		{
			otherPlayerUnit.Value.GetComponent<OtherPlayerFormationComponent>()?.RefreshFriendRemarkHud();
		}
	}

	public void SetActivityNameHudEnabled(bool enable)
	{
		if (m_EnableActivityNameHud != enable)
		{
			m_EnableActivityNameHud = enable;
			RefreshActivityNameHudForSelf();
			RefreshActivityNameHudForAllOtherPlayers();
		}
	}

	private void RegisterActivityNameHudEvents()
	{
		RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSetForActivityNameHud);
		RegisterEvent(EPlayerEvent.EOnOtherPlayerReady, OnOtherPlayerReadyForActivityNameHud);
	}

	private void UnregisterActivityNameHudEvents()
	{
		UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSetForActivityNameHud);
		UnregisterEvent(EPlayerEvent.EOnOtherPlayerReady, OnOtherPlayerReadyForActivityNameHud);
	}

	private void OnMainControlSetForActivityNameHud(EPlayerEvent id, VarList args)
	{
		if (m_EnableActivityNameHud)
		{
			RefreshActivityNameHudForSelf();
		}
	}

	private void OnOtherPlayerReadyForActivityNameHud(EPlayerEvent id, VarList args)
	{
		if (m_EnableActivityNameHud && args != null)
		{
			uint num = args.GetUint(0);
			if (num != 0)
			{
				RefreshActivityNameHudForOtherPlayer(num);
			}
		}
	}

	private void RefreshActivityNameHudForSelf()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity != null && controllingHeroEntity.IsValid())
		{
			if (!m_EnableActivityNameHud)
			{
				CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
				commonArgs.SetValue("hudType", WorldHudDefine.EWorldHudType.NameBar);
				commonArgs.SetValue("show", value: false);
				controllingHeroEntity.GetEntity<HeroEntity>()?.Transmit(ETransmitType.ShowHud, commonArgs);
				commonArgs.Free();
			}
			else
			{
				string playerName = myPlayerData?.baseInfoData?.playerName;
				(myPlayerUnit?.GetComponent<FormationComponent>())?.TransmitNameHud(controllingHeroEntity, playerName, enableActivityHud: true);
			}
		}
	}

	private void RefreshActivityNameHudForAllOtherPlayers()
	{
		if (otherPlayerUnits == null || otherPlayerUnits.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<long, PlayerUnit> otherPlayerUnit in otherPlayerUnits)
		{
			RefreshActivityNameHudForOtherPlayer((uint)otherPlayerUnit.Key);
		}
	}

	private void RefreshActivityNameHudForOtherPlayer(uint playerId)
	{
		OtherPlayerData otherPlayerData = GetOtherPlayerData(playerId);
		EntityHandle entityHandle = otherPlayerData?.mainControlFormationHero?.GetHeroEntity();
		if (entityHandle != null && entityHandle.IsValid())
		{
			(GetPlayerUnit(playerId)?.GetComponent<OtherPlayerFormationComponent>())?.TransmitNameHud(entityHandle, otherPlayerData.playerName, m_EnableActivityNameHud);
		}
	}

	public void ReqChangePlayerStatus(WorldMapPlayerStatusType state, ulong arg, OnNetMsgCallback callback, bool doRecord = true)
	{
		CSChangePlayerStatus cSChangePlayerStatus = ProtoFactory.Get<CSChangePlayerStatus>();
		cSChangePlayerStatus.status = (uint)state;
		cSChangePlayerStatus.arg = arg;
		cSChangePlayerStatus.doRecord = doRecord;
		AzurWorld.service.net.SendMessage(CSProtoIDType.CSProtoWorldMapPlayerStatus, cSChangePlayerStatus, callback);
	}

	public void ReqChangePlayerExtraStatus(WorldMapPlayerStatusType state, ulong arg, OnNetMsgCallback callback)
	{
		CSChangePlayerStatus cSChangePlayerStatus = ProtoFactory.Get<CSChangePlayerStatus>();
		cSChangePlayerStatus.status = (uint)state;
		cSChangePlayerStatus.arg = arg;
		NetManager.SendMessage(CSProtoIDType.CSProtoWorldMapExtraStatus, cSChangePlayerStatus, callback);
	}

	public void ReqWorldMapPlayerMountStatus(int state, Action<int, object> callback)
	{
		ProtoFactory.Get<CSUint32>().u32 = (uint)state;
	}

	public void ReqWorldMapPlayerMountStatus(int state, OnNetMsgCallback callback = null)
	{
		ProtoFactory.Get<CSUint32>().u32 = (uint)state;
	}

	public void ReqChangePlayerName(string name, OnNetMsgCallback callback)
	{
		CSChangeName cSChangeName = ProtoFactory.Get<CSChangeName>();
		cSChangeName.name = Encoding.UTF8.GetBytes(name);
		NetManager.SendMessage(CSProtoIDType.CSProtoChangeName, cSChangeName, (int errorCode, object rspData) =>
		{
			switch ((ErrCodeType)errorCode)
			{
			case ErrCodeType.ErrCodeSucc:
				myPlayerData.baseInfoData.playerName = name;
				WorldAdapter.ShowFlyMsg("notice_playercard_changename_success", isWordsKey: true);
				if (callback != null)
				{
					callback(errorCode, rspData);
				}
				Dispatch(EPlayerEvent.ERefreshPlayerBaseDataEvent);
				break;
			case ErrCodeType.ErrCodeInvalidNick:
				WorldAdapter.ShowFlyMsg("notice_idcard_4", isWordsKey: true);
				break;
			}
		});
	}

	public void ReqChangePlayerSign(string sign, OnNetMsgCallback callback)
	{
		CSChangeSign cSChangeSign = ProtoFactory.Get<CSChangeSign>();
		cSChangeSign.sign = Encoding.UTF8.GetBytes(sign);
		NetManager.SendMessage(CSProtoIDType.CSProtoChangeSign, cSChangeSign, (int errorCode, object rspData) =>
		{
			switch ((ErrCodeType)errorCode)
			{
			case ErrCodeType.ErrCodeSucc:
				myPlayerData.baseInfoData.playerSign = sign;
				WorldAdapter.ShowFlyMsg("notice_playercard_changesignature_success", isWordsKey: true);
				Dispatch(EPlayerEvent.ERefreshPlayerBaseDataEvent);
				if (callback != null)
				{
					callback(errorCode, rspData);
				}
				break;
			case ErrCodeType.ErrCodeInvalidNick:
				WorldAdapter.ShowFlyMsg("notice_idcard_4", isWordsKey: true);
				break;
			}
		});
	}

	public void ReqChangeDisplayHero(LuaTable heroList, OnNetMsgCallback callback)
	{
		CSChangeShowHero data = ProtoFactory.Get<CSChangeShowHero>();
		heroList.ForEach((uint index, ulong heroGuid) =>
		{
			ShowHeroInfo showHeroInfo = ProtoFactory.Get<ShowHeroInfo>();
			showHeroInfo.pos = index;
			showHeroInfo.heroId = heroGuid;
			data.heroes.Add(showHeroInfo);
		});
		NetManager.SendMessage(CSProtoIDType.CSProtoChangeShowHero, data, (int errorCode, object rspData) =>
		{
		});
	}

	public bool ReqStartKiBoTransform(uint configId, bool useServerHpLogic = false)
	{
		CSTransformStart cSTransformStart = ProtoFactory.Get<CSTransformStart>();
		cSTransformStart.tranId = configId;
		if (AzurWorld.playerMgr.myPlayerData.mapData.GetPlayerInMountStatus())
		{
			AzurWorld.mountMgr.ReqLeaveMount(isForce: true);
			myPlayerUnitAdapter.SwitchOutMountMainControl(null, isForce: true);
		}
		if (myPlayerData.IsFormationAce())
		{
			return false;
		}
		myPlayerData.kiBoTransformData.useServerHpLogic = useServerHpLogic;
		NetManager.SendMessage(CSProtoIDType.CSProtoTransformStart, cSTransformStart);
		return true;
	}

	public void ReqEndKiBoTransform()
	{
		CSTransformEnd data = ProtoFactory.Get<CSTransformEnd>();
		myPlayerData.kiBoTransformData.useServerHpLogic = false;
		NetManager.SendMessage(CSProtoIDType.CSProtoTransformEnd, data);
	}

	public void OnPlayerSwitchHeroFinish(ulong uuid)
	{
		EntityHandle heroByUUID = EntityManager.GetHeroByUUID(uuid);
		if (heroByUUID != null && heroByUUID.IsValid() && heroByUUID.GetEntity<HeroEntity>().data.playerNetworkState == EPlayerNetworkState.LocalControlled)
		{
			SwitchGroupControlEnd switchGroupControlEnd = ProtoFactory.Get<SwitchGroupControlEnd>();
			switchGroupControlEnd.uuid = uuid;
			NetManager.SendMessage(CSProtoIDType.CSProtoSwitchGroupControlEnd, switchGroupControlEnd);
		}
	}

	public void OnPlayerSwitchPetFinish(ulong uuid, bool isEnter)
	{
		EntityHandle petByUUID = EntityManager.GetPetByUUID(uuid);
		if (petByUUID != null && petByUUID.IsValid() && petByUUID.GetEntity<AliveEntity>().data.playerNetworkState == EPlayerNetworkState.LocalControlled)
		{
			SwitchPetAction switchPetAction = ProtoFactory.Get<SwitchPetAction>();
			switchPetAction.uuid = uuid;
			switchPetAction.type = (isEnter ? 1 : 0);
			NetManager.SendMessage(CSProtoIDType.CSProtoSwitchPetAction, switchPetAction);
		}
	}

	public void ReqBuyStamina(OnNetMsgCallback callback)
	{
		ProtoNullRsp data = ProtoFactory.Get<ProtoNullRsp>();
		NetManager.SendMessage(CSProtoIDType.CSProtoBuyStamina, data, (int errorCode, object rspData) =>
		{
			if (errorCode == 0 && callback != null)
			{
				callback(errorCode, rspData);
			}
		});
	}

	public void ReqSyncStamina(OnNetMsgCallback callback)
	{
		ProtoNullRsp data = ProtoFactory.Get<ProtoNullRsp>();
		NetManager.SendMessage(CSProtoIDType.CSProtoStaminaSync, data, (int errorCode, object rspData) =>
		{
			if (errorCode == 0 && callback != null)
			{
				callback(errorCode, rspData);
			}
		});
	}

	public void RemovePlayerAdapter()
	{
		m_ControllerBox.GetBaseController<PlayerAdapterController>().RemovePlayerAdapter();
	}

	public void CreatePlayerAdapter(EWorldType worldType)
	{
		m_ControllerBox.GetBaseController<PlayerAdapterController>().CreatePlayerAdapter(worldType);
	}

	public void CreatePlayerAdapter(ESimulateType simulate)
	{
		m_ControllerBox.GetBaseController<PlayerAdapterController>().CreatePlayerAdapter(simulate);
	}

	public void PlayerAppear(uint playerId, OtherPlayerData data, bool hasAppearData = true)
	{
		playerDataCenter.presentPlayerIds.Add(playerId);
		if (!m_MultiCityComp.OnPlayerAppear(playerId, data, hasAppearData))
		{
			TryCreateOtherPlayerUnit(playerId);
		}
	}

	public void OnObjAppearReqError()
	{
		m_MultiCityComp.OnObjAppearReqError();
	}

	public void PlayerDisappear(uint playerId)
	{
		playerDataCenter.presentPlayerIds.Remove(playerId);
		if (!m_MultiCityComp.OnPlayerDisappear(playerId))
		{
			DisposeOtherPlayerUnit(playerId);
			GetOtherPlayerData(playerId)?.ResetUnitData();
		}
	}

	public void OnMultiPlayerVisibleCountChange()
	{
		m_MultiCityComp.OnMultiPlayerVisibleCountChange();
	}

	public void RefreshOtherPlayerPetModelBySetting()
	{
		if (!AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			return;
		}
		foreach (KeyValuePair<long, PlayerUnit> otherPlayerUnit in otherPlayerUnits)
		{
			otherPlayerUnit.Value.GetComponent<OtherPlayerFormationComponent>()?.ApplyOtherPlayerPetModelSetting();
		}
	}

	public void RefreshOtherPlayerPos(ulong entityUUID, Vector3 pos)
	{
		m_MultiCityComp.RefreshOtherPlayerPos(entityUUID, pos);
	}

	public bool TryCreateOtherPlayerUnit(uint playerId)
	{
		if (GetPlayerData(playerId) == null)
		{
			MJLog.LogError("[多人玩家{0}][创建PlayerUnit失败][playerData不存在]", playerId, ELogModule.PlayerUnit);
			return false;
		}
		if (otherPlayerUnits.ContainsKey(playerId))
		{
			return false;
		}
		OtherPlayerUnit otherPlayerUnit = new OtherPlayerUnit();
		otherPlayerUnits.Add(playerId, otherPlayerUnit);
		RefreshOtherPlayerLod();
		OtherPlayerData otherPlayerData = playerDataCenter.GetOtherPlayerData(playerId, needCreate: true);
		otherPlayerUnit.Create(VarList.Get() < otherPlayerData);
		Dispatch(EPlayerEvent.EPlayerUnitCreateEvent, VarList.Get() < playerId);
		return true;
	}

	public void DisposeOtherPlayerUnit(uint playerId)
	{
		PlayerUnit playerUnit = GetPlayerUnit(playerId);
		if (playerUnit != null)
		{
			playerUnit.Dispose();
			otherPlayerUnits.Remove(playerId);
			RefreshOtherPlayerLod();
			Dispatch(EPlayerEvent.EPlayerUnitDispose, VarList.Get() < playerId);
		}
	}

	public void DisposeAllPlayerUnit()
	{
		if (otherPlayerUnits == null)
		{
			return;
		}
		foreach (KeyValuePair<long, PlayerUnit> otherPlayerUnit in otherPlayerUnits)
		{
			otherPlayerUnit.Value.Dispose();
		}
		otherPlayerUnits.Clear();
		RefreshOtherPlayerLod();
		m_MultiCityComp.DisposeAllOtherPlayer();
	}

	public void FadeOutAllOtherPlayer()
	{
		m_MultiCityComp.FadeOutAllOtherPlayer();
	}

	public PlayerUnit GetPlayerUnit(long playerId)
	{
		if (playerId == myPlayerId)
		{
			return myPlayerUnit;
		}
		if (otherPlayerUnits == null || !otherPlayerUnits.ContainsKey(playerId))
		{
			return null;
		}
		return otherPlayerUnits.get_Item(playerId);
	}
}
