using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public struct DormProcessDormFurnitureTrackParam : IDormProcessTrackParam
{
	public GameObject Target;

	public EDormProcessTrackType TrackType => EDormProcessTrackType.DormFurniture;
}
