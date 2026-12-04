using CSnap.Math;

namespace CustomGamePlay;

public struct Query
{
	public float3 origin;

	public float3 direction;

	public float distance;

	public uint queryEntityID;

	public int mask;
}
