using Azur.Gameplay.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;

namespace Azur.Gameplay.Units.World.UnitMove;

public class VATAnimSetter : BaseAnimSetter
{
	private DoMoveState m_EntityMoveState = new DoMoveState();

	private NpcAnimatorSetter m_NpcAnimatorSetter = new NpcAnimatorSetter();

	private AnimatorSetter m_AnimatorSetter = new AnimatorSetter();

	public override void ApplyMoveParam(UnitMoveState moveState, float deltaTime)
	{
		if (Owner.WorldInstance is VATInstance vATInstance)
		{
			vATInstance.SetFakeMoveStateEnum((moveState.CurrentSpeed > 0f) ? 1 : 0);
		}
		else if (Owner.WorldInstance is WorldEntity worldEntity)
		{
			moveState.CopyToEntityMoveState(m_EntityMoveState);
			worldEntity.state.globalData.npcMoveInteger = ((moveState.MoveSpeedType == EWorldMoveSpeedType.Walk) ? 2 : 3);
			if (Owner.ObjectType == EWorldObjectType.NpcKiBo)
			{
				m_AnimatorSetter.Init(worldEntity.BindHandle);
				m_AnimatorSetter.SetAnimatorParam(m_EntityMoveState);
			}
			else
			{
				m_NpcAnimatorSetter.Init(worldEntity.BindHandle);
				m_NpcAnimatorSetter.SetAnimatorParam(m_EntityMoveState, requireGrounded: false);
			}
		}
	}

	public override void OnSwitchViewType(EWorldNpcInstanceType instanceType)
	{
		base.OnSwitchViewType(instanceType);
		m_AnimatorSetter.Clear();
	}
}
