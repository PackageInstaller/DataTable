using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_DamageRedirection_ConfigData : SkillCustomConfig
{
	public FormulaConfig redirection;

	public FormulaConfig damage;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(redirection);
		_buf.SerializeObject(damage);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		redirection = _buf.DeSerializeObject<FormulaConfig>();
		damage = _buf.DeSerializeObject<FormulaConfig>();
		OnDeSerialize(_buf);
	}
}
