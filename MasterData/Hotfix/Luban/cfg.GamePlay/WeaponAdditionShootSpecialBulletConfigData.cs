using Luban.Serialization;

namespace cfg.GamePlay;

public sealed class WeaponAdditionShootSpecialBulletConfigData : AdditionFireLogicConfigData
{
	public readonly int Key;

	public readonly float SpecialShootInterval;

	public readonly int SpecialShootBulletId;

	public const int __ID__ = 680762984;

	public WeaponAdditionShootSpecialBulletConfigData(ByteBuf _buf)
		: base(_buf)
	{
		Key = _buf.ReadInt();
		SpecialShootInterval = _buf.ReadFloat();
		SpecialShootBulletId = _buf.ReadInt();
	}

	public static WeaponAdditionShootSpecialBulletConfigData DeserializeWeaponAdditionShootSpecialBulletConfigData(ByteBuf _buf)
	{
		return new WeaponAdditionShootSpecialBulletConfigData(_buf);
	}

	public override int GetTypeId()
	{
		return 680762984;
	}

	public override void ResolveRef(Tables tables)
	{
		base.ResolveRef(tables);
	}

	public override string ToString()
	{
		return "{ Key:" + Key + ",SpecialShootInterval:" + SpecialShootInterval + ",SpecialShootBulletId:" + SpecialShootBulletId + ",}";
	}
}
