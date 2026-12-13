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

	public WeaponInstanceInfo(int _1)
	{
		CharId = _1;
		EnhanceLevel = 1;
		WeaponId = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1)?.WeaponId ?? ConfigDataCharacterBaseInfo.Empty.WeaponId;
	}

	public WeaponInstanceInfo(WeaponInstanceInfo _1)
	{
		CharId = _1.CharId;
		WeaponId = _1.WeaponId;
		EnhanceLevel = _1.EnhanceLevel;
		Grade = _1.Grade;
		for (int i = 0; i < _1.SoulItemInfos.Length; i++)
		{
			SoulItemInfos[i] = _1.SoulItemInfos[i];
		}
		if (_1.OutSideEnhance != null)
		{
			OutSideEnhance = _1.OutSideEnhance._0024uFb();
		}
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is WeaponInstanceInfo weaponInstanceInfo))
		{
			return false;
		}
		if (CharId != weaponInstanceInfo.CharId || WeaponId != weaponInstanceInfo.WeaponId || EnhanceLevel != weaponInstanceInfo.EnhanceLevel || Grade != weaponInstanceInfo.Grade)
		{
			DebugUtility._0024rdb("WeaponInstanceInfo::Equals CharId:{0} = dest.CharId:{1} || WeaponId:{2} != dest.WeaponId:{3} || EnhanceLevel:{4} != dest.EnhanceLevel:{5} || Grade:{6} != dest.Grade:{7}", CharId, weaponInstanceInfo.CharId, WeaponId, weaponInstanceInfo.WeaponId, EnhanceLevel, weaponInstanceInfo.EnhanceLevel, Grade, weaponInstanceInfo.Grade);
			return false;
		}
		if (!CollectionComparer._0024Pdb(SoulItemInfos, weaponInstanceInfo.SoulItemInfos))
		{
			DebugUtility._0024rdb("WeaponInstanceInfo::Equals CollectionComparer.CheckEqual(SoulItemInfos, dest.SoulItemInfos)");
			_0024UFb(SoulItemInfos, "SoulItemInfos");
			_0024UFb(weaponInstanceInfo.SoulItemInfos, "dest.SoulItemInfos");
			return false;
		}
		if (OutSideEnhance != null)
		{
			if (!OutSideEnhance.Equals(weaponInstanceInfo.OutSideEnhance))
			{
				DebugUtility._0024rdb("WeaponInstanceInfo::Equals OutSideEnhance.Equals failed");
				return false;
			}
		}
		else if (weaponInstanceInfo.OutSideEnhance != null)
		{
			DebugUtility._0024rdb("WeaponInstanceInfo::Equals OutSideEnhance.Equals failed");
			return false;
		}
		return true;
	}

	private void _0024UFb(SoulItemInfo[] _1, string _1)
	{
		if (SoulItemInfos == null || _1.Length == 0)
		{
			return;
		}
		for (int i = 0; i < _1.Length; i++)
		{
			if (_1[i] != null)
			{
				DebugUtility._0024rdb(_1 + ".[{0}]:{1}", i, _1[i].ToString());
			}
		}
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public WeaponInstanceInfo _0024vFb()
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
				weaponInstanceInfo.SoulItemInfos[i] = (SoulItemInfo)SoulItemInfos[i]._0024dhd();
			}
		}
		if (OutSideEnhance != null)
		{
			weaponInstanceInfo.OutSideEnhance = OutSideEnhance._0024uFb();
		}
		return weaponInstanceInfo;
	}
}
