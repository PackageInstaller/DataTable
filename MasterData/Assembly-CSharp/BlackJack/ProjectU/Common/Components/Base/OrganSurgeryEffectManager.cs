using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class OrganSurgeryEffectManager
{
	private IEnumerable<SBSectOrganSurgeryInfo> _0024oOb;

	private Dictionary<SBSectOrganSurgeryEffectType, Dictionary<int, int>> _0024OOb = new Dictionary<SBSectOrganSurgeryEffectType, Dictionary<int, int>>();

	private Dictionary<SBSectOrganSurgeryEffectType, List<int>> _0024pOb = new Dictionary<SBSectOrganSurgeryEffectType, List<int>>();

	public OrganSurgeryEffectManager(IEnumerable<SBSectOrganSurgeryInfo> _1)
	{
		_0024oOb = _1;
		_0024khc();
	}

	private void _0024khc()
	{
		_0024Khc();
		foreach (SBSectOrganSurgeryInfo item in _0024oOb)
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
					_0024Lhc(config.EffectType, config.Params.get_Item(0), config.Params.get_Item(1));
				}
			}
		}
	}

	private void _0024Khc()
	{
		_0024OOb.Clear();
		_0024pOb.Clear();
	}

	public void _0024lhc()
	{
		_0024khc();
	}

	private void _0024Lhc(SBSectOrganSurgeryEffectType _1, int _1, int _1)
	{
		if (!_0024OOb.TryGetValue(_1, out var value))
		{
			value = new Dictionary<int, int>();
			_0024OOb.Add(_1, value);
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

	private void _0024mhc(SBSectOrganSurgeryEffectType _1, int _1)
	{
		if (!_0024pOb.TryGetValue(_1, out var value))
		{
			value = new List<int>();
			_0024pOb.Add(_1, value);
		}
		value.Add(_1);
	}

	public int _0024Mhc(SBSectOrganSurgeryEffectType _1, int _1)
	{
		if (_0024OOb.TryGetValue(_1, out var value) && value.TryGetValue(_1, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public List<int> _0024nhc(SBSectOrganSurgeryEffectType _1)
	{
		if (_0024pOb.TryGetValue(_1, out var value))
		{
			return value;
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}
}
