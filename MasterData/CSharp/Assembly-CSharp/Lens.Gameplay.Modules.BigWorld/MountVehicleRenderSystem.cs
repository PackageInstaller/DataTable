namespace Lens.Gameplay.Modules.BigWorld;

public class MountVehicleRenderSystem : RenderSystem
{
	public override void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.LeaveRide)
		{
			if (m_dissolveStart != null)
			{
				m_dissolveStart();
				m_dissolveStart = null;
			}
			if (m_dissolveEnd != null)
			{
				m_dissolveEnd();
				m_dissolveEnd = null;
			}
			isDissolving = false;
			m_dissolveDuration = 0f;
			if (m_biologyData != null && Macro.MOUNT_PRELOAD)
			{
				ResetDissolveValue();
			}
		}
		base.OnTransmit(type, args);
	}
}
