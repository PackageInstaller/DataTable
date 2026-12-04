using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_ExtraSkillCd_ConfigData : SkillCustomConfig
{
	public int skillId;

	public ESkillType skillType;

	public int extraCd;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(skillId);
		_buf.WriteInt((int)skillType);
		_buf.WriteInt(extraCd);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		skillId = _buf.ReadInt();
		skillType = (ESkillType)_buf.ReadInt();
		extraCd = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
