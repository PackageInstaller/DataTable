using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_RecoverSp_ConfigData : SkillCustomConfig
{
	public int sp;

	public bool isFormula;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(sp);
		_buf.WriteBool(isFormula);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		sp = _buf.ReadInt();
		isFormula = _buf.ReadBool();
		OnDeSerialize(_buf);
	}
}
