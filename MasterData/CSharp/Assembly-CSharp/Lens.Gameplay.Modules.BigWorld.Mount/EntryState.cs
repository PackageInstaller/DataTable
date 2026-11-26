using Azur.Gameplay.Log;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class EntryState : MountState
{
	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
		p_MountEntity.GetEntity<MountEntity>()?.ChangeMountStatus(WorldMapPlayerMountStatusType.WmpmstDefault);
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

	public override void Leave(long toStateId)
	{
		base.Leave(toStateId);
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
		}
		else
		{
			entity.data.animator.lockState = false;
		}
	}
}
