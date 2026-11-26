using System;
using Unity.Collections;

namespace SamDriver.Decal;

internal struct RawMesh : IDisposable
{
	[ReadOnly]
	[NativeDisableParallelForRestriction]
	public readonly NativeArray<int> Indices;

	[ReadOnly]
	[NativeDisableParallelForRestriction]
	public readonly NativeArray<Float3> Positions;

	[ReadOnly]
	[NativeDisableParallelForRestriction]
	public readonly NativeArray<Float3> Normals;

	public int TriangleCount => Indices.Length / 3;

	public RawMesh(NativeArray<int> indices_, NativeArray<Float3> positions_, NativeArray<Float3> normals_)
	{
		Indices = indices_;
		Positions = positions_;
		Normals = normals_;
	}

	public void Dispose()
	{
		Indices.Dispose();
		Positions.Dispose();
		Normals.Dispose();
	}
}
