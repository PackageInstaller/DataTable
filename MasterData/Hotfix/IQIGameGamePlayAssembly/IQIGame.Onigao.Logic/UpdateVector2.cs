using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using LFloatMath.Math;

namespace IQIGame.Onigao.Logic;

public class UpdateVector2 : ISerializeCustomPOD
{
	private long x;

	private long y;

	public void Serialize(SOutputStream _buf)
	{
		_buf.Write_long(x);
		_buf.Write_long(y);
	}

	public void DeSerialize(SInputStream _buf)
	{
		x = _buf.Read_long();
		y = _buf.Read_long();
	}

	public LVector2 ToLVector()
	{
		return new LVector2(new LFloat(isUseRawVal: true, x), new LFloat(isUseRawVal: true, y));
	}

	public static UpdateVector2 Create(LVector2 v2)
	{
		return new UpdateVector2
		{
			x = v2.x._val,
			y = v2.y._val
		};
	}
}
