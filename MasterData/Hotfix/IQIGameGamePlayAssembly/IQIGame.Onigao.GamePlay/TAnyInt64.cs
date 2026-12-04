using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public sealed class TAnyInt64 : TAnyVal<long>
{
	public TAnyInt64(long v)
		: base(v)
	{
	}

	public TAnyInt64()
	{
	}

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_long(value);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		value = _buf.Read_long();
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
