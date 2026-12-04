using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_SkillFirstEffectiveTargetSelected_ConfigData : SkillCustomConfig
{
	public int skillType;

	public int relation;

	public bool trigger;

	public int buffTag;

	public int skillTag;

	public EDamageType elementType;

	public int targetRelation;

	public int targetBuffTag;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(skillType);
		_buf.WriteInt(relation);
		_buf.WriteBool(trigger);
		_buf.WriteInt(buffTag);
		_buf.WriteInt(skillTag);
		_buf.WriteInt((int)elementType);
		_buf.WriteInt(targetRelation);
		_buf.WriteInt(targetBuffTag);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		skillType = _buf.ReadInt();
		relation = _buf.ReadInt();
		trigger = _buf.ReadBool();
		buffTag = _buf.ReadInt();
		skillTag = _buf.ReadInt();
		elementType = (EDamageType)_buf.ReadInt();
		targetRelation = _buf.ReadInt();
		targetBuffTag = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
