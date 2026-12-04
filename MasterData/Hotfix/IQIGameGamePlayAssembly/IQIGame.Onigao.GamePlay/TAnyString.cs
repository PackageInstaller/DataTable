using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public sealed class TAnyString : TAnyVal<string>
{
	public TAnyString(string v)
		: base(v)
	{
	}

	public TAnyString()
	{
	}

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_string(value);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		value = _buf.Read_string();
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
