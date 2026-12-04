using Luban.Serialization;

namespace cfg.common;

public sealed class DamageConst : BeanBase
{
	public readonly int Id;

	public readonly float BreakArmorValue;

	public readonly float DamageCorrectCoeHighValue;

	public readonly float LargeDistanceAttenuationValue;

	public readonly float LowFinalDamageMultiplierValue;

	public const int __ID__ = -1411085935;

	public DamageConst(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		BreakArmorValue = _buf.ReadFloat();
		DamageCorrectCoeHighValue = _buf.ReadFloat();
		LargeDistanceAttenuationValue = _buf.ReadFloat();
		LowFinalDamageMultiplierValue = _buf.ReadFloat();
	}

	public static DamageConst DeserializeDamageConst(ByteBuf _buf)
	{
		return new DamageConst(_buf);
	}

	public override int GetTypeId()
	{
		return -1411085935;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",BreakArmorValue:" + BreakArmorValue + ",DamageCorrectCoeHighValue:" + DamageCorrectCoeHighValue + ",LargeDistanceAttenuationValue:" + LargeDistanceAttenuationValue + ",LowFinalDamageMultiplierValue:" + LowFinalDamageMultiplierValue + ",}";
	}
}
