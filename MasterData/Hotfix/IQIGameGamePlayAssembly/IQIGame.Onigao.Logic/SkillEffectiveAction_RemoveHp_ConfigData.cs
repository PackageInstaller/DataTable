using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_RemoveHp_ConfigData : SkillCustomConfig
{
	public SkillEffectiveAction_ParamNum damage;

	public bool checkDead;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(damage);
		_buf.WriteBool(checkDead);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		damage = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		checkDead = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
