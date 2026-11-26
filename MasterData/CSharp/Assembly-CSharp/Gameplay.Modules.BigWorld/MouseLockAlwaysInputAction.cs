using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Modules.BigWorld;

public class MouseLockAlwaysInputAction : MouseLockInputAction
{
	protected override MouseControlSource eMouseControlSource => MouseControlSource.AltToggle;

	protected override void OnInputKey(bool bIsPress)
	{
		if (bIsPress)
		{
			InputManager.ReleaseTemporaryGMMouse();
			SetMouseLock(!bInputLockRequested, bTransmitInput: false);
			m_playerEntity.entity.Transmit(ETransmitType.CastInput, null);
		}
	}

	public override void OnFocused(bool bHasFocus)
	{
	}
}
