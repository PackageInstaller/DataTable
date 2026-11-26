namespace Lens.Gameplay.Modules.BigWorld.Common;

public class KnockBackState : BaseState
{
	private bool hasLeave;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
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
		OnLeave();
		base.Leave(toStateId);
	}

	private void OnLeave()
	{
		if (!hasLeave)
		{
			ControlPropertyUtility.RemoveControlProperty(m_entity.GetEntity<AliveEntity>().data, EControlElementType.KnockBack);
			hasLeave = true;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		hasLeave = false;
	}

	protected override void EnterDefaultPose()
	{
		hasLeave = false;
		ControlPropertyUtility.AddControlProperty(m_entity.GetEntity<AliveEntity>().data, EControlElementType.KnockBack);
	}
}
