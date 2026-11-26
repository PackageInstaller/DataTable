using Unity.Collections;
using UnityEngine;

namespace SamDriver.Decal;

internal struct Edge(Vertex a_, Vertex b_)
{
	[ReadOnly]
	public readonly Vertex A = a_;

	[ReadOnly]
	public readonly Vertex B = b_;

	public Vertex GetVertexBetween(float tFromAToB)
	{
		return Vertex.CreateFromExisting(A, B, tFromAToB);
	}

	public float InverseLerpDimension(float goalPositionInDimension, Dimension dimension)
	{
		return Mathf.InverseLerp(A.Position.ComponentInDimension(dimension), B.Position.ComponentInDimension(dimension), goalPositionInDimension);
	}

	public float LerpDimension(float t, Dimension dimension)
	{
		return Mathf.Lerp(A.Position.ComponentInDimension(dimension), B.Position.ComponentInDimension(dimension), t);
	}
}
