using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class BuddhaLevelAffixSelector
{
	private int _0024Ygb;

	private BuddhaUnitInfo _0024zgb;

	private ConfigDataBuddhaAffixLevelInfo _0024Zgb;

	private List<int> _0024aGb = new List<int>();

	private List<int> _0024AGb = new List<int>();

	public BuddhaLevelAffixSelector(int _1, BuddhaUnitInfo _1)
	{
		_0024Ygb = _1;
		_0024zgb = _1;
		_0024Zgb = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
	}

	public bool _0024umB(int _1, out int _1)
	{
		if (!_0024XmB(_1, _1: true, out _1))
		{
			return false;
		}
		if (!_0024aGb.Contains(_1))
		{
			_0024aGb.Add(_1);
		}
		return true;
	}

	public bool _0024UmB(int _1, out int _1)
	{
		if (!_0024XmB(_1, _1: false, out _1))
		{
			return false;
		}
		if (!_0024AGb.Contains(_1))
		{
			_0024AGb.Add(_1);
		}
		return true;
	}

	public void _0024vmB(int _1)
	{
		_0024aGb.Remove(_1);
	}

	public void _0024VmB(int _1)
	{
		_0024AGb.Remove(_1);
	}

	public int _0024wmB()
	{
		return BuddhaHelper._0024SmB(_0024Ygb, _0024AGb);
	}

	public List<int> _0024WmB()
	{
		return _0024aGb;
	}

	public List<int> _0024xmB()
	{
		return _0024AGb;
	}

	public bool _0024XmB(int _1, bool _1, out int _1)
	{
		ConfigDataBuddhaAffixInfo configDataBuddhaAffixInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixInfo(_1);
		if (configDataBuddhaAffixInfo == null)
		{
			_1 = 8009;
			return false;
		}
		if (_1)
		{
			if (!_0024Zgb.OurAffixIds.Contains(_1))
			{
				_1 = 8008;
				return false;
			}
			if (_0024ymB() <= _0024aGb.Count)
			{
				_1 = 8015;
				return false;
			}
		}
		if (!_1 && !_0024Zgb.EnemyAffixIds.Contains(_1))
		{
			_1 = 8008;
			return false;
		}
		if (configDataBuddhaAffixInfo.UnlockScore > 0)
		{
			if (_0024zgb == null)
			{
				_1 = 8011;
				return false;
			}
			if (_0024Zgb.LevelType == BuddhaLevelType.BuddhaLevelType_Daily)
			{
				BuddhaLevelInfo buddhaLevelInfo = _0024zgb._0024aFb(_0024Zgb.Group, _0024Ygb);
				if (buddhaLevelInfo != null && buddhaLevelInfo.HighestDifficulty < configDataBuddhaAffixInfo.UnlockScore)
				{
					_1 = 8011;
					return false;
				}
			}
			else if (_0024Zgb.LevelType == BuddhaLevelType.BuddhaLevelType_Challenge)
			{
				if (!_0024zgb.LevelGroupId2Infos.ContainsKey(_0024Zgb.Group))
				{
					_1 = 8011;
					return false;
				}
				if (_0024zgb.LevelGroupId2Infos.get_Item(_0024Zgb.Group)._0024AFb() < configDataBuddhaAffixInfo.UnlockScore)
				{
					_1 = 8011;
					return false;
				}
			}
		}
		if (configDataBuddhaAffixInfo.Price > 0)
		{
			if (_0024zgb == null)
			{
				_1 = 8011;
				return false;
			}
			if (!_0024zgb.BoughtAffixIds.Contains(_1))
			{
				_1 = 8012;
				return false;
			}
		}
		if (_0024YmB(_1))
		{
			_1 = 8013;
			return false;
		}
		if (!_0024zmB(_1))
		{
			_1 = 8023;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024ymB()
	{
		if (_0024Zgb.LevelType == BuddhaLevelType.BuddhaLevelType_Daily)
		{
			return _0024Zgb.SelectSupportAffixMaxCount;
		}
		int num = 0;
		if (_0024zgb != null && _0024zgb.LevelGroupId2Infos.ContainsKey(_0024Zgb.Group))
		{
			num = _0024zgb.LevelGroupId2Infos.get_Item(_0024Zgb.Group)._0024AFb();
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

	public bool _0024YmB(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataBuddhaAffixMutexGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBuddhaAffixMutexGroupInfo())
		{
			if (item.Value.MutexAffixIds.Contains(_1) && (item.Value.MutexAffixIds.Any((int num) => _1 != num && _0024aGb.Contains(num)) || item.Value.MutexAffixIds.Any((int num) => _1 != num && _0024AGb.Contains(num))))
			{
				return true;
			}
		}
		return false;
	}

	public bool _0024zmB(int _1)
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
				if (!_0024aGb.Contains(ownedAffixId) && !_0024AGb.Contains(ownedAffixId))
				{
					return false;
				}
			}
		}
		return true;
	}
}
