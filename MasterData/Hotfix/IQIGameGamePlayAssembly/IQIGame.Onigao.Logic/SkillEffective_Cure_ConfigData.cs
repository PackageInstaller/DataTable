using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Cure_ConfigData : SkillCustomConfig
{
	public int cureFormula;

	public int critFormula;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(cureFormula);
		_buf.WriteInt(critFormula);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		cureFormula = _buf.ReadInt();
		critFormula = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
