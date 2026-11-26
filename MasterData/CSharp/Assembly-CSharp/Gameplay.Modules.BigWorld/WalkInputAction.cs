using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Modules.BigWorld;

public class WalkInputAction : PlayerInputAction
{
	protected override void OnInputKey(bool ispress)
	{
		if (!InputManager.IsEnableGamePad && !AppConfigManager.IsMobilePlatformForInput)
		{
			base.OnInputKey(ispress);
			OnCharacterWalk(ispress);
		}
	}

	private void OnCharacterWalk(bool isPress)
	{
		PlayerEntity playerEntity = m_playerEntity?.GetEntity<PlayerEntity>();
		if (playerEntity != null && !playerEntity.data.playerWalkMoveLock && !playerEntity.data.replaying)
		{
			Lens.Gameplay.Modules.BigWorld.Entity entity = playerEntity.data.controllingEntity?.entity;
			if (entity != null && entity.data.entityType == EEntityType.Hero && isPress && (entity.state.GetCurrentStateType() == EFsmStateType.Idle || entity.state.GetCurrentStateType() == EFsmStateType.Run))
			{
				bool onWalk = !playerEntity.data.onWalk;
				WalkMoveUtility.SwitchWalkState(playerEntity, onWalk, showFlyMsg: true);
			}
		}
	}
}
