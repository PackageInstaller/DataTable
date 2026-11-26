using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Modules.BigWorld;

public class LockTargetInputAction : PlayerInputAction
{
	protected override void OnInputKey(bool isPress)
	{
		base.OnInputKey(isPress);
		OnCharacterLockTarget(isPress);
	}

	private void OnCharacterLockTarget(bool isPress)
	{
		if (isPress && m_playerEntity.GetEntity<PlayerEntity>().data.CanPlayerSkillInput(EPlayerInputType.ignoreLookAt) && !CameraUtility.GetIsInFace())
		{
			m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
			if (CameraManager.GetTactics() is RailCameraTacticsBase railCameraTacticsBase)
			{
				railCameraTacticsBase.SetSkillTargetLock();
			}
			(CameraManager.GetTactics(ECameraType.LookAt) as LookAtCameraTacticsManager)?.SetSkillTargetLock();
		}
	}
}
