using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBSpringFestivalOperationalActivityBase : LBOperationalActivityBase, ILBSpringFestivalOperationalBase, ILBOperationalActivityBase
{
	private readonly SpringFestivalActivityInfo _0024iob;

	public LBSpringFestivalOperationalActivityBase(OperationalActivityInfoBase p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		_0024iob = p1 as SpringFestivalActivityInfo;
	}

	public int _0024gKe()
	{
		if (m_config.OperationalActivityParms.Count > 0)
		{
			return m_config.OperationalActivityParms.get_Item(0).P2;
		}
		return 0;
	}

	public int _0024GKe()
	{
		return _0024iob.DecorateHouseInfo.FestiveValue;
	}

	public int _0024hKe()
	{
		return _0024iob.DecorateHouseInfo.FestiveLevel;
	}

	public bool _0024HKe()
	{
		return _0024iob.PrayerInfo.IsPrayerBoxRewarded;
	}

	public bool _0024iKe(int p1)
	{
		return _0024iob.PrayerInfo.AcceptedMissions.ContainsKey(p1);
	}

	public List<int> _0024IKe()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		Dictionary<int, ConfigDataSpringFestivalPrayer> allConfig = ConfigDataSpringFestivalPrayer.GetAllConfig(_0024gKe());
		if (allConfig == null)
		{
			return list;
		}
		foreach (KeyValuePair<int, ConfigDataSpringFestivalPrayer> item in allConfig)
		{
			foreach (int item2 in item.Value.MissionIdPool)
			{
				if (!list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		foreach (int item3 in list2)
		{
			if (m_env._0024Ple(item3))
			{
				list.Add(item3);
			}
		}
		return list;
	}

	public int _0024jKe()
	{
		return ConfigDataSpringFestivalPrayer.GetMaxCount(_0024gKe());
	}

	public bool _0024JKe(out int p1)
	{
		if (_0024IKe().Count < _0024jKe())
		{
			p1 = 6936;
			return false;
		}
		if (_0024HKe())
		{
			p1 = 6935;
			return false;
		}
		p1 = 0;
		return true;
	}

	public IEnumerable<int> _0024kKe()
	{
		Dictionary<int, List<int>> acceptedMissions = _0024iob.PrayerInfo.AcceptedMissions;
		List<int> list = new List<int>();
		if (_0024iob.PrayerInfo.AcceptedMissions.Count == 0)
		{
			return list;
		}
		List<int> list2 = _0024iob.PrayerInfo.AcceptedMissions.Keys.ToList();
		list2.Sort();
		foreach (int item in list2)
		{
			list.AddRange(acceptedMissions.get_Item(item));
		}
		return list;
	}
}
