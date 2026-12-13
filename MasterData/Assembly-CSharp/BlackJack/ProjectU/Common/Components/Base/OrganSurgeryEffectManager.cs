using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class OrganSurgeryEffectManager
{
	private IEnumerable<SBSectOrganSurgeryInfo> _0024Nmb;

	private Dictionary<SBSectOrganSurgeryEffectType, Dictionary<int, int>> _0024omb = new Dictionary<SBSectOrganSurgeryEffectType, Dictionary<int, int>>();

	private Dictionary<SBSectOrganSurgeryEffectType, List<int>> _0024Omb = new Dictionary<SBSectOrganSurgeryEffectType, List<int>>();

	public OrganSurgeryEffectManager(IEnumerable<SBSectOrganSurgeryInfo> _1)
	{
		_0024Nmb = _1;
		_0024KEc();
	}

	private void _0024KEc()
	{
		_0024lEc();
		foreach (SBSectOrganSurgeryInfo item in _0024Nmb)
		{
			if (item.State != SBSectOrganSurgeryState.SBSectOrganSurgeryState_Grasp)
			{
				continue;
			}
			ConfigDataSelfBuildSectOrganSurgeryInfo config = item.Config;
			if (config != null)
			{
				SBSectOrganSurgeryEffectType effectType = config.EffectType;
				if ((uint)(effectType - 3) <= 1u)
				{
					_0024mEc(config.EffectType, config.Params.get_Item(0), config.Params.get_Item(1));
				}
			}
		}
	}

	private void _0024lEc()
	{
		_0024omb.Clear();
		_0024Omb.Clear();
	}

	public void _0024LEc()
	{
		_0024KEc();
	}

	private void _0024mEc(SBSectOrganSurgeryEffectType _1, int _1, int _1)
	{
		if (!_0024omb.TryGetValue(_1, out var value))
		{
			value = new Dictionary<int, int>();
			_0024omb.Add(_1, value);
		}
		if (value.TryGetValue(_1, out var value2))
		{
			value.set_Item(_1, value2 + _1);
		}
		else
		{
			value.set_Item(_1, _1);
		}
	}

	private void _0024MEc(SBSectOrganSurgeryEffectType _1, int _1)
	{
		if (!_0024Omb.TryGetValue(_1, out var value))
		{
			value = new List<int>();
			_0024Omb.Add(_1, value);
		}
		value.Add(_1);
	}

	public int _0024nEc(SBSectOrganSurgeryEffectType _1, int _1)
	{
		if (_0024omb.TryGetValue(_1, out var value) && value.TryGetValue(_1, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public List<int> _0024NEc(SBSectOrganSurgeryEffectType _1)
	{
		if (_0024Omb.TryGetValue(_1, out var value))
		{
			return value;
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}
}
