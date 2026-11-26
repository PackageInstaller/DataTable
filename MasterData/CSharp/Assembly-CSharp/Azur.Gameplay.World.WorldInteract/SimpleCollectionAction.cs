using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class SimpleCollectionAction : WorldInteractActionBase
{
	private WorldEntity m_Entity;

	private int m_EntityId;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_Entity = Host.GetWorldEntity();
		m_EntityId = ((m_Entity != null) ? m_Entity.data.entityId : 0);
		WorldEntity entity = m_Entity;
		if (m_Entity != null)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(entity.worldData.spawnerId);
			if (data != null)
			{
				Data.SetCustomBtnName(data.name.value);
			}
		}
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (EntityManager.ControllingEntity?.entity?.data == null)
		{
			return false;
		}
		if (!(Host.GetWorldEntity() is WorldItemEntity))
		{
			return false;
		}
		BreakableItem breakableItem = GetBreakableItem();
		if (breakableItem == null || breakableItem.GetHp() <= 0)
		{
			return false;
		}
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		bool flag = entity.data.skillSyncInfo.curSkillId > 0;
		EFsmStateType currentStateType = entity.state.GetCurrentStateType();
		if (AzurWorld.InteractMgr == null)
		{
			return false;
		}
		bool flag2 = AzurWorld.InteractMgr.simpleCollectActionValidState.Contains(currentStateType);
		bool isKiBoTransformMainControl = AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl;
		if (inRange && !flag && !BattleManager.IsInBattle(EntityManager.ControllingEntity))
		{
			return isKiBoTransformMainControl | flag2;
		}
		return false;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason == WorldInteractActionInvoker.InteractReason.BtnClick)
		{
			Vector3 hitPoint = (EntityManager.ControllingEntity?.GetEntity<AliveEntity>())?.transform?.position ?? Vector3.zero;
			SmartTriggerManager.Trigger(ETriggerType.CollectSuccess, null);
			GetBreakableItem()?.OnDamageToDestroy(hitPoint);
		}
	}

	private void ClearData()
	{
		m_EntityId = 0;
	}

	public override void OnStatusChanged(PlayerInteractStatus newStatus, PlayerInteractStatus oldStatus)
	{
	}

	private BreakableItem GetBreakableItem()
	{
		BreakableItem result = null;
		if (m_Entity.GetWorldGuid() != 0)
		{
			result = AzurWorld.WorldMapMgr.GetWorldMapUnit(m_Entity.GetWorldGuid()) as BreakableItem;
		}
		else
		{
			TaskNpcObject taskObjectByEntityId = AzurWorld.TaskMgr.GetTaskObjectByEntityId(m_Entity.data.entityId);
			if (taskObjectByEntityId != null)
			{
				result = taskObjectByEntityId.GetTaskWorldUnit() as BreakableItem;
			}
		}
		return result;
	}

	private void OnGameReconnected(EGameConnectStatus id, VarList args)
	{
		if (m_Entity != null && m_Entity.IsValid())
		{
			BreakableItem breakableItem = GetBreakableItem();
			if (breakableItem != null)
			{
				breakableItem.HandleBreakItemBrgVisible(show: false);
				breakableItem.HandleBreakItemBrgVisible(show: true);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		ClearData();
	}
}
