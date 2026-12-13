using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BuddhaLevelAffixSelector
{
	private int _0024yib;

	private BuddhaUnitInfo _0024Yib;

	private ConfigDataBuddhaAffixLevelInfo _0024zib;

	private List<int> _0024Zib = new List<int>();

	private List<int> _0024aIb = new List<int>();

	public BuddhaLevelAffixSelector(int _1, BuddhaUnitInfo _1)
	{
		_0024yib = _1;
		_0024Yib = _1;
		_0024zib = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
	}

	public bool _0024tnB(int _1, out int _1)
	{
		if (!_0024WnB(_1, _1: true, out _1))
		{
			return false;
		}
		if (!_0024Zib.Contains(_1))
		{
			_0024Zib.Add(_1);
		}
		return true;
	}

	public bool _0024TnB(int _1, out int _1)
	{
		if (!_0024WnB(_1, _1: false, out _1))
		{
			return false;
		}
		if (!_0024aIb.Contains(_1))
		{
			_0024aIb.Add(_1);
		}
		return true;
	}

	public void _0024unB(int _1)
	{
		_0024Zib.Remove(_1);
	}

	public void _0024UnB(int _1)
	{
		_0024aIb.Remove(_1);
	}

	public int _0024vnB()
	{
		return BuddhaHelper._0024RnB(_0024yib, _0024aIb);
	}

	public List<int> _0024VnB()
	{
		return _0024Zib;
	}

	public List<int> _0024wnB()
	{
		return _0024aIb;
	}

	public bool _0024WnB(int _1, bool _1, out int _1)
	{
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
		if (configDataBuddhaAffixInfo == null)
		{
			_1 = 8009;
			return false;
		}
		if (_1)
		{
			if (!_0024zib.OurAffixIds.Contains(_1))
			{
				_1 = 8008;
				return false;
			}
			if (_0024xnB() <= _0024Zib.Count)
			{
				_1 = 8015;
				return false;
			}
		}
		if (!_1 && !_0024zib.EnemyAffixIds.Contains(_1))
		{
			_1 = 8008;
			return false;
		}
		if (configDataBuddhaAffixInfo.UnlockScore > 0)
		{
			if (_0024Yib == null)
			{
				_1 = 8011;
				return false;
			}
			if (_0024zib.LevelType == BuddhaLevelType.BuddhaLevelType_Daily)
			{
				BuddhaLevelInfo buddhaLevelInfo = _0024Yib._0024BFb(_0024zib.Group, _0024yib);
				if (buddhaLevelInfo != null && buddhaLevelInfo.HighestDifficulty < configDataBuddhaAffixInfo.UnlockScore)
				{
					_1 = 8011;
					return false;
				}
			}
			else if (_0024zib.LevelType == BuddhaLevelType.BuddhaLevelType_Challenge)
			{
				if (!_0024Yib.LevelGroupId2Infos.ContainsKey(_0024zib.Group))
				{
					_1 = 8011;
					return false;
				}
				if (_0024Yib.LevelGroupId2Infos.get_Item(_0024zib.Group)._0024cFb() < configDataBuddhaAffixInfo.UnlockScore)
				{
					_1 = 8011;
					return false;
				}
			}
		}
		if (configDataBuddhaAffixInfo.Price > 0)
		{
			if (_0024Yib == null)
			{
				_1 = 8011;
				return false;
			}
			if (!_0024Yib.BoughtAffixIds.Contains(_1))
			{
				_1 = 8012;
				return false;
			}
		}
		if (_0024XnB(_1))
		{
			_1 = 8013;
			return false;
		}
		if (!_0024ynB(_1))
		{
			_1 = 8023;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024xnB()
	{
		if (_0024zib.LevelType == BuddhaLevelType.BuddhaLevelType_Daily)
		{
			return _0024zib.SelectSupportAffixMaxCount;
		}
		int num = 0;
		if (_0024Yib != null && _0024Yib.LevelGroupId2Infos.ContainsKey(_0024zib.Group))
		{
			num = _0024Yib.LevelGroupId2Infos.get_Item(_0024zib.Group)._0024cFb();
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

	public bool _0024XnB(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataBuddhaAffixMutexGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaAffixMutexGroupInfo())
		{
			if (item.Value.MutexAffixIds.Contains(_1) && (item.Value.MutexAffixIds.Any((int num) => _1 != num && _0024Zib.Contains(num)) || item.Value.MutexAffixIds.Any((int num) => _1 != num && _0024aIb.Contains(num))))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024ynB(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataBuddhaAffixUnlockDependGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaAffixUnlockDependGroupInfo())
		{
			ConfigDataBuddhaAffixUnlockDependGroupInfo value = item.Value;
			if (value.UnlockAffixId != _1)
			{
				continue;
			}
			foreach (int ownedAffixId in value.OwnedAffixIds)
			{
				if (!_0024Zib.Contains(ownedAffixId) && !_0024aIb.Contains(ownedAffixId))
				{
					return false;
				}
			}
		}
		return true;
	}
}
