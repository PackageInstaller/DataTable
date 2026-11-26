using Runtime.Collision;

namespace Lens.Gameplay.Modules.BigWorld;

public class RegisterCollisionProbeArgs : BaseTransmitArgs
{
	public ECollisionMask mask;

	public float radius;

	public override void OnReset()
	{
		base.OnReset();
		mask = ECollisionMask.None;
		radius = 0f;
	}
}
