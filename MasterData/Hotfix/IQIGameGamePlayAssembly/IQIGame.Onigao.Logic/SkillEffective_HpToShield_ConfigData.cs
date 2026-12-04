using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.Logic;

public class SkillEffective_HpToShield_ConfigData : SkillCustomConfig
{
	public int hpFormula;

	public long shieldRate;

	public int shieldBuffID;

	public override void Serialize(ByteBuf _buf)
	{
		base.Serialize(_buf);
		_buf.WriteInt(hpFormula);
		_buf.WriteLong(shieldRate);
		_buf.WriteInt(shieldBuffID);
		OnSerialize(_buf);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		base.DeSerialize(_buf);
		hpFormula = _buf.ReadInt();
		shieldRate = _buf.ReadLong();
		shieldBuffID = _buf.ReadInt();
		OnDeSerialize(_buf);
	}
}
