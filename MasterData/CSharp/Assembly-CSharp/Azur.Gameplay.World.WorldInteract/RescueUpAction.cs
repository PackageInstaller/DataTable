using Gameplay.Modules.BigWorld.Entity.Common.State;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.World.WorldInteract;

public class RescueUpAction : WorldInteractActionBase
{
	private int m_OverHurtEntityId;

	protected override void OnDestroy()
	{
		base.OnDestroy();
		m_OverHurtEntityId = -1;
	}

	public override void InitAction(WorldInteractObject interact)
	{
		WorldInteractVirtualPoint virtualPoint = Host.GetVirtualPoint();
		if (virtualPoint != null)
		{
			m_OverHurtEntityId = virtualPoint.CustomData.GetValueOrDefault(OverHurtState.OVER_HURT_ENTITYID, -1);
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (!base.CanTrigger(inRange, data))
		{
			return false;
		}
		EntityHandle entity = EntityManager.GetEntity(m_OverHurtEntityId);
		if (entity == null)
		{
			return false;
		}
		if (BattleManager.rescueCenter.CurrentHelpTarget?.entity != entity.entity)
		{
			return false;
		}
		if (entity.entity.state.currentFsmStateType != EFsmStateType.OverHurt)
		{
			return false;
		}
		if (AzurWorld.playerMgr.myPlayerData?.playerEntity?.GetEntity<PlayerEntity>()?.data?.controllingEntity.entity is HeroEntity heroEntity)
		{
			_ = heroEntity.state.currentFsmStateType;
			if (heroEntity.isAlive && heroEntity.state.IsIdleOrMoving())
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		if (reason == WorldInteractActionInvoker.InteractReason.BtnClick && EntityManager.GetEntity(m_OverHurtEntityId) != null && AzurWorld.playerMgr.myPlayerData?.playerEntity?.GetEntity<PlayerEntity>()?.data?.controllingEntity.entity is HeroEntity heroEntity)
		{
			heroEntity.state.SetBool(heroEntity.state.globalData.Rescue, v: true);
		}
	}
}
