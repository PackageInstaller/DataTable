using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_DamageTempModify_ConfigData : SkillCustomConfig
{
	public FormulaConfig damageModify;

	public FormulaConfig hurtModify;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(damageModify);
		_buf.SerializeObject(hurtModify);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		damageModify = _buf.DeSerializeObject<FormulaConfig>();
		hurtModify = _buf.DeSerializeObject<FormulaConfig>();
		OnDeSerialize(_buf);
	}
}
