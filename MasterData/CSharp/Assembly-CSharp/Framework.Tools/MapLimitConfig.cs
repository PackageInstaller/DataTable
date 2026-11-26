using System;

namespace Framework.Tools;

[Serializable]
public class MapLimitConfig
{
	public int SetPassCall;

	public int DrawCall;

	public int Batches;

	public int Triangles;

	public int Vertices;

	public float threshold;
}
