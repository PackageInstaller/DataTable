using IQIGame.Onigao.Framework.Serialization;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class Vector2Data : ISerializeByteBuf
{
	private LFloat _x;

	private LFloat _y;

	public Vector2Data()
	{
	}

	public Vector2Data(LFloat x, LFloat y)
	{
		_x = x;
		_y = y;
	}

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteLong(_x._val);
		_buf.WriteLong(_y._val);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		_x = new LFloat(isUseRawVal: true, _buf.ReadLong());
		_y = new LFloat(isUseRawVal: true, _buf.ReadLong());
	}

	public LVector2 ToLVector()
	{
		return new LVector2(_x, _y);
	}
}
