using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

public class KnockTransmitArgs : BaseTransmitArgs
{
	public MyVector3 direction;

	public int force;

	public MyFloat duration;

	public MyFloat distance;

	public TKnockBack knockBackConfig;

	public override void OnReset()
	{
		base.OnReset();
	}
}
