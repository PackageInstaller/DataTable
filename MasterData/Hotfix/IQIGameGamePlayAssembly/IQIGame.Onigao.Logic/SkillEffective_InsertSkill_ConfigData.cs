using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_InsertSkill_ConfigData : SkillCustomConfig
{
	public int skillID;

	public ESkillType skillType;

	public bool skipWithoutTarget;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(skillID);
		_buf.WriteInt((int)skillType);
		_buf.WriteBool(skipWithoutTarget);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		skillID = _buf.ReadInt();
		skillType = (ESkillType)_buf.ReadInt();
		skipWithoutTarget = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
