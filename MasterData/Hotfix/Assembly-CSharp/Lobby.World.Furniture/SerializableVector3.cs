using System;
using UnityEngine;

namespace Lobby.World.Furniture;

[Serializable]
public class SerializableVector3
{
	public float x;

	public float y;

	public float z;

	public SerializableVector3(Vector3 KABIAPCDDHC)
	{
		x = KABIAPCDDHC.x;
		y = KABIAPCDDHC.y;
		z = KABIAPCDDHC.z;
	}

	public Vector3 DABFGEAIMIC()
	{
		return new Vector3(x, y, z);
	}
}
