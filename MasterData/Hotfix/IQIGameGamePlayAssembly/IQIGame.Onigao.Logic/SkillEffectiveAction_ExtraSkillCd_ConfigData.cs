using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_ExtraSkillCd_ConfigData : SkillCustomConfig
{
	public SkillEffectiveAction_ParamNum skillId;

	public ESkillType skillType;

	public SkillEffectiveAction_ParamNum extraCd;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(skillId);
		_buf.WriteInt((int)skillType);
		_buf.SerializeObject(extraCd);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		skillId = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		skillType = (ESkillType)_buf.ReadInt();
		extraCd = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		OnDeSerialize(_buf);
	}
}
