using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.Common;

public class DownState : BaseState
{
	private bool hasLeave;

	public override void Initialize(EntityHandle entity)
	{
		base.Initialize(entity);
	}

	public override void OnUpdate()
	{
		float downTime = BattleConfigManager.Data.downTime;
		if (time >= downTime)
		{
			m_entity.GetEntity<AliveEntity>().state.SetTrigger(m_entity.GetEntity<AliveEntity>().state.globalData.Stand);
		}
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
			ControlPropertyUtility.RemoveControlProperty(m_entity.GetEntity<AliveEntity>().data, EControlElementType.Down);
			m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Downing, value: false);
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
		m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Downing, value: true);
		hasLeave = false;
		ControlPropertyUtility.AddControlProperty(m_entity.GetEntity<AliveEntity>().data, EControlElementType.Down);
	}
}
