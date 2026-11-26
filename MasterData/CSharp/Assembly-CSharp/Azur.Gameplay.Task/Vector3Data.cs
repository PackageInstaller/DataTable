using ProtoBuf;
using UnityEngine;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class Vector3Data
{
	[ProtoMember(520001)]
	public float x { get; set; }

	[ProtoMember(520002)]
	public float y { get; set; }

	[ProtoMember(520003)]
	public float z { get; set; }

	public Vector3 ToVector3()
	{
		return new Vector3(x, y, z);
	}

	public static implicit operator Vector3(Vector3Data data)
	{
		return data.ToVector3();
	}

	public static implicit operator Vector3Data(Vector3 vec)
	{
		return new Vector3Data
		{
			x = vec.x,
			y = vec.y,
			z = vec.z
		};
	}
}
