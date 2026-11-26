using System;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

[Flags]
public enum EUnstuckMode
{
	None = 0,
	Depenetration = 1,
	NearbyGeometrySearch = 2,
	NearbyNavMeshSearch = 4,
	GeometryRecovery = Depenetration | NearbyGeometrySearch,
	All = GeometryRecovery | NearbyNavMeshSearch
}
