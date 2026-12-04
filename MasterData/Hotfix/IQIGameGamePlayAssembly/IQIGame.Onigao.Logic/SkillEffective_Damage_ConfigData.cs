using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Damage_ConfigData : SkillCustomConfig
{
	public int hitFormula;

	public int critFormula;

	public int damageFormula;

	public bool checkDead;

	public EDamageFrom damageFrom;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(hitFormula);
		_buf.WriteInt(critFormula);
		_buf.WriteInt(damageFormula);
		_buf.WriteBool(checkDead);
		_buf.WriteInt((int)damageFrom);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		hitFormula = _buf.ReadInt();
		critFormula = _buf.ReadInt();
		damageFormula = _buf.ReadInt();
		checkDead = _buf.ReadBool();
		damageFrom = (EDamageFrom)_buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
