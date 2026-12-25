using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class WeaponInstanceInfo
{
	public int CharId;

	public int WeaponId;

	public int EnhanceLevel;

	public int Grade;

	public SoulItemInfo[] SoulItemInfos = new SoulItemInfo[3];

	public WeaponOutSideEnhanceInstanceInfo OutSideEnhance;

	public WeaponInstanceInfo()
	{
	}

	public WeaponInstanceInfo(int p1)
	{
		CharId = p1;
		EnhanceLevel = 1;
		WeaponId = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1)?.WeaponId ?? ConfigDataCharacterBaseInfo.Empty.WeaponId;
	}

	public WeaponInstanceInfo(WeaponInstanceInfo p1)
	{
		CharId = p1.CharId;
		WeaponId = p1.WeaponId;
		EnhanceLevel = p1.EnhanceLevel;
		Grade = p1.Grade;
		for (int i = 0; i < p1.SoulItemInfos.Length; i++)
		{
			SoulItemInfos[i] = p1.SoulItemInfos[i];
		}
		if (p1.OutSideEnhance != null)
		{
			OutSideEnhance = p1.OutSideEnhance._0024aGb();
		}
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is WeaponInstanceInfo weaponInstanceInfo))
		{
			return false;
		}
		if (CharId != weaponInstanceInfo.CharId || WeaponId != weaponInstanceInfo.WeaponId || EnhanceLevel != weaponInstanceInfo.EnhanceLevel || Grade != weaponInstanceInfo.Grade)
		{
			DebugUtility._0024WDb("WeaponInstanceInfo::Equals CharId:{0} = dest.CharId:{1} || WeaponId:{2} != dest.WeaponId:{3} || EnhanceLevel:{4} != dest.EnhanceLevel:{5} || Grade:{6} != dest.Grade:{7}", CharId, weaponInstanceInfo.CharId, WeaponId, weaponInstanceInfo.WeaponId, EnhanceLevel, weaponInstanceInfo.EnhanceLevel, Grade, weaponInstanceInfo.Grade);
			return false;
		}
		if (!CollectionComparer._0024vDb(SoulItemInfos, weaponInstanceInfo.SoulItemInfos))
		{
			DebugUtility._0024WDb("WeaponInstanceInfo::Equals CollectionComparer.CheckEqual(SoulItemInfos, dest.SoulItemInfos)");
			_0024AGb(SoulItemInfos, "SoulItemInfos");
			_0024AGb(weaponInstanceInfo.SoulItemInfos, "dest.SoulItemInfos");
			return false;
		}
		if (OutSideEnhance != null)
		{
			if (!OutSideEnhance.Equals(weaponInstanceInfo.OutSideEnhance))
			{
				DebugUtility._0024WDb("WeaponInstanceInfo::Equals OutSideEnhance.Equals failed");
				return false;
			}
		}
		else if (weaponInstanceInfo.OutSideEnhance != null)
		{
			DebugUtility._0024WDb("WeaponInstanceInfo::Equals OutSideEnhance.Equals failed");
			return false;
		}
		return true;
	}

	private void _0024AGb(SoulItemInfo[] p1, string p2)
	{
		if (SoulItemInfos == null || p1.Length == 0)
		{
			return;
		}
		for (int i = 0; i < p1.Length; i++)
		{
			if (p1[i] != null)
			{
				DebugUtility._0024WDb(p2 + ".[{0}]:{1}", i, p1[i].ToString());
			}
		}
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public WeaponInstanceInfo _0024bGb()
	{
		WeaponInstanceInfo weaponInstanceInfo = new WeaponInstanceInfo();
		weaponInstanceInfo.CharId = CharId;
		weaponInstanceInfo.WeaponId = WeaponId;
		weaponInstanceInfo.EnhanceLevel = EnhanceLevel;
		weaponInstanceInfo.Grade = Grade;
		for (int i = 0; i < SoulItemInfos.Length; i++)
		{
			if (SoulItemInfos[i] != null)
			{
				weaponInstanceInfo.SoulItemInfos[i] = (SoulItemInfo)SoulItemInfos[i]._0024fid();
			}
		}
		if (OutSideEnhance != null)
		{
			weaponInstanceInfo.OutSideEnhance = OutSideEnhance._0024aGb();
		}
		return weaponInstanceInfo;
	}
}
