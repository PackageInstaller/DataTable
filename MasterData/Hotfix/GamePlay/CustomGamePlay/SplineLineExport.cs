using System;
using UnityEngine;

namespace CustomGamePlay;

[Serializable]
public class SplineLineExport
{
	[SerializeField]
	public int type;

	public Seliz_float3 position;

	public Seliz_float3 normal;

	public float size;

	public Seliz_float3 tangent;

	public Seliz_float3 tangent2;

	public SplineLineExport()
	{
		type = 0;
		position = default;
		normal = default;
		size = 0f;
		tangent = default;
		tangent2 = default;
	}

	public SplineLineExport(int _type, Seliz_float3 _position, Seliz_float3 _normal, float _size, Seliz_float3 _tangent, Seliz_float3 _tangent2)
	{
		type = _type;
		position = _position;
		normal = _normal;
		size = _size;
		tangent = _tangent;
		tangent2 = _tangent2;
	}
}
