using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffectiveAction_RotateHalo_ConfigData : SkillCustomConfig
{
	public SkillEffectiveAction_ParamNum buffID;

	public SkillEffectiveAction_ParamNum targetAngle;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.SerializeObject(buffID);
		_buf.SerializeObject(targetAngle);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		buffID = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		targetAngle = _buf.DeSerializeObject<SkillEffectiveAction_ParamNum>();
		OnDeSerialize(_buf);
	}
}
