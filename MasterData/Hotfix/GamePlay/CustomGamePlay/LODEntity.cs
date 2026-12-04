using CSnap.Math;

namespace CustomGamePlay;

public struct LODEntity
{
	public uint ID;

	public float2 Position;

	public EntityLODType Type;

	public EntityLODLevel CurrentLOD;

	public bool IsActive;
}
