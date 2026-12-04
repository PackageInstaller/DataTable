using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public sealed class TAnyVector3 : TAnyVal<LVector3>
{
	public TAnyVector3(LVector3 v)
		: base(v)
	{
	}

	public TAnyVector3()
	{
	}

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_long(value._x);
		_buf.Write_long(value._y);
		_buf.Write_long(value._z);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		value = new LVector3(new LFloat(isUseRawVal: true, _buf.Read_long()), new LFloat(isUseRawVal: true, _buf.Read_long()), new LFloat(isUseRawVal: true, _buf.Read_long()));
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
