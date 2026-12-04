using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_ExtraDamage_ConfigData : SkillCustomConfig
{
	public int damageFormula;

	public bool checkDead;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(damageFormula);
		_buf.WriteBool(checkDead);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		damageFormula = _buf.ReadInt();
		checkDead = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
