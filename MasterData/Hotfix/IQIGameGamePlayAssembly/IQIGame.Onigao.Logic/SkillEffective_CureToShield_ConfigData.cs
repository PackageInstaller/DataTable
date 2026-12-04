using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_CureToShield_ConfigData : SkillCustomConfig
{
	public int cureFormula;

	public long shieldRate;

	public int shieldDuration;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(cureFormula);
		_buf.WriteLong(shieldRate);
		_buf.WriteInt(shieldDuration);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		cureFormula = _buf.ReadInt();
		shieldRate = _buf.ReadLong();
		shieldDuration = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
