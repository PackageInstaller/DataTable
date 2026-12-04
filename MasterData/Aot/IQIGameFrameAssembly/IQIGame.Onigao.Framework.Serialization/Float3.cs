using UnityEngine;

namespace IQIGame.Onigao.Framework.Serialization;

public class Float3 : ISerializeByteBuf
{
	public float x;

	public float y;

	public float z;

	public Float3()
	{
	}

	public Float3(float x, float y, float z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	public Float3(Vector3 vector)
	{
		x = vector.x;
		y = vector.y;
		z = vector.z;
	}

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteFloat(x);
		_buf.WriteFloat(y);
		_buf.WriteFloat(z);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		x = _buf.ReadFloat();
		y = _buf.ReadFloat();
		z = _buf.ReadFloat();
	}
}
