using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Gameplay.Modules.BigWorld.Core.Effect;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartyMgr : BasePlay
{
	private float m_OffsetHeight;

	private float m_DeadEffectDelay;

	private float m_FadeDuration;

	private Vector3 m_RotSpeed1;

	private Vector3 m_RotSpeed2;

	private Vector3 m_RotSpeed3;

	private float m_BombBallEffectDelay;

	private float m_RobbinEffectOffset;

	private HashSet<uint> m_DeadPlayerSet = new HashSet<uint>();

	private HashSet<uint> m_DeadDonePlayerSet = new HashSet<uint>();

	private PopperPartyWorldState m_WorldState;

	private PopperPartyLocalCtrl m_LocalCtrl;

	private PopperPartyViewDisplay m_ViewDisplay;

	private PopperPartySvrListener m_SvrListener = new PopperPartySvrListener();

	private Dictionary<int, int> m_UnitElementIDDict = new Dictionary<int, int>();

	private Dictionary<ulong, PopperPartySkillCardUnit> m_CardUnitDict = new Dictionary<ulong, PopperPartySkillCardUnit>();

	private long m_GameStartTime;

	private int m_SelfDeadShowTimerId;

	private ParamReader m_ParamReader = new ParamReader();

	private AFKCheckComp m_AFKCheckComp = new AFKCheckComp();

	private AzurPlayCommonDegradeItem m_degradeItem;

	protected override void OnDispose()
	{
		UnregisterWorldBattleDegradeItems();
		OnQuit();
		m_SvrListener.Destroy();
		m_WorldState?.Dispose();
		m_WorldState = null;
		m_LocalCtrl?.Dispose();
		m_LocalCtrl = null;
		m_ViewDisplay?.Dispose();
		m_ViewDisplay = null;
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EOnOtherPlayerReady, OnOtherPlayerReady);
		EntityManager.entityOnRemoveHandler.Remove(OnEntityRemove);
		m_AFKCheckComp.Dispose();
	}

	protected override void OnCreate()
	{
		RegisterWorldBattleDegradeItems();
		m_SvrListener.Init();
		m_WorldState = new PopperPartyWorldState();
		m_WorldState.Init(this);
		m_LocalCtrl = new PopperPartyLocalCtrl();
		m_LocalCtrl.Init(this);
		m_ViewDisplay = new PopperPartyViewDisplay();
		m_ViewDisplay.Init(this);
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.StartFullReconnect, OnStartFullReconnect);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EOnOtherPlayerReady, OnOtherPlayerReady);
		EntityManager.entityOnRemoveHandler.Remove(OnEntityRemove);
		m_AFKCheckComp.Init(CSProtoIDType.CSProtoPopperPartyKeepalive);
		InitUnitElementIDDict();
	}

	private void InitUnitElementIDDict()
	{
		m_UnitElementIDDict.Clear();
		m_UnitElementIDDict.Add(112, 1999501204);
		m_UnitElementIDDict.Add(114, 705283756);
		m_UnitElementIDDict.Add(113, 705283756);
		m_UnitElementIDDict.Add(123, 705283756);
		m_UnitElementIDDict.Add(122, 705283756);
		m_UnitElementIDDict.Add(119, 1999501213);
		m_UnitElementIDDict.Add(120, 1999501214);
		m_UnitElementIDDict.Add(111, 705283763);
		m_UnitElementIDDict.Add(116, 705283763);
	}

	public int TryGetElementIDByType(int worldObjectType)
	{
		m_UnitElementIDDict.TryGetValue(worldObjectType, out var value);
		return value;
	}

	private void OnStartFullReconnect(EGameConnectStatus id, VarList args)
	{
		foreach (KeyValuePair<ulong, PopperPartySkillCardUnit> item in m_CardUnitDict)
		{
			item.Value.Dispose();
		}
		m_CardUnitDict.Clear();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_degradeItem.TryGetUpdateDeltaTime(deltaTime, out deltaTime) && IsInPopperPary())
		{
			m_WorldState?.OnUpdate(deltaTime);
			m_ViewDisplay?.OnUpdate(deltaTime);
			m_AFKCheckComp.Update();
		}
	}

	public void OnHaveBombPlayerChangeClear()
	{
		m_LocalCtrl?.OnHaveBombPlayerChangeClear();
		m_ViewDisplay?.OnHaveBombPlayerChangeClear();
	}

	public void OnHaveBombPlayerChangeSet(uint playerUID)
	{
		m_AFKCheckComp.StartCheck();
		m_ViewDisplay?.OnHaveBombPlayerChangeSet(playerUID);
	}

	public void OnBombExplodeStageChange(int stage)
	{
		m_ViewDisplay?.OnBombExplodeStageChange(stage);
	}

	public void OnQuit()
	{
		if (IsInPopperPary())
		{
			EffectGlobalConfigData.RemoveForbid(EEffectGlobalForbidReason.PopperParty);
			if (m_SelfDeadShowTimerId > 0)
			{
				TimerMgr.instance.Stop(m_SelfDeadShowTimerId);
				m_SelfDeadShowTimerId = 0;
			}
			m_WorldState?.OnQuit();
			m_LocalCtrl?.OnQuit();
			m_ViewDisplay?.OnQuit();
			m_CardUnitDict.Clear();
			m_AFKCheckComp.Dispose();
		}
	}

	public uint GetPlayerUUID(EntityHandle handle)
	{
		return (uint)DataUtil.GetUuid2PlayerId((handle?.GetEntity<AliveEntity>()?.data.UUID).GetValueOrDefault());
	}

	private void RegisterWorldBattleDegradeItems()
	{
		m_degradeItem = AzurPlayCommonDegradeItem.Register("PopperPartyMgr.OnUpdate", Macro.EWorldDegradeSlot.PopperPartyMgr);
	}

	private void UnregisterWorldBattleDegradeItems()
	{
		AzurPlayCommonDegradeItem.Unregister(ref m_degradeItem);
	}

	public CapsuleCollider GetMainControlCapsule()
	{
		return m_LocalCtrl?.GetMainControlCapsule();
	}

	public long GetBombCanTransferTime()
	{
		return (m_WorldState?.GetBombCanTransferTime()).GetValueOrDefault();
	}

	public long GetBombPaseEndTime()
	{
		return (m_WorldState?.GetBombPaseEndTime()).GetValueOrDefault();
	}

	public long GetBombExplodeTime()
	{
		return (m_WorldState?.GetBombExplodeTime()).GetValueOrDefault();
	}

	public long GetGameStartTime()
	{
		return m_GameStartTime;
	}

	public bool IsInPopperPary()
	{
		if (m_WorldState != null)
		{
			return m_WorldState.IsInPopperParty;
		}
		return false;
	}

	public bool CheckAFkForbidLimit()
	{
		return StoreManager.GetStore<PopperPartyStore>().CheckAFkForbidLimit();
	}

	public void ShowKickTip()
	{
		StoreManager.GetStore<PopperPartyStore>().ShowKickTip();
	}

	public bool HasGetKickNotify()
	{
		return StoreManager.GetStore<PopperPartyStore>().HasGetKickNotify();
	}

	public bool HasWorldShowKickNotify()
	{
		return StoreManager.GetStore<PopperPartyStore>().HasWorldShowKickNotify();
	}

	public bool IsInObserveState()
	{
		if (m_LocalCtrl != null)
		{
			return m_LocalCtrl.GetMainControlCapsule();
		}
		return false;
	}

	public bool IsSelfHaveBomb()
	{
		return m_WorldState?.IsSelfHaveBomb() == true;
	}

	public void OnSelfDeadStateEnd(EntityHandle handle)
	{
		if (m_SelfDeadShowTimerId > 0)
		{
			TimerMgr.instance.Stop(m_SelfDeadShowTimerId);
			m_SelfDeadShowTimerId = 0;
		}
		m_SelfDeadShowTimerId = TimerMgr.instance.Once((float t) =>
		{
			m_SelfDeadShowTimerId = 0;
			OnDeadStateEnd(handle);
		}, 1f);
	}

	public void OnDeadStateEnd(EntityHandle handle)
	{
		bool flag = handle == EntityManager.ControllingHeroEntity;
		AliveEntity aliveEntity = handle?.GetEntity<AliveEntity>();
		_ = handle?.GetEntity<AliveEntity>()?.data.entityId;
		GetPlayerUUID(handle);
		if (handle == null || !handle.IsValid())
		{
			return;
		}
		aliveEntity.data.banishProperty.SetCanBeSelected(b: false);
		aliveEntity.data.banishProperty.SetCanBeCollided("PopperParty", MixBool.ETriState.False);
		if (flag)
		{
			using (ChangeEntityFadeArgs changeEntityFadeArgs = ClassManager.Get<ChangeEntityFadeArgs>())
			{
				changeEntityFadeArgs.fadeValue = 0.3f;
				aliveEntity?.Transmit(ETransmitType.ChangeEntityFade, changeEntityFadeArgs);
				EventAdapter<EPopperPartyEvents>.instance?.Dispatch(EPopperPartyEvents.RoleDeadToAlpha);
				return;
			}
		}
		handle.GetEntity<AliveEntity>()?.SetActive(active: false, EntityVisibleData.EEntityVisibleSourceType.PopperParty, EEffectHiddenType.AllHidden);
	}

	public void OnCampaignSync(PopperPartyCampaignInfo data)
	{
		m_LocalCtrl.OnStart();
		m_ViewDisplay.OnStart();
		RefreshBombState(data.bompInfo);
		RefreshPlayerState(data.playStateLists, isInitState: true);
	}

	public void OnObjAppear(SCObjAppear obj)
	{
		if (obj.obj.objType != FightObjType.FODungeonItem)
		{
			return;
		}
		ObjAppearIndexData objAppearIndexData = obj.obj.objDatas.SafeGetDataSlient(0);
		if (objAppearIndexData != null)
		{
			PartyKiboCard partyKiboCard = objAppearIndexData.cliBattleData?.dungeonItemData?.kiboCard;
			if (partyKiboCard != null && AzurWorld.WorldMapMgr.GetWorldMapUnit((int)partyKiboCard.configId) is PopperPartySkillCardUnit popperPartySkillCardUnit)
			{
				m_CardUnitDict.set_Item(objAppearIndexData.cliBattleData.unitId, popperPartySkillCardUnit);
				popperPartySkillCardUnit.RefreshCard(partyKiboCard.cooldown);
			}
		}
	}

	public void OnCardStateSync(BattleEntitySyncInfo arg)
	{
		if (!IsInPopperPary())
		{
			return;
		}
		if (arg.unitId == 0L)
		{
			MJLog.LogError("[PopperParty][SkillCard][OnCardStateSync] unitid is zero");
		}
		if (m_CardUnitDict.TryGetValue(arg.unitId, out var value))
		{
			PartyKiboCard partyKiboCard = arg.dungeonItemData?.kiboCard;
			if (partyKiboCard != null)
			{
				value.RefreshCard(partyKiboCard.cooldown);
			}
		}
	}

	public void OnObjDisappear(ulong agentId)
	{
		if (m_CardUnitDict.Remove(agentId, out var value))
		{
			value.Dispose();
		}
	}

	public bool CanPlayerBeTransfer(uint playerId)
	{
		return !m_DeadPlayerSet.Contains(playerId);
	}

	public bool IsPlayerSelfDead()
	{
		return m_DeadPlayerSet.Contains(NetManager.PlayerID);
	}

	public bool IsPlayerDeadDone(uint playerId)
	{
		return m_DeadDonePlayerSet.Contains(playerId);
	}

	public void AddToPlayerDeadDone(uint playerId)
	{
		m_DeadDonePlayerSet.Add(playerId);
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		if (IsInPopperPary())
		{
			m_LocalCtrl.OnMainControlSet(EntityManager.ControllingHeroEntity, NetManager.PlayerID);
			m_ViewDisplay.OnMainControlSet(EntityManager.ControllingHeroEntity, NetManager.PlayerID);
		}
	}

	private void OnEntityRemove(EntityHandle obj)
	{
		m_ViewDisplay.OnEntityRemove(obj);
	}

	private void OnOtherPlayerReady(EPlayerEvent id, VarList args)
	{
		if (!IsInPopperPary())
		{
			return;
		}
		uint num = args.GetUint(0);
		if (num == 0)
		{
			return;
		}
		OtherPlayerData otherPlayerData = AzurWorld.playerMgr.GetOtherPlayerData(num);
		if (otherPlayerData != null && otherPlayerData.mainControlFormationHero != null)
		{
			EntityHandle heroEntity = otherPlayerData.mainControlFormationHero.GetHeroEntity();
			uint playerUUID = GetPlayerUUID(heroEntity);
			if (!m_DeadPlayerSet.Contains(playerUUID))
			{
				m_LocalCtrl?.OnOtherPlayerCreate(heroEntity);
			}
			m_ViewDisplay?.OnOtherPlayerCreate(heroEntity, playerUUID);
		}
	}

	public void RefreshPlayerState(List<PopperPartyPlayerPlayStateInfo> updateLists, bool isInitState)
	{
		if (updateLists == null)
		{
			return;
		}
		foreach (PopperPartyPlayerPlayStateInfo updateList in updateLists)
		{
			if (updateList.state == PopperPartyPlayerPlayState.PpppsEnd)
			{
				m_ViewDisplay.OnPlayerDead(updateList.playerId);
				m_LocalCtrl.EnterObserveState(updateList.playerId, isInitState);
				m_DeadPlayerSet.Add(updateList.playerId);
			}
		}
		EventAdapter<EPopperPartyEvents>.instance.Dispatch(EPopperPartyEvents.GetRoleList);
	}

	public bool IsDead(uint playerId)
	{
		return m_DeadPlayerSet.Contains(playerId);
	}

	public void DebugEnterObserveState(uint playerUUID, bool isInitState = false)
	{
		m_LocalCtrl?.EnterObserveState(playerUUID, isInitState);
	}

	public void OnStateInfoSync(PopperPartyStateInfo info)
	{
		m_WorldState?.OnStateInfoSync(info);
	}

	public void RefreshBombState(PopperPartyBompInfo info)
	{
		m_WorldState?.RefreshBombState(info);
	}

	public Vector3 GetEffectHeight(EntityHandle handle)
	{
		CharacterMovement characterMovement = handle?.GetEntity<AliveEntity>()?.characterMovement;
		float num = 0f;
		if (null != characterMovement)
		{
			num = characterMovement.height;
		}
		float y = num + m_OffsetHeight;
		return new Vector3(0f, y, 0f);
	}

	public Vector3 GetEffectHeight(EntityHandle handle, float deltaHeight)
	{
		CharacterMovement characterMovement = handle?.GetEntity<AliveEntity>()?.characterMovement;
		float num = 0f;
		if (null != characterMovement)
		{
			num = characterMovement.height;
		}
		float y = num + deltaHeight;
		return new Vector3(0f, y, 0f);
	}

	public float GetDeadEffectDelay()
	{
		return m_DeadEffectDelay;
	}

	public float GetFadeDuration()
	{
		return m_FadeDuration;
	}

	public Vector3 GetSpeed1()
	{
		return m_RotSpeed1;
	}

	public Vector3 GetSpeed2()
	{
		return m_RotSpeed2;
	}

	public Vector3 GetSpeed3()
	{
		return m_RotSpeed3;
	}

	public float GetBombBallEffectDelay()
	{
		return m_BombBallEffectDelay;
	}

	public float GetBombRobbinEffectOffset()
	{
		return m_RobbinEffectOffset;
	}
}
