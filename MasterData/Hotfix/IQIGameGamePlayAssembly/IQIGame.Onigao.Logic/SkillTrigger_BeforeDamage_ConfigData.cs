using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_BeforeDamage_ConfigData : SkillCustomConfig
{
	public EDamageType damageType;

	public EDamageFrom damageFrom;

	public ESkillType skillType;

	public int skillTag;

	public int attackerRelation;

	public int attackerBuffDesc;

	public int defenderRelation;

	public int defenderBuffDesc;

	public bool selectDefender;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt((int)damageType);
		_buf.WriteInt((int)damageFrom);
		_buf.WriteInt((int)skillType);
		_buf.WriteInt(skillTag);
		_buf.WriteInt(attackerRelation);
		_buf.WriteInt(attackerBuffDesc);
		_buf.WriteInt(defenderRelation);
		_buf.WriteInt(defenderBuffDesc);
		_buf.WriteBool(selectDefender);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		damageType = (EDamageType)_buf.ReadInt();
		damageFrom = (EDamageFrom)_buf.ReadInt();
		skillType = (ESkillType)_buf.ReadInt();
		skillTag = _buf.ReadInt();
		attackerRelation = _buf.ReadInt();
		attackerBuffDesc = _buf.ReadInt();
		defenderRelation = _buf.ReadInt();
		defenderBuffDesc = _buf.ReadInt();
		selectDefender = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
