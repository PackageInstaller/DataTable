using UnityEngine;

namespace Lens.Gameplay.DormProcess;

public struct DormProcessCharacterTrackParam : IDormProcessTrackParam
{
	public GameObject Target;

	public EDormProcessTrackType TrackType => EDormProcessTrackType.Character;
}
