using System.Collections.Generic;
using UnityEngine;

namespace SpaceNavigation.Chunked;

public readonly struct ChunkPathOutput(ChunkPathResult result, List<Vector3> points)
{
	public readonly ChunkPathResult Result = result;

	public readonly List<Vector3> Points = points;
}
