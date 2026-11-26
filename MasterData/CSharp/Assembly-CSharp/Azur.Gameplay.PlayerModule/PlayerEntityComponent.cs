using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Flows;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class PlayerEntityComponent : MyPlayerComponent
{
	protected override void OnCreate()
	{
		base.OnCreate();
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerOwnedEntityToClear, OnPlayerOwnedEntityToClear);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERequestLeaveMount, OnRequestLeaveMount);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ECancelEntityAvatarChange, OnCancelEntityAvatarChange);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		CreatePlayerEntity();
	}

	protected override void OnDispose()
	{
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerOwnedEntityToClear, OnPlayerOwnedEntityToClear);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERequestLeaveMount, OnRequestLeaveMount);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ECancelEntityAvatarChange, OnCancelEntityAvatarChange);
		EntityManager.RemoveEntityWithEntityId(m_PlayerData.playerEntityId);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldEnd, OnCutWorldEnd);
		base.OnDispose();
	}

	protected override void OnWorldDispose()
	{
		if (m_PlayerData.playerEntity != null && m_PlayerData.playerEntity.IsValid())
		{
			m_PlayerData.playerEntity.GetEntity<AliveEntity>().Transmit(ETransmitType.FreeAllElement, null);
		}
		base.OnWorldDispose();
	}

	private void OnPlayerOwnedEntityToClear(EPlayerEvent id, VarList args)
	{
		int num = args.GetInt(0);
		if (m_PlayerData.mainControlType == EPlayerMainControlType.Mount && num == m_PlayerData.mountData.riderEntityId)
		{
			m_PlayerUnit.TriggerEvent(EPlayerInternalEvent.RiderEntityCleared);
		}
	}

	private void CreatePlayerEntity()
	{
		Lens.Gameplay.Modules.BigWorld.PlayerData playerData = new Lens.Gameplay.Modules.BigWorld.PlayerData();
		playerData.UUID = m_PlayerData.playerId;
		playerData.SetEntityType(EEntityType.Player);
		m_PlayerData.playerEntityId = EntityManager.GenerateRandomEntityId();
		playerData.SetEntityId(m_PlayerData.playerEntityId);
		playerData.SetPlayerNetworkState(EPlayerNetworkState.LocalControlled);
		EntityManager.CreatePlayer(playerData, OnPlayerEntityCreate);
	}

	private void OnPlayerEntityCreate(EntityHandle playerEntityHandle)
	{
		PlayerEntity entity = playerEntityHandle.GetEntity<PlayerEntity>();
		m_PlayerData.playerEntityId = entity.data.entityId;
		AzurWorld.Instance.SetEntityAttachToNode(playerEntityHandle, "[Node-PlayerBeta]");
		EntityManager.SetMainPlayer(playerEntityHandle);
		AddBuff();
		WorldAdapter.PlayerUnitLua(isCreate: true);
	}

	private void OnRequestLeaveMount(EPlayerEvent id, VarList args)
	{
		m_PlayerUnit.TriggerEvent(EPlayerInternalEvent.LeaveMount, VarList.Get() < value: true);
		AzurWorld.mountMgr.ReqLeaveMount(isForce: true);
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.MountRequest);
	}

	private void OnCancelEntityAvatarChange(EPlayerEvent id, VarList args)
	{
		if (m_PlayerData.mainControlType == EPlayerMainControlType.KiBoTransform)
		{
			AzurWorld.playerMgr.myPlayerUnitAdapter.SwitchOutKiBoTransformMainControl(null, isForce: true);
			AzurWorld.playerMgr.ReqEndKiBoTransform();
		}
	}

	private void AddBuff()
	{
		EntityHandle playerEntity = m_PlayerData.playerEntity;
		if (playerEntity == null || !playerEntity.IsValid())
		{
			return;
		}
		PlayerEntity entity = playerEntity.GetEntity<PlayerEntity>();
		entity.Transmit(ETransmitType.SyncWorldBuffElement, null);
		foreach (KeyValuePair<int, WorldBuffManager.PlayerElementData> item in WorldBuffManager.GetPlayerElementDataDic())
		{
			AliveElementSystem.InjectElement(item.Value.elementID, 0, entity.data.entityId, entity.data.entityId, new AddElementStruct(item.Value.layer, isRemote: false, removeOnSwitchClient: false, 0uL, 0uL, default, default, -1f, 0uL), new CustomBattleVerifyInfo
			{
				skillVerifyType = SkillVerifyType.SkillVerifyTypeSystem,
				source_id = 8L,
				opTime = (ulong)TimeUtility.NowMillisecond
			}, null, 0, null, 0, 0uL);
		}
	}

	private void OnCutWorldEnd(EGameFlowEvent eve, VarList args)
	{
		AddBuff();
	}
}
