using Lens.Framework;

namespace Azur.Gameplay.Range;

public class SphereRangeCreateData : BaseRangeCreateData
{
	public float radius { get; set; }

	protected override BaseRangeLogic CreateLogicInternal()
	{
		SphereRangeLogic sphereRangeLogic = ClassManager.Get<SphereRangeLogic>();
		sphereRangeLogic.radius = radius;
		return sphereRangeLogic;
	}
}
