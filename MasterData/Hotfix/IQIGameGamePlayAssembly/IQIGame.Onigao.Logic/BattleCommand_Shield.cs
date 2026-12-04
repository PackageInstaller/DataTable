using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_Shield : BaseBattleCommand
{
	public int shield;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		_buf.Write_int(shield);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		shield = _buf.Read_int();
		OnDeSerialize(_buf);
	}
}
