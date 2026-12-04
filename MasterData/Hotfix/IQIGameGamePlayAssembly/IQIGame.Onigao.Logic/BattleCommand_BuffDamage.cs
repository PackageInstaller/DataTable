using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public sealed class BattleCommand_BuffDamage : BaseBattleCommand
{
	public DamageResponse damage;

	public override void Serialize(SOutputStream _buf)
	{
		base.Serialize(_buf);
		SerializeCustomPODUtil.SerializeObject(_buf, damage);
		OnSerialize(_buf);
	}

	public override void DeSerialize(SInputStream _buf)
	{
		base.DeSerialize(_buf);
		SerializeCustomPODUtil.DeSerializeObject(_buf, ref damage);
		OnDeSerialize(_buf);
	}
}
