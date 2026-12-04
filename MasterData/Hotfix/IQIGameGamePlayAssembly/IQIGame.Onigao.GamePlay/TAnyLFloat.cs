using IQIGame.Onigao.Framework;
using LFloatMath.Math;

namespace IQIGame.Onigao.GamePlay;

public sealed class TAnyLFloat : TAnyVal<LFloat>
{
	public TAnyLFloat(LFloat v)
		: base(v)
	{
	}

	public TAnyLFloat()
	{
	}

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_long(value._val);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		value = new LFloat(isUseRawVal: true, _buf.Read_long());
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
