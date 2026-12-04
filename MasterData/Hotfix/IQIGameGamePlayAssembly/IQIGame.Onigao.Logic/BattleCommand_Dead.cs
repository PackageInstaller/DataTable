using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_Dead : BaseBattleCommand
{
	public long attacker;

	public int deadState;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_long(attacker);
		_buf.Write_int(deadState);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		attacker = _buf.Read_long();
		deadState = _buf.Read_int();
		OnDeSerialize(_buf);
	}
}
