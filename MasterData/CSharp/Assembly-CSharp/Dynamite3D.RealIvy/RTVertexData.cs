using System;
using UnityEngine;

namespace Dynamite3D.RealIvy;

[Serializable]
public struct RTVertexData(Vector3 vertex, Vector3 normal, Vector2 uv, Vector2 uv2, Color color)
{
	public Vector3 vertex = vertex;

	public Vector3 normal = normal;

	public Vector2 uv = uv;

	public Vector2 uv2 = uv2;

	public Color color = color;
}
