using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_Damage_ConfigData : SkillCustomConfig
{
	public SkillEffectiveAction_ParamBool hit;

	public SkillEffectiveAction_ParamBool crit;

	public SkillEffectiveAction_ParamNum damage;

	public bool checkDead;

	public EDamageFrom damageFrom;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(hit);
		_buf.SerializeObject(crit);
		_buf.SerializeObject(damage);
		_buf.WriteBool(checkDead);
		_buf.WriteInt((int)damageFrom);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		hit = _buf.DeSerializeObject<SkillEffectiveAction_ParamBool>();
		crit = _buf.DeSerializeObject<SkillEffectiveAction_ParamBool>();
		damage = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		checkDead = _buf.ReadBool();
		damageFrom = (EDamageFrom)_buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
