using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_TriggerCombo : BaseBattleCommand
{
	public int self;

	public int trigger;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(self);
		_buf.Write_int(trigger);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		self = _buf.Read_int();
		trigger = _buf.Read_int();
		OnDeSerialize(_buf);
	}
}
