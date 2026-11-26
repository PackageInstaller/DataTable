using System;
using UnityEngine;

namespace Lens.Gameplay.Struct;

[Serializable]
public struct SerializableVector4
{
	public float x;

	public float y;

	public float z;

	public float w;

	public SerializableVector4(float x, float y, float z, float w)
	{
		this.x = x;
		this.y = y;
		this.z = z;
		this.w = w;
	}

	public SerializableVector4(Vector4 v)
	{
		x = v.x;
		y = v.y;
		z = v.z;
		w = v.w;
	}

	public static implicit operator SerializableVector4(Vector4 v)
	{
		return new SerializableVector4(v);
	}

	public static implicit operator Vector4(SerializableVector4 v)
	{
		return new Vector4(v.x, v.y, v.z, v.w);
	}

	public override string ToString()
	{
		return $"({x}, {y}, {z}, {w})";
	}
}
