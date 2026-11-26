using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.Range;

public class BoxRangeCreateData : BaseRangeCreateData
{
	public Vector3 boxSize { get; set; }

	protected override BaseRangeLogic CreateLogicInternal()
	{
		BoxRangeLogic boxRangeLogic = ClassManager.Get<BoxRangeLogic>();
		boxRangeLogic.extents = boxSize * 0.5f;
		return boxRangeLogic;
	}
}
