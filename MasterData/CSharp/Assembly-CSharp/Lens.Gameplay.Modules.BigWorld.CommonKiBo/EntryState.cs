using Azur.Gameplay.Log;
using Azur.Gameplay.NestCoop;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Common;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class EntryState : BaseState
{
	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override void OnUpdate()
	{
	}

	public override void OnFixedUpdate()
	{
	}

	public override bool CanLeave(long toStateId)
	{
		return true;
	}

	public override bool CanEnter(long stateId)
	{
		return true;
	}

	public override void Move(bool addVelocity = false)
	{
		if (time > 3f)
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			entity.state.SetTrigger(entity.state.globalData.Idle);
		}
		else
		{
			base.Move(addVelocity);
		}
	}

	public override void Leave(long toStateId)
	{
		m_entity.GetEntity<AliveEntity>().data.animator.lockState = false;
		if (AzurWorld.NestCoopMgr.CurrentPhaseType == ENestCoopPhaseType.StarSettle)
		{
			m_entity.GetEntity<KiBoBossEntity>()?.ResetToStarLinkState();
		}
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity.data.animator == null)
		{
			MJLog.LogError("EnterDefaultPose(): m_entity.data.animator is null.[{0}-{1}-{2}]", entity.data.configId, entity.data.entityId, entity.data.configName);
			return;
		}
		switch (entity.data.controlProperty.defaultMoveType)
		{
		case ControlProperty.EMoveType.Ground:
			entity.data.animator.Play("Idle");
			break;
		case ControlProperty.EMoveType.Air:
			entity.data.animator.Play("Idle_Air");
			break;
		case ControlProperty.EMoveType.WaterSurface:
			entity.data.animator.Play("Idle_Water");
			break;
		}
		entity.data.animator.lockState = true;
	}
}
