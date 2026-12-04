using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public sealed class TAnyBool : TAnyVal<bool>
{
	public TAnyBool(bool v)
		: base(v)
	{
	}

	public TAnyBool()
	{
	}

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_boolean(value);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		value = _buf.Read_boolean();
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
