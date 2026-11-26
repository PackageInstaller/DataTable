using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.Args;

public class PopperPartyBowArgs : IFsmArgs
{
	public AnimationCurve forwardCurve;

	public AnimationCurve heightCurve;

	public AnimationCurve horizonCurve;

	public Vector3 direction;

	public ulong uniqueId;

	public void SetData(PopperPartyBowArgs args)
	{
		forwardCurve = args.forwardCurve;
		heightCurve = args.heightCurve;
		horizonCurve = args.horizonCurve;
		direction = args.direction;
		uniqueId = args.uniqueId;
	}

	public override void OnReset()
	{
		base.OnReset();
	}
}
