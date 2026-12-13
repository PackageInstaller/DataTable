using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharacterInnerPowerInfo
{
	public Dictionary<InnerPowerBranch, int> Branch2Level = new Dictionary<InnerPowerBranch, int>(new InnerPowerBranchComparer());

	[CompilerGenerated]
	private int _0024QCA;

	public CharacterInnerForceInfo InnerForceInfo = new CharacterInnerForceInfo();

	public int UseCommonPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024QCA;
		}
		[CompilerGenerated]
		set
		{
			_0024QCA = value;
		}
	}

	public static CharacterInnerPowerInfo _0024Ugb(int _1)
	{
		CharacterInnerPowerInfo characterInnerPowerInfo = new CharacterInnerPowerInfo();
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1);
		if (configDataInnerPowerInfo != null)
		{
			int needCharLevel = configDataInnerPowerInfo.AwakenUnit.NeedCharLevel;
			characterInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Main, _0024Vgb(configDataInnerPowerInfo.Branch2Units.get_Item(InnerPowerBranch.InnerPowerBranch_Main), needCharLevel));
			characterInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support1, _0024Vgb(configDataInnerPowerInfo.Branch2Units.get_Item(InnerPowerBranch.InnerPowerBranch_Support1)));
			characterInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support2, _0024Vgb(configDataInnerPowerInfo.Branch2Units.get_Item(InnerPowerBranch.InnerPowerBranch_Support2)));
		}
		else
		{
			characterInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Main, 0);
			characterInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support1, 0);
			characterInnerPowerInfo.Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support2, 0);
		}
		characterInnerPowerInfo.InnerForceInfo = CharacterInnerForceInfo._0024zIb(_1);
		return characterInnerPowerInfo;
	}

	public static CharacterInnerPowerInfo _0024vgb(CharInstanceInnerPowerInfo _1)
	{
		CharacterInnerPowerInfo characterInnerPowerInfo = new CharacterInnerPowerInfo();
		foreach (KeyValuePair<InnerPowerBranch, int> item in _1.Branch2Level)
		{
			characterInnerPowerInfo.Branch2Level.set_Item(item.Key, item.Value);
		}
		characterInnerPowerInfo.InnerForceInfo = CharacterInnerForceInfo._0024ZIb(_1.InnerForceInfo);
		return characterInnerPowerInfo;
	}

	private static int _0024Vgb(List<ConfigDataInnerPowerUnitInfo> _1, int _1 = 0)
	{
		if (_1 == null || _1.Count == 0)
		{
			return _1;
		}
		int maxLevel = _1;
		_1.ForEach((ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo) =>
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

	public void _0024wgb()
	{
		InnerForceInfo._0024ajb();
	}

	public CharacterInnerPowerInfo _0024Wgb()
	{
		CharacterInnerPowerInfo characterInnerPowerInfo = new CharacterInnerPowerInfo();
		characterInnerPowerInfo.UseCommonPoint = UseCommonPoint;
		foreach (KeyValuePair<InnerPowerBranch, int> item in Branch2Level)
		{
			characterInnerPowerInfo.Branch2Level.set_Item(item.Key, item.Value);
		}
		characterInnerPowerInfo.InnerForceInfo = InnerForceInfo._0024Ajb();
		return characterInnerPowerInfo;
	}

	public override string ToString()
	{
		return $"Main:{Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Main)} Support1:{Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support1)} Support2:{Branch2Level.get_Item(InnerPowerBranch.InnerPowerBranch_Support2)} InnerForceInfo:{InnerForceInfo}";
	}
}
