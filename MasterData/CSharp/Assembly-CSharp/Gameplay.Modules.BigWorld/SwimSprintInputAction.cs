using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

namespace Gameplay.Modules.BigWorld;

public class SwimSprintInputAction : PlayerInputAction
{
	protected override void OnInputKey(bool isPress)
	{
		base.OnInputKey(isPress);
		OnSwimSprint(isPress);
	}

	private void OnSwimSprint(bool isPress)
	{
		if (isPress && m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity && aliveEntity.state.GetCurrentStateType() == EFsmStateType.Swim && aliveEntity.data.inputVector.magnitude > 0f)
		{
			m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
			aliveEntity.state.SetBool(aliveEntity.state.globalData.FastRun, v: true);
			aliveEntity.SetAnimatorBool(AnimParamHash.FastRunning, value: true);
		}
	}
}
