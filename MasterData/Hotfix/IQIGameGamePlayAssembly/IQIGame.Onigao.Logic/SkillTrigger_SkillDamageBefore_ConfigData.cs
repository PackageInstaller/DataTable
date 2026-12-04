using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_SkillDamageBefore_ConfigData : SkillCustomConfig
{
	public int attackerRelation;

	public EWorldDirection attackerDirection;

	public int defenderRelation;

	public EWorldDirection defenderDirection;

	public int skillType;

	public int damageType;

	public int damageFrom;

	public int skillTag;

	public bool selectDefender;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(attackerRelation);
		_buf.WriteInt((int)attackerDirection);
		_buf.WriteInt(defenderRelation);
		_buf.WriteInt((int)defenderDirection);
		_buf.WriteInt(skillType);
		_buf.WriteInt(damageType);
		_buf.WriteInt(damageFrom);
		_buf.WriteInt(skillTag);
		_buf.WriteBool(selectDefender);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		attackerRelation = _buf.ReadInt();
		attackerDirection = (EWorldDirection)_buf.ReadInt();
		defenderRelation = _buf.ReadInt();
		defenderDirection = (EWorldDirection)_buf.ReadInt();
		skillType = _buf.ReadInt();
		damageType = _buf.ReadInt();
		damageFrom = _buf.ReadInt();
		skillTag = _buf.ReadInt();
		selectDefender = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
