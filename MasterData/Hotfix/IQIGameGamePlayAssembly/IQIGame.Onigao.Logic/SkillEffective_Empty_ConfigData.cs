using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Empty_ConfigData : SkillCustomConfig
{
	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		OnDeSerialize(_buf);
	}
}
