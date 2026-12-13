using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace ProjectU.LogicComp.DataStruct;

public class WeaponInfo
{
	public long[] SoulStoneInstanceIds;

	public int WeaponId { get; private set; }

	public int CharacterId { get; private set; }

	public int EnhanceLevel { get; set; }

	public int Grade { get; set; }

	public WeaponOutSideEnhanceInfo OutSideEnhance { get; set; }

	public ConfigDataCharacterWeaponInfo Config { get; private set; }

	public static WeaponInfo BuildMaxed(int _1)
	{
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		return new WeaponInfo(_1)
		{
			EnhanceLevel = ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv,
			Grade = configDataCharacterBaseInfo.Weapon.GradeMax
		};
	}

	public WeaponInfo()
	{
	}

	public WeaponInfo(int _1, bool _1 = false)
	{
		CharacterId = _1;
		EnhanceLevel = 1;
		Grade = 0;
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		if (configDataCharacterBaseInfo != null)
		{
			WeaponId = configDataCharacterBaseInfo.WeaponId;
			Config = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(WeaponId);
		}
		else if (!_1)
		{
			throw new NullReferenceException($"can find character:{_1} CharacterBaseInfo");
		}
		SoulStoneInstanceIds = new long[3];
		OutSideEnhance = null;
	}

	public WeaponInfo(WeaponInfo _1)
	{
		CharacterId = _1.CharacterId;
		EnhanceLevel = _1.EnhanceLevel;
		Grade = _1.Grade;
		WeaponId = _1.WeaponId;
		SoulStoneInstanceIds = new long[3];
		for (int i = 0; i < _1.SoulStoneInstanceIds.Length; i++)
		{
			SoulStoneInstanceIds[i] = _1.SoulStoneInstanceIds[i];
		}
		if (_1.OutSideEnhance != null)
		{
			OutSideEnhance = _1.OutSideEnhance.Copy();
		}
	}

	public WeaponInfo Copy()
	{
		WeaponInfo weaponInfo = new WeaponInfo(CharacterId);
		weaponInfo.Grade = Grade;
		weaponInfo.EnhanceLevel = EnhanceLevel;
		for (int i = 0; i < SoulStoneInstanceIds.Length; i++)
		{
			weaponInfo.SoulStoneInstanceIds[i] = SoulStoneInstanceIds[i];
		}
		if (OutSideEnhance != null)
		{
			weaponInfo.OutSideEnhance = OutSideEnhance.Copy();
		}
		return weaponInfo;
	}

	public static WeaponInfo BuildFromInstance(WeaponInstanceInfo _1)
	{
		WeaponInfo weaponInfo = new WeaponInfo(_1.CharId);
		weaponInfo.WeaponId = _1.WeaponId;
		weaponInfo.EnhanceLevel = _1.EnhanceLevel;
		weaponInfo.Grade = _1.Grade;
		for (int i = 0; i < _1.SoulItemInfos.Length; i++)
		{
			SoulItemInfo soulItemInfo = _1.SoulItemInfos[i];
			if (soulItemInfo != null)
			{
				weaponInfo.SoulStoneInstanceIds[i] = soulItemInfo.InstanceId;
			}
		}
		if (_1.OutSideEnhance != null)
		{
			weaponInfo.OutSideEnhance = WeaponOutSideEnhanceInfo.BuildFromInstance(_1.OutSideEnhance);
		}
		return weaponInfo;
	}
}
