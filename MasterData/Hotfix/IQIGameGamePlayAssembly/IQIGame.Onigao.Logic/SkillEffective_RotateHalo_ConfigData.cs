using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_RotateHalo_ConfigData : SkillCustomConfig
{
	public FormulaConfig buffID;

	public FormulaConfig targetAngle;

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
		buffID = _buf.DeSerializeObject<FormulaConfig>();
		targetAngle = _buf.DeSerializeObject<FormulaConfig>();
		OnDeSerialize(_buf);
	}
}
