using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_InsertSkill_ConfigData : SkillCustomConfig
{
	public SkillEffectiveAction_ParamNum skillID;

	public ESkillType skillType;

	public bool skipWithoutTarget;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(skillID);
		_buf.WriteInt((int)skillType);
		_buf.WriteBool(skipWithoutTarget);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		skillID = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		skillType = (ESkillType)_buf.ReadInt();
		skipWithoutTarget = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
