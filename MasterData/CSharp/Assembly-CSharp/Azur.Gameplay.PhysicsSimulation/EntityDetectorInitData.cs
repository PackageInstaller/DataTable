using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PhysicsSimulation;

public class EntityDetectorInitData : RangeDetectorInitDataBase
{
	public AliveEntityRangeDetector.EntityActiveCheckCallback activeCheckCallback;

	public EntityHandle entityHandle;

	public override void OnReset()
	{
		base.OnReset();
		entityHandle = null;
		activeCheckCallback = null;
	}

	public override string ToString()
	{
		return $"{base.ToString()}-entity:{entityHandle?.entity}";
	}
}
