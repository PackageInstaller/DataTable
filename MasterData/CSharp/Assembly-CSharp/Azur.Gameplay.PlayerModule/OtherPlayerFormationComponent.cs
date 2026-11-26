using System;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class OtherPlayerFormationComponent : OtherPlayerComponent
{
	protected override void OnCreate()
	{
		base.OnCreate();
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnOtherPlayerHeroRefresh, OnOtherPlayerHeroChange);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnOtherPlayerHeroCreateDataRefresh, OnOtherPlayerHeroCreateDataRefresh);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnOtherPlayerPetRefresh, OnOtherPlayerPetChange);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnOtherPlayerPetSkinRefresh, OnOtherPlayerPetSkinRefresh);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnSwitchHeroFinish, OnSwitchHeroFinish);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnOtherPlayerNameRefresh, OnOtherPlayerNameChange);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.FlowComplete, OnFlowComplete);
		isReadyForPlay = false;
	}

	protected override void OnDispose()
	{
		foreach (OtherPlayerFormationHero item in m_PlayerData.formationHeroes?.Values)
		{
			item.Clear();
		}
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerHeroRefresh, OnOtherPlayerHeroChange);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerHeroCreateDataRefresh, OnOtherPlayerHeroCreateDataRefresh);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerPetRefresh, OnOtherPlayerPetChange);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerPetSkinRefresh, OnOtherPlayerPetSkinRefresh);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnSwitchHeroFinish, OnSwitchHeroFinish);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnOtherPlayerNameRefresh, OnOtherPlayerNameChange);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.FlowComplete, OnFlowComplete);
		base.OnDispose();
	}

	protected override void OnPlayerEntityCreated()
	{
		base.OnPlayerEntityCreated();
		CreateFormation();
	}

	private void CreateFormation()
	{
		OtherPlayerFormationHero otherPlayerFormationHero = null;
		OnOtherPlayerHeroChange(m_PlayerData.playerId, EPlayerInternalEvent.OnOtherPlayerHeroRefresh, VarList.Get() < otherPlayerFormationHero < m_PlayerData.mainControlFormationHero);
	}

	private void OnOtherPlayerHeroChange(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		OtherPlayerFormationHero otherPlayerFormationHero = vars.GetObject(0) as OtherPlayerFormationHero;
		OtherPlayerFormationHero nowValue = vars.GetObject(1) as OtherPlayerFormationHero;
		bool flag = vars.GetBool(2);
		if (otherPlayerFormationHero != null)
		{
			if (otherPlayerFormationHero.heroEntityCreateStatus != EntityCreateStatus.Completed)
			{
				otherPlayerFormationHero.Clear();
			}
			else if (otherPlayerFormationHero.petEntityCreateStatus != EntityCreateStatus.Completed)
			{
				otherPlayerFormationHero.ClearPetEntity();
			}
			else if (flag)
			{
				otherPlayerFormationHero.Clear();
			}
			else
			{
				HeroExit(otherPlayerFormationHero);
			}
		}
		if (nowValue == null)
		{
			return;
		}
		if (nowValue.heroEntityCreateStatus == EntityCreateStatus.Completed)
		{
			EntityHandle entity = EntityManager.GetEntity(nowValue.heroEntityId);
			if (entity == null || !entity.IsValid())
			{
				nowValue.Clear();
			}
		}
		CreatePlayerHero(nowValue, (EntityHandle _) =>
		{
			if (nowValue.createData.heroGuid != m_PlayerData.mainControlFormationHero.createData.heroGuid)
			{
				HeroExit(nowValue);
			}
			else
			{
				EntityHandle heroEntity = nowValue.GetHeroEntity();
				m_PlayerData.playerEntity.GetEntity<PlayerEntity>().SetControllingEntity(heroEntity);
				Vector3 pos = nowValue.createData.position;
				Quaternion rotation = nowValue.createData.rotation;
				if (m_PlayerData.mapData.TryGetPetTransform(out var position, out var rotation2))
				{
					pos = position;
					rotation = rotation2;
				}
				CreatePlayerPet(nowValue, pos, rotation);
				HeroEnter(nowValue);
				WearPet(nowValue);
				if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
				{
					EntityHandle petEntity = nowValue.GetPetEntity();
					if (petEntity != null)
					{
						TransmitPetNameHud(petEntity, m_PlayerData.playerName);
					}
				}
				if (GameFlow.inLoading && GameFlow.CurRunningFlow != EFlowType.MultiPlayerCityChange)
				{
					heroEntity.GetEntity<HeroEntity>().Transmit(ETransmitType.TransferStart, null);
				}
				m_PlayerUnit.TriggerEvent(EPlayerInternalEvent.OtherPlayerRideMount, VarList.Get() < value: true);
				TrySetFormationReadyForPlay(nowValue);
			}
		});
	}

	private void OnOtherPlayerHeroCreateDataRefresh(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		HeroCreateData heroCreateData = vars.GetObject(0) as HeroCreateData;
		if (!(vars.GetObject(1) is HeroCreateData heroCreateData2) || !m_PlayerData.formationHeroes.TryGetValue(heroCreateData2.heroGuid, out var value))
		{
			return;
		}
		if (OtherPlayerData.IsHeroAppearanceChanged(heroCreateData, heroCreateData2))
		{
			RecreateOtherPlayerHeroForAppearance(value, heroCreateData2);
			return;
		}
		HeroEntity heroEntity = value.GetHeroEntity()?.GetEntity<HeroEntity>();
		if (heroEntity != null && heroCreateData2.avatarData != null)
		{
			heroEntity.data.SetAvatarData(heroCreateData2.avatarData);
			heroEntity.data.avatarController?.SetAvatarData(heroCreateData2.avatarData);
		}
		if (heroCreateData?.petGuid != heroCreateData2.petGuid || heroCreateData?.petConfigId != heroCreateData2.petConfigId || heroCreateData?.petSkinId != heroCreateData2.petSkinId)
		{
			value.ClearPetEntity();
			if (heroCreateData2.petGuid != 0L && heroEntity != null)
			{
				CreatePlayerPet(value, heroEntity.data.GetPosition(), heroEntity.data.GetRotation());
			}
		}
	}

	private void RecreateOtherPlayerHeroForAppearance(OtherPlayerFormationHero formationHero, HeroCreateData nowValue)
	{
		EntityHandle heroEntity = formationHero.GetHeroEntity();
		if (heroEntity != null && heroEntity.IsValid())
		{
			HeroEntity entity = heroEntity.GetEntity<HeroEntity>();
			nowValue.position = entity.data.GetPosition();
			nowValue.rotation = entity.data.GetRotation();
		}
		formationHero.Clear();
		CreatePlayerHero(formationHero, (EntityHandle entityHandle) =>
		{
			if (m_PlayerData.mainControlFormationHero == null || formationHero.createData.heroGuid != m_PlayerData.mainControlFormationHero.createData.heroGuid)
			{
				HeroExit(formationHero);
			}
			else
			{
				m_PlayerData.playerEntity.GetEntity<PlayerEntity>().SetControllingEntity(entityHandle);
				CreatePlayerPet(formationHero, formationHero.createData.position, formationHero.createData.rotation);
				WearPet(formationHero);
				m_PlayerUnit.TriggerEvent(EPlayerInternalEvent.OtherPlayerRideMount, VarList.Get() < value: true);
				TrySetFormationReadyForPlay(formationHero);
			}
		});
	}

	private void OnOtherPlayerPetChange(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		ulong num = vars.GetUlong(0);
		ulong num2 = vars.GetUlong(1);
		if (num2 == num)
		{
			return;
		}
		OtherPlayerFormationHero mainControlFormationHero = m_PlayerData.mainControlFormationHero;
		if (mainControlFormationHero == null)
		{
			return;
		}
		mainControlFormationHero.ClearPetEntity();
		if (num2 != 0L)
		{
			EntityHandle heroEntity = mainControlFormationHero.GetHeroEntity();
			if (heroEntity != null && heroEntity.IsValid())
			{
				HeroEntity entity = heroEntity.GetEntity<HeroEntity>();
				CreatePlayerPet(mainControlFormationHero, entity.data.GetPosition(), entity.data.GetRotation());
			}
		}
	}

	private void OnOtherPlayerPetSkinRefresh(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		int num = vars.GetInt(0);
		if (vars.GetInt(1) == num)
		{
			return;
		}
		OtherPlayerFormationHero mainControlFormationHero = m_PlayerData.mainControlFormationHero;
		if (mainControlFormationHero == null)
		{
			return;
		}
		Vector3 pos = Vector3.zero;
		Quaternion rotation = Quaternion.identity;
		EntityHandle petEntity = mainControlFormationHero.GetPetEntity();
		bool flag = petEntity != null;
		if (flag)
		{
			PetEntity entity = petEntity.GetEntity<PetEntity>();
			pos = entity.data.GetPosition();
			rotation = entity.data.GetRotation();
		}
		mainControlFormationHero.ClearPetEntity();
		EntityHandle heroEntity = mainControlFormationHero.GetHeroEntity();
		if (heroEntity != null && heroEntity.IsValid())
		{
			if (!flag)
			{
				HeroEntity entity2 = heroEntity.GetEntity<HeroEntity>();
				pos = entity2.data.GetPosition();
				rotation = entity2.data.GetRotation();
			}
			CreatePlayerPet(mainControlFormationHero, pos, rotation);
		}
	}

	private void OnSwitchHeroFinish(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		if (EntityManager.GetHero(vars.GetInt(0)).entity is HeroEntity heroEntity)
		{
			ulong uUID = heroEntity.data.UUID;
			OtherPlayerData playerData = m_PlayerData;
			if (playerData != null && playerData.formationHeroes.TryGetValue(uUID, out var value))
			{
				value.Clear();
			}
		}
	}

	private void OnOtherPlayerNameChange(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		string text = vars.GetString(0);
		string text2 = vars.GetString(1);
		if (text == text2)
		{
			return;
		}
		foreach (OtherPlayerFormationHero value in m_PlayerData.formationHeroes.Values)
		{
			TransmitNameHud(value.GetHeroEntity(), text2, AzurWorld.playerMgr.IsActivityNameHudEnabled);
			if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
			{
				TransmitPetNameHud(value.GetPetEntity(), text2);
			}
		}
	}

	private void OnFlowComplete(EGameFlowEvent id, VarList args)
	{
		if (GameFlow.CurRunningFlow == EFlowType.MultiPlayerCityChange)
		{
			return;
		}
		foreach (OtherPlayerFormationHero value in m_PlayerData.formationHeroes.Values)
		{
			EntityHandle heroEntity = value.GetHeroEntity();
			if (heroEntity != null && heroEntity.IsValid())
			{
				heroEntity.GetEntity<HeroEntity>().Transmit(ETransmitType.TransferEnd, null);
			}
		}
	}

	private void CreatePlayerHero(OtherPlayerFormationHero formationHero, Action<EntityHandle> callback = null)
	{
		if (formationHero.heroEntityCreateStatus == EntityCreateStatus.Completed)
		{
			callback?.Invoke(EntityManager.GetEntity(formationHero.heroEntityId));
			return;
		}
		HeroCreateData data = formationHero.createData;
		if (formationHero.heroEntityCreateStatus == EntityCreateStatus.Waiting)
		{
			formationHero.heroEntityCreateStatus = EntityCreateStatus.Generating;
			formationHero.heroEntityId = HeroHelper.CreateHeroEntity(data.heroGuid, data.heroConfigId, data.position, data.rotation, formationHero.champData, formationHero.createData.avatarData, (EntityHandle entityHandle) =>
			{
				HeroEntity entity = entityHandle.GetEntity<HeroEntity>();
				_ = entity.data.UUID;
				_ = data.heroGuid;
				formationHero.heroEntityId = entity.data.entityId;
				formationHero.heroEntityCreateStatus = EntityCreateStatus.Completed;
				AzurWorld.Instance.SetEntityAttachToNode(entityHandle, "[Node-OtherPlayer]");
				AzurWorld.playerMgr.Dispatch(EPlayerEvent.EOnOtherPlayerHeroEntityCreate, VarList.Get() < m_PlayerData.playerId);
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.MultiplePetCatchOtherHeroCreate, VarList.Get() < entityHandle.GetEntity<HeroEntity>().data.entityId);
				string playerName = m_PlayerData.playerName;
				TransmitNameHud(entityHandle, playerName, AzurWorld.playerMgr.IsActivityNameHudEnabled);
				callback?.Invoke(entityHandle);
			});
		}
	}

	private void HeroExit(OtherPlayerFormationHero formationHero)
	{
		HideOtherPlayerPetHud(EntityManager.GetEntity(formationHero.petEntityId));
		if (m_PlayerData.switchInfoData.isValid)
		{
			EntityHandle entity = EntityManager.GetEntity(formationHero.heroEntityId);
			if (entity != null && entity.IsValid())
			{
				entity.GetEntity<HeroEntity>().handler.BoardHeroExitHandler(entity);
				HeroSwitchTransmitArgs heroSwitchTransmitArgs = ClassManager.Get<HeroSwitchTransmitArgs>();
				heroSwitchTransmitArgs.position = m_PlayerData.switchInfoData.position;
				heroSwitchTransmitArgs.angle = m_PlayerData.switchInfoData.angle;
				heroSwitchTransmitArgs.uuid = formationHero.createData.heroGuid;
				heroSwitchTransmitArgs.type = m_PlayerData.switchInfoData.switchType;
				heroSwitchTransmitArgs.isEnter = false;
				m_PlayerData.playerEntity.GetEntity<PlayerEntity>().Transmit(ETransmitType.SvrSyncSwitchHero, heroSwitchTransmitArgs);
				heroSwitchTransmitArgs.Free();
			}
		}
	}

	private void HeroEnter(OtherPlayerFormationHero formationHero)
	{
		EntityHandle entity = EntityManager.GetEntity(formationHero.heroEntityId);
		if (entity != null && entity.IsValid())
		{
			m_PlayerData.playerEntity.GetEntity<PlayerEntity>().SetControllingEntity(entity);
			if (m_PlayerData.switchInfoData.isValid)
			{
				HeroSwitchTransmitArgs heroSwitchTransmitArgs = ClassManager.Get<HeroSwitchTransmitArgs>();
				heroSwitchTransmitArgs.position = m_PlayerData.switchInfoData.position;
				heroSwitchTransmitArgs.angle = m_PlayerData.switchInfoData.angle;
				heroSwitchTransmitArgs.uuid = formationHero.createData.heroGuid;
				heroSwitchTransmitArgs.type = m_PlayerData.switchInfoData.switchType;
				heroSwitchTransmitArgs.isEnter = true;
				m_PlayerData.playerEntity.GetEntity<PlayerEntity>().Transmit(ETransmitType.SvrSyncSwitchHero, heroSwitchTransmitArgs);
				heroSwitchTransmitArgs.Free();
			}
		}
	}

	public void ApplyOtherPlayerPetModelSetting()
	{
		if (IsOtherPlayerPetModelDisabled())
		{
			foreach (OtherPlayerFormationHero value in m_PlayerData.formationHeroes.Values)
			{
				value.ClearPetEntity();
				SkipOtherPlayerPetCreate(value);
			}
			return;
		}
		foreach (OtherPlayerFormationHero value2 in m_PlayerData.formationHeroes.Values)
		{
			if (value2.createData.petGuid == 0L)
			{
				continue;
			}
			EntityHandle heroEntity = value2.GetHeroEntity();
			if (heroEntity != null && heroEntity.IsValid())
			{
				EntityHandle petEntity = value2.GetPetEntity();
				if ((petEntity == null || !petEntity.IsValid()) && value2.petEntityCreateStatus != EntityCreateStatus.Generating)
				{
					value2.ClearPetEntity();
					HeroEntity entity = heroEntity.GetEntity<HeroEntity>();
					CreatePlayerPet(value2, entity.data.GetPosition(), entity.data.GetRotation());
				}
			}
		}
	}

	private static bool IsOtherPlayerPetModelDisabled()
	{
		if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			return Macro.MULTI_DISABLE_OTHER_PLAYER_PET_MODEL;
		}
		return false;
	}

	private void SkipOtherPlayerPetCreate(OtherPlayerFormationHero formationHero)
	{
		if (formationHero.createData.petGuid != 0L)
		{
			formationHero.petEntityCreateStatus = EntityCreateStatus.Completed;
		}
		TrySetFormationReadyForPlay(formationHero);
	}

	private void TrySetFormationReadyForPlay(OtherPlayerFormationHero formationHero)
	{
		if (formationHero.heroEntityCreateStatus == EntityCreateStatus.Completed)
		{
			bool flag = formationHero.createData.petGuid == 0;
			bool flag2 = formationHero.petEntityCreateStatus == EntityCreateStatus.Completed;
			bool flag3 = IsOtherPlayerPetModelDisabled() && formationHero.createData.petGuid != 0;
			if (flag || flag2 || flag3)
			{
				isReadyForPlay = true;
			}
		}
	}

	private void CreatePlayerPet(OtherPlayerFormationHero formationHero, Vector3 pos, Quaternion rotation, Action<EntityHandle> callback = null, bool startInBackground = false)
	{
		if (formationHero.createData.petGuid == 0L)
		{
			return;
		}
		if (IsOtherPlayerPetModelDisabled())
		{
			SkipOtherPlayerPetCreate(formationHero);
			return;
		}
		EntityManager.CreatePetData petCreateDataByGuid = PlayerHelper.GetPetCreateDataByGuid(formationHero.createData.petGuid, pos, rotation);
		petCreateDataByGuid.playerNetworkState = EPlayerNetworkState.RemoteControlled;
		petCreateDataByGuid.playerUid = m_PlayerData.playerId;
		petCreateDataByGuid.heroEntityId = formationHero.heroEntityId;
		petCreateDataByGuid.startInBackground = startInBackground;
		if (formationHero.petEntityCreateStatus != EntityCreateStatus.Waiting)
		{
			return;
		}
		formationHero.petEntityCreateStatus = EntityCreateStatus.Generating;
		formationHero.petEntityId = EntityManager.CreatePetEntity(petCreateDataByGuid, (EntityHandle entityHandle) =>
		{
			if (IsOtherPlayerPetModelDisabled())
			{
				PetEntity entity = entityHandle.GetEntity<PetEntity>();
				if (entity != null)
				{
					formationHero.petEntityId = entity.data.entityId;
				}
				formationHero.ClearPetEntity();
				SkipOtherPlayerPetCreate(formationHero);
			}
			else
			{
				formationHero.petEntityCreateStatus = EntityCreateStatus.Completed;
				PetEntity entity2 = entityHandle.GetEntity<PetEntity>();
				formationHero.petEntityId = entity2.data.entityId;
				AzurWorld.Instance.SetEntityAttachToNode(entityHandle, "[World-OtherPlayerPetNode]");
				WearPet(formationHero);
				if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
				{
					TransmitPetNameHud(entityHandle, m_PlayerData.playerName);
				}
				callback?.Invoke(entityHandle);
				TrySetFormationReadyForPlay(formationHero);
			}
		});
	}

	private bool WearPet(OtherPlayerFormationHero formationHero)
	{
		EntityHandle entity = EntityManager.GetEntity(formationHero.heroEntityId);
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		EntityHandle entity2 = EntityManager.GetEntity(formationHero.petEntityId);
		if (entity2 == null)
		{
			return false;
		}
		entity?.GetEntity<HeroEntity>().AddPet(entity2);
		return true;
	}

	public void RefreshFriendRemarkHud()
	{
		if (!AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity() || m_PlayerData?.formationHeroes == null)
		{
			return;
		}
		string playerName = m_PlayerData.playerName;
		if (string.IsNullOrEmpty(playerName))
		{
			return;
		}
		foreach (OtherPlayerFormationHero value in m_PlayerData.formationHeroes.Values)
		{
			EntityHandle heroEntity = value.GetHeroEntity();
			if (heroEntity != null && heroEntity.IsValid())
			{
				TransmitNameHud(heroEntity, playerName, AzurWorld.playerMgr.IsActivityNameHudEnabled);
			}
			EntityHandle petEntity = value.GetPetEntity();
			if (petEntity != null && petEntity.IsValid())
			{
				TransmitPetNameHud(petEntity, playerName);
			}
		}
	}

	public void TransmitNameHud(EntityHandle entityHandle, string playerName, bool enableActivityHud = false, bool isSelfHud = false)
	{
		if (entityHandle != null && entityHandle.IsValid() && !string.IsNullOrEmpty(playerName))
		{
			string hudDisplayName = GetHudDisplayName(playerName, useRemarkRichColor: true);
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("playerName", hudDisplayName);
			commonArgs.SetValue("enableActivityHud", enableActivityHud);
			commonArgs.SetValue("isSelfHud", isSelfHud);
			entityHandle.GetEntity<HeroEntity>().Transmit(ETransmitType.OtherPlayerHud, commonArgs);
			commonArgs.Free();
		}
	}

	private void TransmitPetNameHud(EntityHandle petHandle, string ownerRawName)
	{
		if (petHandle != null && petHandle.IsValid() && !string.IsNullOrEmpty(ownerRawName))
		{
			string hudDisplayName = GetHudDisplayName(ownerRawName);
			string petOwnName = GetPetOwnName(petHandle);
			string value = BuildPetHudName(hudDisplayName, petOwnName);
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("playerName", value);
			commonArgs.SetValue("enableActivityHud", value: false);
			commonArgs.SetValue("isSelfHud", value: false);
			commonArgs.SetValue("allowPetOtherPlayerHud", value: true);
			petHandle.GetEntity<PetEntity>()?.Transmit(ETransmitType.OtherPlayerHud, commonArgs);
			commonArgs.Free();
		}
	}

	private string BuildPetHudName(string ownerDisplayName, string petName)
	{
		try
		{
			string text = TDWordsTable.Get("otherplayer_formation_pet_name", ownerDisplayName, petName);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		catch (FormatException)
		{
		}
		return StringTool.Format("{0}的{1}", ownerDisplayName, petName);
	}

	private void HideOtherPlayerPetHud(EntityHandle petHandle)
	{
		if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity() && petHandle != null && petHandle.IsValid())
		{
			PetEntity entity = petHandle.GetEntity<PetEntity>();
			if (entity != null)
			{
				CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
				commonArgs.SetValue("hidePetHud", value: true);
				entity.Transmit(ETransmitType.OtherPlayerHud, commonArgs);
				commonArgs.Free();
			}
		}
	}

	private string GetPetOwnName(EntityHandle petHandle)
	{
		string result = TDWordsTable.Get("otherplayer_formation_kibo");
		Lens.Gameplay.Modules.BigWorld.PetData petData = (petHandle?.GetEntity<PetEntity>())?.data;
		if (petData == null)
		{
			return result;
		}
		if (!string.IsNullOrEmpty(petData.PetName))
		{
			return petData.PetName;
		}
		if (petData.config.rowOffset != 0 && !string.IsNullOrEmpty(petData.config.name.value))
		{
			return petData.config.name.value;
		}
		TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(petData.configId);
		if (data.rowOffset != 0 && !string.IsNullOrEmpty(data.name.value))
		{
			return data.name.value;
		}
		return result;
	}

	private string GetHudDisplayName(string rawName, bool useRemarkRichColor = false)
	{
		if (string.IsNullOrEmpty(rawName))
		{
			return rawName;
		}
		if (!AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			return rawName;
		}
		FriendStore store = StoreManager.GetStore<FriendStore>();
		if (store?.friendInfoDict != null && store.friendInfoDict.TryGetValue(m_PlayerData.playerId, out var value) && value?.remark != null && value.remark.Length != 0)
		{
			string text = Encoding.UTF8.GetString(value.remark);
			if (!string.IsNullOrEmpty(text))
			{
				if (useRemarkRichColor)
				{
					return "<color=#04a5e1cc>" + text + "</color>";
				}
				return text;
			}
		}
		return rawName;
	}
}
