using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class OrganSurgeryEffectManager
{
	private IEnumerable<SBSectOrganSurgeryInfo> _0024Lpb;

	private Dictionary<SBSectOrganSurgeryEffectType, Dictionary<int, int>> _0024mpb = new Dictionary<SBSectOrganSurgeryEffectType, Dictionary<int, int>>();

	private Dictionary<SBSectOrganSurgeryEffectType, List<int>> _0024Mpb = new Dictionary<SBSectOrganSurgeryEffectType, List<int>>();

	public OrganSurgeryEffectManager(IEnumerable<SBSectOrganSurgeryInfo> p1)
	{
		_0024Lpb = p1;
		_0024yHc();
	}

	private void _0024yHc()
	{
		_0024YHc();
		foreach (SBSectOrganSurgeryInfo item in _0024Lpb)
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
					_0024ZHc(config.EffectType, config.Params.get_Item(0), config.Params.get_Item(1));
				}
			}
		}
	}

	private void _0024YHc()
	{
		_0024mpb.Clear();
		_0024Mpb.Clear();
	}

	public void _0024zHc()
	{
		_0024yHc();
	}

	private void _0024ZHc(SBSectOrganSurgeryEffectType p1, int p2, int p3)
	{
		if (!_0024mpb.TryGetValue(p1, out var value))
		{
			value = new Dictionary<int, int>();
			_0024mpb.Add(p1, value);
		}
		if (value.TryGetValue(p2, out var value2))
		{
			value.set_Item(p2, value2 + p3);
		}
		else
		{
			value.set_Item(p2, p3);
		}
	}

	private void _0024aic(SBSectOrganSurgeryEffectType p1, int p2)
	{
		if (!_0024Mpb.TryGetValue(p1, out var value))
		{
			value = new List<int>();
			_0024Mpb.Add(p1, value);
		}
		value.Add(p2);
	}

	public int _0024Aic(SBSectOrganSurgeryEffectType p1, int p2)
	{
		if (_0024mpb.TryGetValue(p1, out var value) && value.TryGetValue(p2, out var value2))
		{
			return value2;
		}
		return 0;
	}

	public List<int> _0024bic(SBSectOrganSurgeryEffectType p1)
	{
		if (_0024Mpb.TryGetValue(p1, out var value))
		{
			return value;
		}
		return EnumerableEmptyRefs.EmptyListInts;
	}
}
