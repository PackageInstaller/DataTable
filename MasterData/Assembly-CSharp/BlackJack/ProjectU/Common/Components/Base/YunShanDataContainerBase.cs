using System;
using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common.Components.Base;

public class YunShanDataContainerBase : IYunShanDataContainerBase
{
	private YunShanDataSectionBase _0024USb;

	public virtual void _0024UfD(YunShanDataSectionBase _1)
	{
		_0024USb = _1;
	}

	public void _0024aLE(int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo == null)
		{
			yunShanEntryInfo = new YunShanEntryInfo();
			yunShanEntryInfo.Id = _1;
			yunShanEntryInfo.Level = 1;
			_0024USb.m_entries.Add(_1, yunShanEntryInfo);
			_0024USb._0024uGd();
		}
	}

	public void _0024ALE(int _1)
	{
		_0024kuc(_1)?._0024unb();
	}

	public void _0024bLE(int _1, int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < _1; i++)
		{
			if (!yunShanEntryInfo._0024Unb(_1))
			{
				break;
			}
			flag = true;
		}
		if (flag)
		{
			_0024USb._0024uGd();
		}
	}

	public bool _0024BLE(int _1, int _1)
	{
		return _0024kuc(_1)?.Guards.ContainsKey(_1) ?? false;
	}

	public int _0024cLE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo == null)
		{
			return 0;
		}
		if (!yunShanEntryInfo.Guards.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value.ItemId;
	}

	public int _0024CLE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo == null)
		{
			return 0;
		}
		if (!yunShanEntryInfo.Guards.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value.CharId;
	}

	public void _0024dLE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.ReceivedRewardAreas.Add(_1))
		{
			_0024USb._0024uGd();
		}
	}

	public bool _0024DLE(int _1, int _1)
	{
		return _0024kuc(_1)?.ReceivedRewardAreas.Contains(_1) ?? false;
	}

	public void _0024eLE(int _1, YunShanActorInfo _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null && !yunShanEntryInfo.Actors.ContainsKey(_1.CharId))
		{
			yunShanEntryInfo.Actors.Add(_1.CharId, _1);
			_0024USb._0024uGd();
		}
	}

	public void _0024ELE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(_1, out var value))
		{
			value.CanUse = false;
			_0024USb._0024uGd();
		}
	}

	public bool _0024fLE(int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo == null)
		{
			return false;
		}
		return yunShanEntryInfo.Actors.Count > 0;
	}

	public YunShanActorInfo _0024FLE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo == null)
		{
			return null;
		}
		if (!yunShanEntryInfo.Actors.TryGetValue(_1, out var value) || !value.CanUse)
		{
			return null;
		}
		return value;
	}

	public IEnumerable<YunShanActorInfo> _0024gLE(int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo == null)
		{
			yield break;
		}
		foreach (YunShanActorInfo value in yunShanEntryInfo.Actors.Values)
		{
			if (value.CanUse)
			{
				yield return value;
			}
		}
	}

	public List<int> _0024GLE(int _1)
	{
		return _0024kuc(_1)?.Actors.Keys.ToList();
	}

	public void _0024hLE(int _1, int _1, bool _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(_1, out var value))
		{
			(_1 ? value.Skills : value.PassiveSkills).Add(_1);
			_0024USb._0024uGd();
		}
	}

	public void _0024HLE(int _1, int _1, bool _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(_1, out var value) && (_1 ? value.Skills : value.PassiveSkills).Remove(_1))
		{
			_0024USb._0024uGd();
		}
	}

	public void _0024iLE(int _1, int _1, ushort _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(_1, out var value) && yunShanEntryInfo.Guards.TryGetValue(_1, out var value2) && value._0024Wnb(_1, _1))
		{
			value2.CharId = _1;
			_0024USb._0024uGd();
		}
	}

	public void _0024ILE(int _1, int _1, ushort _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo == null || !yunShanEntryInfo.Actors.TryGetValue(_1, out var value))
		{
			return;
		}
		int num = value._0024wnb(_1);
		if (num != 0)
		{
			value._0024xnb(_1);
			if (yunShanEntryInfo.Guards.TryGetValue(num, out var value2))
			{
				value2.CharId = 0;
			}
			_0024USb._0024uGd();
		}
	}

	public void _0024jLE(int _1, int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(_1, out var value))
		{
			value._0024Xnb(_1);
			if (yunShanEntryInfo.Guards.TryGetValue(_1, out var value2))
			{
				value2.CharId = 0;
			}
			_0024USb._0024uGd();
		}
	}

	public int _0024JLE(int _1, int _1, ushort _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo == null)
		{
			return 0;
		}
		if (!yunShanEntryInfo.Actors.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value._0024wnb(_1);
	}

	public void _0024kLE(int _1, int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null && (yunShanEntryInfo.Level != _1 || yunShanEntryInfo.Exp != _1))
		{
			yunShanEntryInfo.Level = _1;
			yunShanEntryInfo.Exp = _1;
			_0024USb._0024uGd();
		}
	}

	public void _0024KLE(int _1, out int _1, out int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null)
		{
			_1 = yunShanEntryInfo.Level;
			_1 = yunShanEntryInfo.Exp;
		}
		else
		{
			_1 = 1;
			_1 = 0;
		}
	}

	public int _0024lLE(int _1)
	{
		return _0024kuc(_1)?.Level ?? 1;
	}

	public void _0024LLE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.FinishedEvents.Add(_1))
		{
			_0024USb._0024uGd();
		}
	}

	public bool _0024mLE(int _1, int _1)
	{
		return _0024kuc(_1)?.FinishedEvents.Contains(_1) ?? false;
	}

	public void _0024MLE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.FinishedRepeats.Add(_1))
		{
			_0024USb._0024uGd();
		}
	}

	public bool _0024nLE(int _1, int _1)
	{
		return _0024kuc(_1)?.FinishedRepeats.Contains(_1) ?? false;
	}

	public void _0024NLE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.FinishedEvents.Remove(_1))
		{
			_0024USb._0024uGd();
		}
	}

	public void _0024oLE(int _1, YunShanActorInfo _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null && (!yunShanEntryInfo.Actors.TryGetValue(_1.CharId, out var value) || !value.CanUse))
		{
			yunShanEntryInfo.Actors.set_Item(_1.CharId, _1);
			_0024USb._0024uGd();
		}
	}

	public List<int> _0024OLE(int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo == null)
		{
			return null;
		}
		if (yunShanEntryInfo.Guards.Count == 0)
		{
			return null;
		}
		return yunShanEntryInfo.Guards.Keys.ToList();
	}

	public void _0024pLE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Guards.Remove(_1))
		{
			_0024USb._0024uGd();
		}
	}

	public bool _0024PLE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo == null)
		{
			return false;
		}
		if (yunShanEntryInfo.RefineDemonInfo.CompletedFixOrders.Contains(_1))
		{
			return true;
		}
		return false;
	}

	public void _0024qLE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.RefineDemonInfo.CompletedFixOrders.Add(_1))
		{
			_0024USb._0024uGd();
		}
	}

	public int _0024QLE(int _1)
	{
		return _0024kuc(_1)?.RefineDemonInfo.BestRecordScore ?? 0;
	}

	public void _0024rLE(int _1, int _1, DateTime _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024kuc(_1);
		if (yunShanEntryInfo != null)
		{
			YunShanRefineDemonInfo refineDemonInfo = yunShanEntryInfo.RefineDemonInfo;
			if (refineDemonInfo.BestRecordScore < _1)
			{
				refineDemonInfo.BestRecordScore = _1;
				refineDemonInfo.BestRecordReachTime = _1;
				_0024USb._0024uGd();
			}
		}
	}

	protected YunShanEntryInfo _0024kuc(int _1)
	{
		_0024USb.m_entries.TryGetValue(_1, out var value);
		return value;
	}
}
