using System;

namespace FluxEnum;

[Serializable]
public enum ESpawnRotationType
{
	CustomByOwner,
	CustomByFirePoint,
	WorldRotation,
	CurrentTarget,
	None
}
