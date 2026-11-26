using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.Range;

public class CapsuleRangeCreateData : BaseRangeCreateData
{
	public float radius { get; set; }

	public float height { get; set; }

	public EAxisDirection axisDirection { get; set; }

	protected override BaseRangeLogic CreateLogicInternal()
	{
		CapsuleRangeLogic capsuleRangeLogic = ClassManager.Get<CapsuleRangeLogic>();
		capsuleRangeLogic.radius = radius;
		capsuleRangeLogic.halfRawHeight = Mathf.Max(0f, 0.5f * height - radius);
		capsuleRangeLogic.axisDirection = axisDirection;
		return capsuleRangeLogic;
	}
}
