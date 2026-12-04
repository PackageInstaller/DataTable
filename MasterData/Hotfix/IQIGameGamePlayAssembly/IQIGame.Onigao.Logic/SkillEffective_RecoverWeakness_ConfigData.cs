using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_RecoverWeakness_ConfigData : SkillCustomConfig
{
	public FormulaConfig recover;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(recover);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		recover = _buf.DeSerializeObject<FormulaConfig>();
		OnDeSerialize(_buf);
	}
}
