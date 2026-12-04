using System;
using UnityEngine;

namespace IQIGame.Onigao.Framework.Serialization;

public class Int3 : ISerializeByteBuf
{
	public int x;

	public int y;

	public int z;

	public Int3()
	{
	}

	public Int3(int x, int y, int z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	public Int3(Vector3Int rV3Int)
	{
		x = rV3Int.x;
		y = rV3Int.y;
		z = rV3Int.z;
	}

	public static implicit operator Vector3Int(Int3 int3)
	{
		return new Vector3Int
		{
			x = int3.x,
			y = int3.y,
			z = int3.z
		};
	}

	public static implicit operator Int3(Vector3Int v3)
	{
		return new Int3(v3);
	}

	public Int3(UnityEngine.Vector3Int rV3Int)
	{
		x = rV3Int.x;
		y = rV3Int.y;
		z = rV3Int.z;
	}

	public static implicit operator UnityEngine.Vector3Int(Int3 int3)
	{
		return new UnityEngine.Vector3Int
		{
			x = int3.x,
			y = int3.y,
			z = int3.z
		};
	}

	public static implicit operator Int3(UnityEngine.Vector3Int v3)
	{
		return new Int3(v3);
	}

	public Int3(Vector3 rV3Int)
	{
		x = (int)Math.Round(rV3Int.x);
		y = (int)Math.Round(rV3Int.y);
		z = (int)Math.Round(rV3Int.z);
	}

	public static implicit operator Vector3(Int3 int3)
	{
		return new Vector3
		{
			x = int3.x,
			y = int3.y,
			z = int3.z
		};
	}

	public static implicit operator Int3(Vector3 v3)
	{
		return new Int3(v3);
	}

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(x);
		_buf.WriteInt(y);
		_buf.WriteInt(z);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		x = _buf.ReadInt();
		y = _buf.ReadInt();
		z = _buf.ReadInt();
	}
}
