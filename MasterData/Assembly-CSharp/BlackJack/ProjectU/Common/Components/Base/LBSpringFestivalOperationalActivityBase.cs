using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBSpringFestivalOperationalActivityBase : LBOperationalActivityBase, ILBSpringFestivalOperationalBase, ILBOperationalActivityBase
{
	private readonly SpringFestivalActivityInfo _0024klb;

	public LBSpringFestivalOperationalActivityBase(OperationalActivityInfoBase _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024klb = _1 as SpringFestivalActivityInfo;
	}

	public int _0024fde()
	{
		if (m_config.OperationalActivityParms.Count > 0)
		{
			return m_config.OperationalActivityParms.get_Item(0).P2;
		}
		return 0;
	}

	public int _0024Fde()
	{
		return _0024klb.DecorateHouseInfo.FestiveValue;
	}

	public int _0024gde()
	{
		return _0024klb.DecorateHouseInfo.FestiveLevel;
	}

	public bool _0024Gde()
	{
		return _0024klb.PrayerInfo.IsPrayerBoxRewarded;
	}

	public bool _0024hde(int _1)
	{
		return _0024klb.PrayerInfo.AcceptedMissions.ContainsKey(_1);
	}

	public List<int> _0024Hde()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		Dictionary<int, ConfigDataSpringFestivalPrayer> allConfig = ConfigDataSpringFestivalPrayer.GetAllConfig(_0024fde());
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
			if (m_env._0024ODe(item3))
			{
				list.Add(item3);
			}
		}
		return list;
	}

	public int _0024ide()
	{
		return ConfigDataSpringFestivalPrayer.GetMaxCount(_0024fde());
	}

	public bool _0024Ide(out int _1)
	{
		if (_0024Hde().Count < _0024ide())
		{
			_1 = 6936;
			return false;
		}
		if (_0024Gde())
		{
			_1 = 6935;
			return false;
		}
		_1 = 0;
		return true;
	}

	public IEnumerable<int> _0024jde()
	{
		Dictionary<int, List<int>> acceptedMissions = _0024klb.PrayerInfo.AcceptedMissions;
		List<int> list = new List<int>();
		if (_0024klb.PrayerInfo.AcceptedMissions.Count == 0)
		{
			return list;
		}
		List<int> list2 = _0024klb.PrayerInfo.AcceptedMissions.Keys.ToList();
		list2.Sort();
		foreach (int item in list2)
		{
			list.AddRange(acceptedMissions.get_Item(item));
		}
		return list;
	}
}
