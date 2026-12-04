using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_AttrChange : BaseBattleCommand
{
	public int attrType;

	public int addType;

	public int value;

	public bool add;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(attrType);
		_buf.Write_int(addType);
		_buf.Write_int(value);
		_buf.Write_boolean(add);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		attrType = _buf.Read_int();
		addType = _buf.Read_int();
		value = _buf.Read_int();
		add = _buf.Read_boolean();
		OnDeSerialize(_buf);
	}
}
