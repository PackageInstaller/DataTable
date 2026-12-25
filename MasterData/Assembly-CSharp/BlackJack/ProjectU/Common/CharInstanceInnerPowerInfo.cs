using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharInstanceInnerPowerInfo
{
	public Dictionary<InnerPowerBranch, int> Branch2Level = new Dictionary<InnerPowerBranch, int>(new InnerPowerBranchComparer());

	public CharInstanceInnerForceInfo InnerForceInfo = new CharInstanceInnerForceInfo();

	public CharInstanceInnerPowerInfo()
	{
		Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Main, 0);
		Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support1, 0);
		Branch2Level.set_Item(InnerPowerBranch.InnerPowerBranch_Support2, 0);
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is CharInstanceInnerPowerInfo charInstanceInnerPowerInfo))
		{
			return false;
		}
		if (charInstanceInnerPowerInfo.Branch2Level.Count != Branch2Level.Count)
		{
			DebugUtility._0024WDb("CharInstanceInnerPowerInfo::Equals Branch2Level.Count:{0} other.Branch2Level.Count:{1}", Branch2Level.Count, charInstanceInnerPowerInfo.Branch2Level.Count);
			return false;
		}
		foreach (KeyValuePair<InnerPowerBranch, int> item in Branch2Level)
		{
			if (!charInstanceInnerPowerInfo.Branch2Level.ContainsKey(item.Key))
			{
				DebugUtility._0024WDb("CharInstanceInnerPowerInfo::Equals !other.Branch2Level.ContainsKey(branch.Key)");
				return false;
			}
			if (charInstanceInnerPowerInfo.Branch2Level.get_Item(item.Key) != item.Value)
			{
				DebugUtility._0024WDb("CharInstanceInnerPowerInfo::Equals breach{0} this:{1} other:{2}", item.Key, item.Value, charInstanceInnerPowerInfo.Branch2Level.get_Item(item.Key));
				return false;
			}
		}
		if (!InnerForceInfo.Equals(charInstanceInnerPowerInfo.InnerForceInfo))
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public CharInstanceInnerPowerInfo _0024cGb()
	{
		CharInstanceInnerPowerInfo charInstanceInnerPowerInfo = new CharInstanceInnerPowerInfo();
		foreach (KeyValuePair<InnerPowerBranch, int> item in Branch2Level)
		{
			charInstanceInnerPowerInfo.Branch2Level.set_Item(item.Key, item.Value);
		}
		charInstanceInnerPowerInfo.InnerForceInfo = InnerForceInfo._0024CGb();
		return charInstanceInnerPowerInfo;
	}
}
