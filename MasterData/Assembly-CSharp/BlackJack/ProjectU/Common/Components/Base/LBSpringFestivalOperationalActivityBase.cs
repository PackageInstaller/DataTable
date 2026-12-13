using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBSpringFestivalOperationalActivityBase : LBOperationalActivityBase, ILBSpringFestivalOperationalBase, ILBOperationalActivityBase
{
	private readonly SpringFestivalActivityInfo _0024KNb;

	public LBSpringFestivalOperationalActivityBase(OperationalActivityInfoBase _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024KNb = _1 as SpringFestivalActivityInfo;
	}

	public int _0024rje()
	{
		if (m_config.OperationalActivityParms.Count > 0)
		{
			return m_config.OperationalActivityParms.get_Item(0).P2;
		}
		return 0;
	}

	public int _0024Rje()
	{
		return _0024KNb.DecorateHouseInfo.FestiveValue;
	}

	public int _0024sje()
	{
		return _0024KNb.DecorateHouseInfo.FestiveLevel;
	}

	public bool _0024Sje()
	{
		return _0024KNb.PrayerInfo.IsPrayerBoxRewarded;
	}

	public bool _0024tje(int _1)
	{
		return _0024KNb.PrayerInfo.AcceptedMissions.ContainsKey(_1);
	}

	public List<int> _0024Tje()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		Dictionary<int, ConfigDataSpringFestivalPrayer> allConfig = ConfigDataSpringFestivalPrayer.GetAllConfig(_0024rje());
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
			if (m_env._0024Ake(item3))
			{
				list.Add(item3);
			}
		}
		return list;
	}

	public int _0024uje()
	{
		return ConfigDataSpringFestivalPrayer.GetMaxCount(_0024rje());
	}

	public bool _0024Uje(out int _1)
	{
		if (_0024Tje().Count < _0024uje())
		{
			_1 = 6936;
			return false;
		}
		if (_0024Sje())
		{
			_1 = 6935;
			return false;
		}
		_1 = 0;
		return true;
	}

	public IEnumerable<int> _0024vje()
	{
		Dictionary<int, List<int>> acceptedMissions = _0024KNb.PrayerInfo.AcceptedMissions;
		List<int> list = new List<int>();
		if (_0024KNb.PrayerInfo.AcceptedMissions.Count == 0)
		{
			return list;
		}
		List<int> list2 = _0024KNb.PrayerInfo.AcceptedMissions.Keys.ToList();
		list2.Sort();
		foreach (int item in list2)
		{
			list.AddRange(acceptedMissions.get_Item(item));
		}
		return list;
	}
}
