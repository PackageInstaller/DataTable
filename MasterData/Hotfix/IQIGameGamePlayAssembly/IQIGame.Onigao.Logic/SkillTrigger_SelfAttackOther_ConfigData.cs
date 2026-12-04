using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillTrigger_SelfAttackOther_ConfigData : SkillCustomConfig
{
	public bool triggerBySelf;

	public int damageType;

	public int desType;

	public int damageFrom;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteBool(triggerBySelf);
		_buf.WriteInt(damageType);
		_buf.WriteInt(desType);
		_buf.WriteInt(damageFrom);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		triggerBySelf = _buf.ReadBool();
		damageType = _buf.ReadInt();
		desType = _buf.ReadInt();
		damageFrom = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
