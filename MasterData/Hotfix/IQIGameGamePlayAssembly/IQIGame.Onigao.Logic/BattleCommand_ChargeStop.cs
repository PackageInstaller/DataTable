using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_ChargeStop : BaseBattleCommand
{
	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		OnDeSerialize(_buf);
	}
}
