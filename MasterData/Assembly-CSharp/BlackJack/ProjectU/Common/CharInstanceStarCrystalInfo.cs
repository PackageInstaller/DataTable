using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharInstanceStarCrystalInfo
{
	public Dictionary<int, int> StarCrystalSlot = new Dictionary<int, int>();

	public CharInstanceStarCrystalInfo()
	{
	}

	public CharInstanceStarCrystalInfo(int _1)
	{
		foreach (int item in ConfigDataLoader.Instance.GetStarCrystalSlotIdListByCharId(_1))
		{
			StarCrystalSlot.set_Item(item, 0);
		}
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is CharInstanceStarCrystalInfo charInstanceStarCrystalInfo))
		{
			return false;
		}
		if (charInstanceStarCrystalInfo.StarCrystalSlot.Count != StarCrystalSlot.Count)
		{
			DebugUtility._0024rdb("CharInstanceStarCrystalInfo::Equals StarCrystalSlot.Count:{0} other.StarCrystalSlot.Count:{1}", StarCrystalSlot.Count, charInstanceStarCrystalInfo.StarCrystalSlot.Count);
			return false;
		}
		foreach (KeyValuePair<int, int> item in StarCrystalSlot)
		{
			if (!charInstanceStarCrystalInfo.StarCrystalSlot.ContainsKey(item.Key))
			{
				DebugUtility._0024rdb("CharInstanceStarCrystalInfo::Equals !other.StarCrystalSlot.ContainsKey(slot.Key)");
				return false;
			}
			if (charInstanceStarCrystalInfo.StarCrystalSlot.get_Item(item.Key) != item.Value)
			{
				DebugUtility._0024rdb("CharInstanceStarCrystalInfo::Equals slot{0} this:{1} other:{2}", item.Key, item.Value, charInstanceStarCrystalInfo.StarCrystalSlot.get_Item(item.Key));
				return false;
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public CharInstanceStarCrystalInfo _0024xFb()
	{
		CharInstanceStarCrystalInfo charInstanceStarCrystalInfo = new CharInstanceStarCrystalInfo();
		foreach (KeyValuePair<int, int> item in StarCrystalSlot)
		{
			charInstanceStarCrystalInfo.StarCrystalSlot.Add(item.Key, item.Value);
		}
		return charInstanceStarCrystalInfo;
	}
}
