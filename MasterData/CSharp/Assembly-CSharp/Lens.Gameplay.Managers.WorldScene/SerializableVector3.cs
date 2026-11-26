using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

[Serializable]
public class SerializableVector3
{
	public float x;

	public float y;

	public float z;

	public SerializableVector3(Vector3 vector3)
	{
		x = vector3.x;
		y = vector3.y;
		z = vector3.z;
	}

	public static implicit operator SerializableVector3(Vector3 vector3)
	{
		return new SerializableVector3(vector3);
	}

	public Vector3 ToVector3()
	{
		return new Vector3(x, y, z);
	}
}
