using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_Attacked_ConfigData : SkillCustomConfig
{
	public int damageType;

	public int damageFrom;

	public int skillType;

	public int skillTag;

	public int attackerRelation;

	public int attackerBuffDesc;

	public int attackerBuff;

	public EWorldDirection attackerDirection;

	public int defenderRelation;

	public int defenderBuffDesc;

	public int defenderBuff;

	public bool selectDefender;

	public EWorldDirection defenderDirection;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(damageType);
		_buf.WriteInt(damageFrom);
		_buf.WriteInt(skillType);
		_buf.WriteInt(skillTag);
		_buf.WriteInt(attackerRelation);
		_buf.WriteInt(attackerBuffDesc);
		_buf.WriteInt(attackerBuff);
		_buf.WriteInt((int)attackerDirection);
		_buf.WriteInt(defenderRelation);
		_buf.WriteInt(defenderBuffDesc);
		_buf.WriteInt(defenderBuff);
		_buf.WriteBool(selectDefender);
		_buf.WriteInt((int)defenderDirection);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		damageType = _buf.ReadInt();
		damageFrom = _buf.ReadInt();
		skillType = _buf.ReadInt();
		skillTag = _buf.ReadInt();
		attackerRelation = _buf.ReadInt();
		attackerBuffDesc = _buf.ReadInt();
		attackerBuff = _buf.ReadInt();
		attackerDirection = (EWorldDirection)_buf.ReadInt();
		defenderRelation = _buf.ReadInt();
		defenderBuffDesc = _buf.ReadInt();
		defenderBuff = _buf.ReadInt();
		selectDefender = _buf.ReadBool();
		defenderDirection = (EWorldDirection)_buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
