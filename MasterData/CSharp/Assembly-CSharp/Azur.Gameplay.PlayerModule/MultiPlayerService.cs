using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Gameplay.Modules.Service.BigWorld.FsmService;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using Protocal.ProtoID;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public sealed class MultiPlayerService : BasePlayerController
{
	protected override void OnCreate()
	{
		ListenNetMsg(CSProtoIDType.CSProtoWorldStatusChangeBC, OnSocketWorldStatusChangeBC);
		ListenNetMsg(CSProtoIDType.CSProtoPetChangeBC, OnSocketPetChangeBC);
		ListenNetMsg(CSProtoIDType.CSProtoSwitchGroupControlBC, OnSocketSwitchGroupControlBC);
		ListenNetMsg(CSProtoIDType.CSProtoSwitchGroupControlEndBC, OnSwitchGroupControlEndBC);
		ListenNetMsg(CSProtoIDType.CSProtoSwitchPetActionBC, OnSwitchPetActionBC);
		ListenNetMsg(CSProtoIDType.CSProtoSwitchAppearBC, OnSwitchAppearBC);
	}

	protected override void OnDestroy()
	{
		CancelNetMsg(CSProtoIDType.CSProtoWorldStatusChangeBC, OnSocketWorldStatusChangeBC);
		CancelNetMsg(CSProtoIDType.CSProtoPetChangeBC, OnSocketPetChangeBC);
		CancelNetMsg(CSProtoIDType.CSProtoSwitchGroupControlBC, OnSocketSwitchGroupControlBC);
		CancelNetMsg(CSProtoIDType.CSProtoSwitchGroupControlEndBC, OnSwitchGroupControlEndBC);
		CancelNetMsg(CSProtoIDType.CSProtoSwitchPetActionBC, OnSwitchPetActionBC);
		CancelNetMsg(CSProtoIDType.CSProtoSwitchAppearBC, OnSwitchAppearBC);
	}

	internal void SyncMapViewOtherPlayerInfo(MapViewOtherPlayerInfo info, bool hasAppearData = true)
	{
		if (info == null)
		{
			return;
		}
		long num = ((info.playerInfo == null) ? info.playerId : info.playerInfo.playerId);
		if (num == m_PlayerMgr.myPlayerId)
		{
			MJLog.LogError("SyncMapViewOtherPlayerInfo [{0}] is self, not other player", num, ELogModule.MultiTeam);
			return;
		}
		OtherPlayerData otherPlayerData = m_PlayerMgr.playerDataCenter.GetOtherPlayerData((uint)num, needCreate: true);
		otherPlayerData.mapData.Populate(info.playerInfo);
		HeroData heroData = m_PlayerMgr.myPlayerData.heroData.SyncOneHeroBaseInfo(info.hero);
		if (heroData != null)
		{
			heroData.playerId = (uint)num;
		}
		m_PlayerMgr.myPlayerData.heroData.SyncHeroAttrInfo(info.heroAttr);
		m_PlayerMgr.myPlayerData.heroData.SyncHeroBattleInfo(info.heroBattleInfo);
		if (info.petFullAttr != null)
		{
			m_PlayerMgr.myPlayerData.petData.SyncPetAttrInfo(info.petFullAttr);
		}
		if (info.mountFullAttr != null)
		{
			m_PlayerMgr.myPlayerData.petData.SyncPetAttrInfo(info.mountFullAttr);
		}
		if (info.petBaseInfo != null)
		{
			m_PlayerMgr.myPlayerData.petData.GetPet(info.petBaseInfo.guid, isCreate: true)?.Populate(info.petBaseInfo);
		}
		if (info.mountBaseInfo != null)
		{
			m_PlayerMgr.myPlayerData.petData.GetPet(info.mountBaseInfo.guid, isCreate: true)?.Populate(info.mountBaseInfo);
		}
		if (info.heroAttr != null)
		{
			AzurWorld.service.entity.OnSyncEntityInfo(info.heroAttr.heroGuid, info.heroBattleInfo);
		}
		if (info.petFullAttr != null)
		{
			AzurWorld.service.entity.OnSyncEntityInfo(info.petFullAttr.guid, info.petBattleInfo);
		}
		if (info.mountFullAttr != null)
		{
			AzurWorld.service.entity.OnSyncEntityInfo(info.mountFullAttr.guid, info.mountBattleInfo);
		}
		if (info.heroBattleData?.entryInfos != null && info.heroAttr != null)
		{
			ServiceProxy.Instance.Get<AttributeService>()?.OnAttributeCache(info.heroAttr.heroGuid, info.heroBattleData.entryInfos);
		}
		if (info.heroBattleData?.fsmInfo != null && info.heroAttr != null)
		{
			ServiceProxy.Instance.Get<FsmService>()?.OnFsmChangeCache(info.heroBattleData.fsmInfo);
		}
		if (info.petBattleData?.entryInfos != null && info.petFullAttr != null)
		{
			ServiceProxy.Instance.Get<AttributeService>()?.OnAttributeCache(info.petFullAttr.guid, info.petBattleData.entryInfos);
		}
		if (info.petBattleData?.fsmInfo != null && info.petFullAttr != null)
		{
			ServiceProxy.Instance.Get<FsmService>()?.OnFsmChangeCache(info.petBattleData.fsmInfo);
		}
		if (info.playerInfo != null)
		{
			otherPlayerData.Populate(info);
			m_PlayerMgr.PlayerAppear((uint)num, otherPlayerData, hasAppearData);
		}
	}

	private void OnSocketWorldStatusChangeBC(int errorcode, object msgdata)
	{
		if (!(msgdata is PlayerWorldStatusChangeBC playerWorldStatusChangeBC))
		{
			return;
		}
		OtherPlayerData otherPlayerData = m_PlayerMgr.playerDataCenter.GetOtherPlayerData(playerWorldStatusChangeBC.playerId);
		if (otherPlayerData != null)
		{
			if (playerWorldStatusChangeBC.mountFullAttr != null)
			{
				m_PlayerMgr.myPlayerData.petData.SyncPetAttrInfo(playerWorldStatusChangeBC.mountFullAttr);
			}
			if (playerWorldStatusChangeBC.mount == null || (playerWorldStatusChangeBC.mount != null && playerWorldStatusChangeBC.mount.confId == 0))
			{
				otherPlayerData.mountUuid = 0uL;
				otherPlayerData.mountStatus = WorldMapPlayerMountStatusType.WmpmstDefault;
			}
			else
			{
				otherPlayerData.mountUuid = playerWorldStatusChangeBC.mount.mountUid;
				otherPlayerData.mountStatus = (WorldMapPlayerMountStatusType)playerWorldStatusChangeBC.mount.mountStatus;
			}
			otherPlayerData.playerStatus = (EPlayerStatus)playerWorldStatusChangeBC.status;
		}
	}

	private void OnSocketSwitchGroupControlBC(int errorcode, object msgdata)
	{
		if (msgdata is SwitchGroupControlBC { playerInfo: { } playerInfo } switchGroupControlBC)
		{
			OtherPlayerData otherPlayerData = m_PlayerMgr.playerDataCenter.GetOtherPlayerData(playerInfo.playerId);
			if (otherPlayerData != null)
			{
				otherPlayerData.switchInfoData.lastUUID = switchGroupControlBC.leaveUuid;
				otherPlayerData.switchInfoData.nextUUID = switchGroupControlBC.enterUuid;
				otherPlayerData.switchInfoData.angle = (float)switchGroupControlBC.angle * 0.01f;
				otherPlayerData.switchInfoData.position = ResolveSwitchGroupControlEnterPos(switchGroupControlBC, otherPlayerData);
				otherPlayerData.switchInfoData.switchType = switchGroupControlBC.switchType;
				otherPlayerData.switchInfoData.isValid = true;
				SyncMapViewOtherPlayerInfo(playerInfo, hasAppearData: false);
			}
		}
	}

	private static Vector3 ResolveSwitchGroupControlEnterPos(SwitchGroupControlBC data, OtherPlayerData playerData)
	{
		if (IsValidSwitchGroupControlPos(data.pos))
		{
			return data.pos.ToClientPos();
		}
		List<MoveInfo> list = data.playerInfo?.playerInfo?.moves;
		if (list != null && list.Count > 0 && IsValidSwitchGroupControlPos(list.get_Item(0).pos))
		{
			return list.get_Item(0).pos.ToClientPos();
		}
		return playerData.position;
	}

	private static bool IsValidSwitchGroupControlPos(Position pos)
	{
		if (pos != null)
		{
			if (!pos.ShouldSerializeX() && !pos.ShouldSerializeY())
			{
				return pos.ShouldSerializeZ();
			}
			return true;
		}
		return false;
	}

	private void OnSwitchGroupControlEndBC(int errorcode, object msgdata)
	{
		if (!(msgdata is SwitchGroupControlEnd switchGroupControlEnd))
		{
			return;
		}
		EntityHandle heroByUUID = EntityManager.GetHeroByUUID(switchGroupControlEnd.uuid);
		if (heroByUUID == null || !heroByUUID.IsValid())
		{
			return;
		}
		HeroEntity entity = heroByUUID.GetEntity<HeroEntity>();
		if (entity.GetPlayer()?.GetEntity<PlayerEntity>()?.IsInBattleSwitchState() != true)
		{
			entity.data.moveProperty.movementInput = Vector2.zero;
			entity.state.lockState = false;
			entity.state.ChangeState(EFsmStateType.Leave);
			entity.state.lockState = true;
			if (entity.data.controlProperty.CheckShowSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation))
			{
				entity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			}
			if (entity.data.controlProperty.CheckColliderSourceType(EntityVisibleData.EEntityVisibleSourceType.Formation))
			{
				entity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			}
			SwitchHeroFinishArgs switchHeroFinishArgs = ClassManager.Get<SwitchHeroFinishArgs>();
			switchHeroFinishArgs.isInBattle = false;
			switchHeroFinishArgs.isEnter = false;
			entity.Transmit(ETransmitType.SwitchHeroFinish, switchHeroFinishArgs);
			switchHeroFinishArgs.Free();
			entity.ClearInheritElement();
			AzurWorld.playerMgr.DispatchEvent(EPlayerEvent.EPlayerSwitchHeroFinish, VarList.Get() < entity.data.entityId);
			entity.data.SetIsInSwitch(value: false);
		}
		else
		{
			HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = ClassManager.Get<HeroSwitchBehaviorArgs>();
			heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.SwitchExit;
			heroSwitchBehaviorArgs.direction = -heroByUUID.entity.data.transform.forward;
			heroSwitchBehaviorArgs.isSvrSync = true;
			heroByUUID.entity.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
			heroSwitchBehaviorArgs.Free();
		}
	}

	private void OnSwitchPetActionBC(int errorcode, object msgdata)
	{
		if (!(msgdata is SwitchPetAction switchPetAction))
		{
			return;
		}
		EntityHandle petByUUID = EntityManager.GetPetByUUID(switchPetAction.uuid);
		if (petByUUID == null)
		{
			ServiceProxy.Instance.Get<AttributeService>().OnAttributeCache(switchPetAction.uuid, new EntryInfo
			{
				key = 20,
				boolValue = (switchPetAction.type != 1)
			});
			return;
		}
		petByUUID.GetEntity<PetEntity>().data.remoteSwitch = true;
		EntityHandle heroEntity = petByUUID.GetEntity<PetEntity>().data.heroEntity;
		AliveEntity entity = ((heroEntity == null) ? petByUUID : heroEntity).GetEntity<AliveEntity>();
		petByUUID.entity.Transmit(ETransmitType.ClearFluentBehavior, null);
		Vector3 position = entity.transform.position;
		Quaternion rotation = entity.transform.rotation;
		HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = ClassManager.Get<HeroSwitchBehaviorArgs>();
		heroSwitchBehaviorArgs.isSvrSync = true;
		if (switchPetAction.type == 1)
		{
			heroSwitchBehaviorArgs.position = position + rotation * BattleConfigManager.Data.heroSwitchOffset;
			heroSwitchBehaviorArgs.direction = rotation * BattleConfigManager.Data.heroSwitchDirection;
			heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.SwitchEnter;
		}
		else
		{
			heroSwitchBehaviorArgs.direction = -entity.transform.forward;
			heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.SwitchExit;
		}
		petByUUID.entity.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
		heroSwitchBehaviorArgs.Free();
	}

	private void OnSocketPetChangeBC(int errorcode, object msgdata)
	{
		if (msgdata is PetChangeBC petChangeBC)
		{
			OtherPlayerData otherPlayerData = m_PlayerMgr.playerDataCenter.GetOtherPlayerData(petChangeBC.playerId);
			if (otherPlayerData != null && petChangeBC.petFullAttr != null)
			{
				m_PlayerMgr.myPlayerData.petData.SyncPetAttrInfo(petChangeBC.petFullAttr);
				otherPlayerData.petUuid = petChangeBC.petFullAttr.guid;
			}
		}
	}

	private void OnSwitchAppearBC(int errorcode, object msgdata)
	{
		if (msgdata is SwitchAppearBC switchAppearBC && m_PlayerMgr.playerDataCenter.GetOtherPlayerData(switchAppearBC.playerInfo.playerId) != null)
		{
			MapViewOtherPlayerInfo playerInfo = switchAppearBC.playerInfo;
			SyncMapViewOtherPlayerInfo(playerInfo, hasAppearData: false);
		}
	}
}
