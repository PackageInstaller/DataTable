using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class SerializableVector4
{
	public float x;

	public float y;

	public float z;

	public float w;

	public SerializableVector4(Vector4 vector4)
	{
		x = vector4.x;
		y = vector4.y;
		z = vector4.z;
		w = vector4.w;
	}

	public static implicit operator SerializableVector4(Vector4 vector4)
	{
		return new SerializableVector4(vector4);
	}

	public Vector4 ToVector4()
	{
		return new Vector4(x, y, z, w);
	}
}
