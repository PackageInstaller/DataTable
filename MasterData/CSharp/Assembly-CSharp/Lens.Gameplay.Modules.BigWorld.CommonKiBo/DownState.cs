using Lens.Gameplay.Modules.BigWorld.Common;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Lens.Gameplay.Modules.BigWorld.CommonKiBo;

public class DownState : BaseState
{
	private bool hasLeave;

	private float downTime;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
	}

	public override void OnUpdate()
	{
		if (time >= downTime)
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			entity.state.SetTrigger(entity.state.globalData.Stand);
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
			ControlPropertyUtility.RemoveControlProperty(m_data, EControlElementType.Down);
			m_entity.GetEntity<AliveEntity>().data.animator.SetBool(AnimParamHash.Downing, value: false);
			hasLeave = true;
		}
	}

	protected override void EnterDefaultPose()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.animator.SetBool(AnimParamHash.Downing, value: true);
		hasLeave = false;
		ControlPropertyUtility.AddControlProperty(m_data, EControlElementType.Down);
		switch (m_data.controlProperty.currentMoveType)
		{
		case ControlProperty.EMoveType.Ground:
			downTime = entity.data.animator.GetAnimatorStateLength("Down", 0).Value * 0.9f;
			break;
		case ControlProperty.EMoveType.Air:
			downTime = entity.data.animator.GetAnimatorStateLength("Down_Air", 0).Value * 0.9f;
			break;
		case ControlProperty.EMoveType.WaterSurface:
			downTime = entity.data.animator.GetAnimatorStateLength("Down_Water", 0).Value * 0.9f;
			break;
		}
	}
}
