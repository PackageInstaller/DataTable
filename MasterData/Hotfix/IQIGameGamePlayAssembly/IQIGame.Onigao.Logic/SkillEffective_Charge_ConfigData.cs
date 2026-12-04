using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_Charge_ConfigData : SkillCustomConfig
{
	public int chargeDuration;

	public int castSkill;

	public string chargePrefab;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(chargeDuration);
		_buf.WriteInt(castSkill);
		_buf.WriteString(chargePrefab);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		chargeDuration = _buf.ReadInt();
		castSkill = _buf.ReadInt();
		chargePrefab = _buf.ReadString();
		OnDeSerialize(_buf);
	}
}
