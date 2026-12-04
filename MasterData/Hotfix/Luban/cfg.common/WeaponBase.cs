using Luban.Serialization;

namespace cfg.common;

public sealed class WeaponBase : BeanBase
{
	public readonly int Id;

	public readonly int Name;

	public readonly int CareerName;

	public readonly int BaseDamage;

	public readonly int HudIcon;

	public readonly int? Explain;

	public readonly int ClipAmmoCountRate;

	public readonly int ReloadSpeedRate;

	public readonly int ReloadSpeedRateShow;

	public readonly int WeaponWeaknessDamageRate;

	public readonly int WeaponArmorDamageRate;

	public const int __ID__ = -1331638512;

	public WeaponBase(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		Name = _buf.ReadInt();
		CareerName = _buf.ReadInt();
		BaseDamage = _buf.ReadInt();
		HudIcon = _buf.ReadInt();
		if (_buf.ReadBool())
		{
			Explain = _buf.ReadInt();
		}
		else
		{
			Explain = null;
		}
		ClipAmmoCountRate = _buf.ReadInt();
		ReloadSpeedRate = _buf.ReadInt();
		ReloadSpeedRateShow = _buf.ReadInt();
		WeaponWeaknessDamageRate = _buf.ReadInt();
		WeaponArmorDamageRate = _buf.ReadInt();
	}

	public static WeaponBase DeserializeWeaponBase(ByteBuf _buf)
	{
		return new WeaponBase(_buf);
	}

	public override int GetTypeId()
	{
		return -1331638512;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",name:" + Name + ",careerName:" + CareerName + ",baseDamage:" + BaseDamage + ",hudIcon:" + HudIcon + ",explain:" + Explain + ",ClipAmmoCountRate:" + ClipAmmoCountRate + ",ReloadSpeedRate:" + ReloadSpeedRate + ",ReloadSpeedRateShow:" + ReloadSpeedRateShow + ",WeaponWeaknessDamageRate:" + WeaponWeaknessDamageRate + ",WeaponArmorDamageRate:" + WeaponArmorDamageRate + ",}";
	}
}
