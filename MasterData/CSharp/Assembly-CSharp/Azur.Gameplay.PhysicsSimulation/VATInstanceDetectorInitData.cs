using Azur.Gameplay.World;

namespace Azur.Gameplay.PhysicsSimulation;

public class VATInstanceDetectorInitData : RangeDetectorInitDataBase
{
	public VATInstance instance;

	public override void OnReset()
	{
		instance = null;
		base.OnReset();
	}

	public override string ToString()
	{
		return base.ToString() + " VATInstance: " + instance.name;
	}
}
