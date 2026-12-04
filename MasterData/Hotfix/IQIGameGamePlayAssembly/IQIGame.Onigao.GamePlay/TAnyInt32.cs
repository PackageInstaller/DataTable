using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public sealed class TAnyInt32 : TAnyVal<int>
{
	public TAnyInt32(int v)
		: base(v)
	{
	}

	public TAnyInt32()
	{
	}

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(value);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		value = _buf.Read_int();
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
