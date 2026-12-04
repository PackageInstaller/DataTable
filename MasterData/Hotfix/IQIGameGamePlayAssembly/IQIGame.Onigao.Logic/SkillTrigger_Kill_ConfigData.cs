using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_Kill_ConfigData : SkillCustomConfig
{
	public int skillId;

	public ESkillType skillType;

	public EDamageType damageType;

	public ETargetRelation attackerRelation;

	public ETargetRelation defenderRelation;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(skillId);
		_buf.WriteInt((int)skillType);
		_buf.WriteInt((int)damageType);
		_buf.WriteInt((int)attackerRelation);
		_buf.WriteInt((int)defenderRelation);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		skillId = _buf.ReadInt();
		skillType = (ESkillType)_buf.ReadInt();
		damageType = (EDamageType)_buf.ReadInt();
		attackerRelation = (ETargetRelation)_buf.ReadInt();
		defenderRelation = (ETargetRelation)_buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
