using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_CustomProperty : BaseBattleCommand
{
	public int key;

	public int valueType;

	public TAny value;

	protected override void OnDeSerialize(SInputStream _buf)
	{
		base.OnDeSerialize(_buf);
		value = TAnyHelper.NewAny((ETAnyType)valueType);
		value.DeSerialize(_buf);
	}

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(key);
		_buf.Write_int(valueType);
		value.Serialize(_buf);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		key = _buf.Read_int();
		valueType = _buf.Read_int();
		OnDeSerialize(_buf);
	}
}
