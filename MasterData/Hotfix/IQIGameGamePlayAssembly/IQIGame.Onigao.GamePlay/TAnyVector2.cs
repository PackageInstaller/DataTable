using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public sealed class TAnyVector2 : TAnyVal<LVector2>
{
	public TAnyVector2(LVector2 v)
		: base(v)
	{
	}

	public TAnyVector2()
	{
	}

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_long(value._x);
		_buf.Write_long(value._y);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		value = new LVector2(new LFloat(isUseRawVal: true, _buf.Read_long()), new LFloat(isUseRawVal: true, _buf.Read_long()));
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
