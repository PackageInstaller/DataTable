using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_RepalceSkillType_ConfigData : SkillCustomConfig
{
	public int skillType;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(skillType);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		skillType = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
