using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterInnerPowerInfo
{
	public Dictionary<InnerPowerBranch, int> Branch2Level = new Dictionary<InnerPowerBranch, int>(new InnerPowerBranchComparer());

	[CompilerGenerated]
	private int _0024LdA;

	public CharacterInnerForceInfo InnerForceInfo = new CharacterInnerForceInfo();

	public int UseCommonPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024LdA;
		}
		[CompilerGenerated]
		set
		{
			_0024LdA = value;
		}
	}

	public static CharacterInnerPowerInfo _0024dhb(int p1)
	{
		CharacterInnerPowerInfo characterInnerPowerInfo = new CharacterInnerPowerInfo();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1);
		if (configDataInnerPowerInfo != null)
		{
			int needCharLevel = configDataInnerPowerInfo.AwakenUnit.NeedCharLevel;
			characterInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Main, _0024ehb(configDataInnerPowerInfo.Branch2Units.get_Item(InnerPowerBranch.InnerPowerBranch_Main), needCharLevel));
			characterInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support1, _0024ehb(configDataInnerPowerInfo.Branch2Units.get_Item(InnerPowerBranch.InnerPowerBranch_Support1)));
			characterInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support2, _0024ehb(configDataInnerPowerInfo.Branch2Units.get_Item(InnerPowerBranch.InnerPowerBranch_Support2)));
		}
		else
		{
			characterInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Main, 0);
			characterInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support1, 0);
			characterInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support2, 0);
		}
		characterInnerPowerInfo.InnerForceInfo = CharacterInnerForceInfo._0024HJb(p1);
		return characterInnerPowerInfo;
	}

	public static CharacterInnerPowerInfo _0024Dhb(CharInstanceInnerPowerInfo p1)
	{
		CharacterInnerPowerInfo characterInnerPowerInfo = new CharacterInnerPowerInfo();
		foreach (KeyValuePair<InnerPowerBranch, int> item in p1.Branch2Level)
		{
			characterInnerPowerInfo.Branch2Level.set_Item(item.Key, item.Value);
		}
		characterInnerPowerInfo.InnerForceInfo = CharacterInnerForceInfo._0024iJb(p1.InnerForceInfo);
		return characterInnerPowerInfo;
	}

	private static int _0024ehb(List<ConfigDataInnerPowerUnitInfo> p1, int p2 = 0)
	{
		if (p1 == null || p1.Count == 0)
		{
			return p2;
		}
		int maxLevel = p2;
		p1.ForEach((ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo) =>
		{
			if (configDataInnerPowerUnitInfo.NeedCharLevel > maxLevel)
			{
				maxLevel = configDataInnerPowerUnitInfo.NeedCharLevel;
			}
		});
		return maxLevel;
	}

	public CharacterInnerPowerInfo()
	{
		Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Main, 0);
		Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support1, 0);
		Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support2, 0);
	}

	public void _0024Ehb()
	{
		InnerForceInfo._0024IJb();
	}

	public CharacterInnerPowerInfo _0024fhb()
	{
		CharacterInnerPowerInfo characterInnerPowerInfo = new CharacterInnerPowerInfo();
		characterInnerPowerInfo.UseCommonPoint = UseCommonPoint;
		foreach (KeyValuePair<InnerPowerBranch, int> item in Branch2Level)
		{
			characterInnerPowerInfo.Branch2Level.set_Item(item.Key, item.Value);
		}
		characterInnerPowerInfo.InnerForceInfo = InnerForceInfo._0024jJb();
		return characterInnerPowerInfo;
	}

	public override string ToString()
	{
		return $"Main:{Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Main)} Support1:{Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support1)} Support2:{Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support2)} InnerForceInfo:{InnerForceInfo}";
	}
}
