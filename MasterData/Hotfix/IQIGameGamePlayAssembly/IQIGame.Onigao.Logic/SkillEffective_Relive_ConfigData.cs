using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Relive_ConfigData : SkillCustomConfig
{
	public int cureFormula;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(cureFormula);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		cureFormula = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
