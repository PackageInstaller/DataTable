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

	public static WeaponInfo BuildMaxed(int p1)
	{
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		return new WeaponInfo(p1)
		{
			EnhanceLevel = ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv,
			Grade = configDataCharacterBaseInfo.Weapon.GradeMax
		};
	}

	public WeaponInfo()
	{
	}

	public WeaponInfo(int p1, bool p2 = false)
	{
		CharacterId = p1;
		EnhanceLevel = 1;
		Grade = 0;
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		if (configDataCharacterBaseInfo != null)
		{
			WeaponId = configDataCharacterBaseInfo.WeaponId;
			Config = ConfigDataLoader.Instance.GetConfigDataCharacterWeaponInfo(WeaponId);
		}
		else if (!p2)
		{
			throw new NullReferenceException($"can find character:{p1} CharacterBaseInfo");
		}
		SoulStoneInstanceIds = new long[3];
		OutSideEnhance = null;
	}

	public WeaponInfo(WeaponInfo p1)
	{
		CharacterId = p1.CharacterId;
		EnhanceLevel = p1.EnhanceLevel;
		Grade = p1.Grade;
		WeaponId = p1.WeaponId;
		SoulStoneInstanceIds = new long[3];
		for (int i = 0; i < p1.SoulStoneInstanceIds.Length; i++)
		{
			SoulStoneInstanceIds[i] = p1.SoulStoneInstanceIds[i];
		}
		if (p1.OutSideEnhance != null)
		{
			OutSideEnhance = p1.OutSideEnhance.Copy();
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

	public static WeaponInfo BuildFromInstance(WeaponInstanceInfo p1)
	{
		WeaponInfo weaponInfo = new WeaponInfo(p1.CharId);
		weaponInfo.WeaponId = p1.WeaponId;
		weaponInfo.EnhanceLevel = p1.EnhanceLevel;
		weaponInfo.Grade = p1.Grade;
		for (int i = 0; i < p1.SoulItemInfos.Length; i++)
		{
			SoulItemInfo soulItemInfo = p1.SoulItemInfos[i];
			if (soulItemInfo != null)
			{
				weaponInfo.SoulStoneInstanceIds[i] = soulItemInfo.InstanceId;
			}
		}
		if (p1.OutSideEnhance != null)
		{
			weaponInfo.OutSideEnhance = WeaponOutSideEnhanceInfo.BuildFromInstance(p1.OutSideEnhance);
		}
		return weaponInfo;
	}
}
