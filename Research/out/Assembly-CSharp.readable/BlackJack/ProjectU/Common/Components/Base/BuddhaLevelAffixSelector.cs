using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BuddhaLevelAffixSelector
{
	private int _0024VIb;

	private BuddhaUnitInfo _0024wIb;

	private ConfigDataBuddhaAffixLevelInfo _0024WIb;

	private List<int> _0024xIb = new List<int>();

	private List<int> _0024XIb = new List<int>();

	public BuddhaLevelAffixSelector(int p1, BuddhaUnitInfo p2)
	{
		_0024VIb = p1;
		_0024wIb = p2;
		_0024WIb = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p1);
	}

	public bool _0024BoB(int p1, out int p2)
	{
		if (!_0024foB(p1, p2: true, out p2))
		{
			return false;
		}
		if (!_0024xIb.Contains(p1))
		{
			_0024xIb.Add(p1);
		}
		return true;
	}

	public bool _0024coB(int p1, out int p2)
	{
		if (!_0024foB(p1, p2: false, out p2))
		{
			return false;
		}
		if (!_0024XIb.Contains(p1))
		{
			_0024XIb.Add(p1);
		}
		return true;
	}

	public void _0024CoB(int p1)
	{
		_0024xIb.Remove(p1);
	}

	public void _0024doB(int p1)
	{
		_0024XIb.Remove(p1);
	}

	public int _0024DoB()
	{
		return BuddhaHelper._0024aoB(_0024VIb, _0024XIb);
	}

	public List<int> _0024eoB()
	{
		return _0024xIb;
	}

	public List<int> _0024EoB()
	{
		return _0024XIb;
	}

	public bool _0024foB(int p1, bool p2, out int p3)
	{
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(p1);
		if (configDataBuddhaAffixInfo == null)
		{
			p3 = 8009;
			return false;
		}
		if (p2)
		{
			if (!_0024WIb.OurAffixIds.Contains(p1))
			{
				p3 = 8008;
				return false;
			}
			if (_0024FoB() <= _0024xIb.Count)
			{
				p3 = 8015;
				return false;
			}
		}
		if (!p2 && !_0024WIb.EnemyAffixIds.Contains(p1))
		{
			p3 = 8008;
			return false;
		}
		if (configDataBuddhaAffixInfo.UnlockScore > 0)
		{
			if (_0024wIb == null)
			{
				p3 = 8011;
				return false;
			}
			if (_0024WIb.LevelType == BuddhaLevelType.BuddhaLevelType_Daily)
			{
				BuddhaLevelInfo buddhaLevelInfo = _0024wIb._0024Hgb(_0024WIb.Group, _0024VIb);
				if (buddhaLevelInfo != null && buddhaLevelInfo.HighestDifficulty < configDataBuddhaAffixInfo.UnlockScore)
				{
					p3 = 8011;
					return false;
				}
			}
			else if (_0024WIb.LevelType == BuddhaLevelType.BuddhaLevelType_Challenge)
			{
				if (!_0024wIb.LevelGroupId2Infos.ContainsKey(_0024WIb.Group))
				{
					p3 = 8011;
					return false;
				}
				if (_0024wIb.LevelGroupId2Infos.get_Item(_0024WIb.Group)._0024igb() < configDataBuddhaAffixInfo.UnlockScore)
				{
					p3 = 8011;
					return false;
				}
			}
		}
		if (configDataBuddhaAffixInfo.Price > 0)
		{
			if (_0024wIb == null)
			{
				p3 = 8011;
				return false;
			}
			if (!_0024wIb.BoughtAffixIds.Contains(p1))
			{
				p3 = 8012;
				return false;
			}
		}
		if (_0024goB(p1))
		{
			p3 = 8013;
			return false;
		}
		if (!_0024GoB(p1))
		{
			p3 = 8023;
			return false;
		}
		p3 = 0;
		return true;
	}

	public int _0024FoB()
	{
		if (_0024WIb.LevelType == BuddhaLevelType.BuddhaLevelType_Daily)
		{
			return _0024WIb.SelectSupportAffixMaxCount;
		}
		int num = 0;
		if (_0024wIb != null && _0024wIb.LevelGroupId2Infos.ContainsKey(_0024WIb.Group))
		{
			num = _0024wIb.LevelGroupId2Infos.get_Item(_0024WIb.Group)._0024igb();
		}
		int num2 = 0;
		foreach (KeyValuePair<int, ConfigDataBuddhaOurAffixIdsUnlockInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaOurAffixIdsUnlockInfo())
		{
			if (item.Value.UnlockScore <= num && item.Value.SelectNum > num2)
			{
				num2 = item.Value.SelectNum;
			}
		}
		return num2;
	}

	public bool _0024goB(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataBuddhaAffixMutexGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaAffixMutexGroupInfo())
		{
			if (item.Value.MutexAffixIds.Contains(p1) && (item.Value.MutexAffixIds.Any((int num) => p1 != num && _0024xIb.Contains(num)) || item.Value.MutexAffixIds.Any((int num) => p1 != num && _0024XIb.Contains(num))))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024GoB(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataBuddhaAffixUnlockDependGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaAffixUnlockDependGroupInfo())
		{
			ConfigDataBuddhaAffixUnlockDependGroupInfo value = item.Value;
			if (value.UnlockAffixId != p1)
			{
				continue;
			}
			foreach (int ownedAffixId in value.OwnedAffixIds)
			{
				if (!_0024xIb.Contains(ownedAffixId) && !_0024XIb.Contains(ownedAffixId))
				{
					return false;
				}
			}
		}
		return true;
	}
}
