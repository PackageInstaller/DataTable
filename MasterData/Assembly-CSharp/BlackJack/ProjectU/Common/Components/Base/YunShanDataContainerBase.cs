using System;
using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common.Components.Base;

public class YunShanDataContainerBase : IYunShanDataContainerBase
{
	private YunShanDataSectionBase _0024yPb;

	public virtual void _0024waD(YunShanDataSectionBase _1)
	{
		_0024yPb = _1;
	}

	public void _0024JeE(int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo == null)
		{
			yunShanEntryInfo = new YunShanEntryInfo();
			yunShanEntryInfo.Id = _1;
			yunShanEntryInfo.Level = 1;
			_0024yPb.m_entries.Add(_1, yunShanEntryInfo);
			_0024yPb._0024scd();
		}
	}

	public void _0024keE(int _1)
	{
		_0024pPc(_1)?._0024Qnb();
	}

	public void _0024KeE(int _1, int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < _1; i++)
		{
			if (!yunShanEntryInfo._0024rnb(_1))
			{
				break;
			}
			flag = true;
		}
		if (flag)
		{
			_0024yPb._0024scd();
		}
	}

	public bool _0024leE(int _1, int _1)
	{
		return _0024pPc(_1)?.Guards.ContainsKey(_1) ?? false;
	}

	public int _0024LeE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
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

	public int _0024meE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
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

	public void _0024MeE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.ReceivedRewardAreas.Add(_1))
		{
			_0024yPb._0024scd();
		}
	}

	public bool _0024neE(int _1, int _1)
	{
		return _0024pPc(_1)?.ReceivedRewardAreas.Contains(_1) ?? false;
	}

	public void _0024NeE(int _1, YunShanActorInfo _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null && !yunShanEntryInfo.Actors.ContainsKey(_1.CharId))
		{
			yunShanEntryInfo.Actors.Add(_1.CharId, _1);
			_0024yPb._0024scd();
		}
	}

	public void _0024oeE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(_1, out var value))
		{
			value.CanUse = false;
			_0024yPb._0024scd();
		}
	}

	public bool _0024OeE(int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo == null)
		{
			return false;
		}
		return yunShanEntryInfo.Actors.Count > 0;
	}

	public YunShanActorInfo _0024peE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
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

	public IEnumerable<YunShanActorInfo> _0024PeE(int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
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

	public List<int> _0024qeE(int _1)
	{
		return _0024pPc(_1)?.Actors.Keys.ToList();
	}

	public void _0024QeE(int _1, int _1, bool _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(_1, out var value))
		{
			(_1 ? value.Skills : value.PassiveSkills).Add(_1);
			_0024yPb._0024scd();
		}
	}

	public void _0024reE(int _1, int _1, bool _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(_1, out var value) && (_1 ? value.Skills : value.PassiveSkills).Remove(_1))
		{
			_0024yPb._0024scd();
		}
	}

	public void _0024ReE(int _1, int _1, ushort _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(_1, out var value) && yunShanEntryInfo.Guards.TryGetValue(_1, out var value2) && value._0024tnb(_1, _1))
		{
			value2.CharId = _1;
			_0024yPb._0024scd();
		}
	}

	public void _0024seE(int _1, int _1, ushort _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo == null || !yunShanEntryInfo.Actors.TryGetValue(_1, out var value))
		{
			return;
		}
		int num = value._0024Snb(_1);
		if (num != 0)
		{
			value._0024Tnb(_1);
			if (yunShanEntryInfo.Guards.TryGetValue(num, out var value2))
			{
				value2.CharId = 0;
			}
			_0024yPb._0024scd();
		}
	}

	public void _0024SeE(int _1, int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(_1, out var value))
		{
			value._0024unb(_1);
			if (yunShanEntryInfo.Guards.TryGetValue(_1, out var value2))
			{
				value2.CharId = 0;
			}
			_0024yPb._0024scd();
		}
	}

	public int _0024teE(int _1, int _1, ushort _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo == null)
		{
			return 0;
		}
		if (!yunShanEntryInfo.Actors.TryGetValue(_1, out var value))
		{
			return 0;
		}
		return value._0024Snb(_1);
	}

	public void _0024TeE(int _1, int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null && (yunShanEntryInfo.Level != _1 || yunShanEntryInfo.Exp != _1))
		{
			yunShanEntryInfo.Level = _1;
			yunShanEntryInfo.Exp = _1;
			_0024yPb._0024scd();
		}
	}

	public void _0024ueE(int _1, out int _1, out int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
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

	public int _0024UeE(int _1)
	{
		return _0024pPc(_1)?.Level ?? 1;
	}

	public void _0024veE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.FinishedEvents.Add(_1))
		{
			_0024yPb._0024scd();
		}
	}

	public bool _0024VeE(int _1, int _1)
	{
		return _0024pPc(_1)?.FinishedEvents.Contains(_1) ?? false;
	}

	public void _0024weE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.FinishedRepeats.Add(_1))
		{
			_0024yPb._0024scd();
		}
	}

	public bool _0024WeE(int _1, int _1)
	{
		return _0024pPc(_1)?.FinishedRepeats.Contains(_1) ?? false;
	}

	public void _0024xeE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.FinishedEvents.Remove(_1))
		{
			_0024yPb._0024scd();
		}
	}

	public void _0024XeE(int _1, YunShanActorInfo _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null && (!yunShanEntryInfo.Actors.TryGetValue(_1.CharId, out var value) || !value.CanUse))
		{
			yunShanEntryInfo.Actors.set_Item(_1.CharId, _1);
			_0024yPb._0024scd();
		}
	}

	public List<int> _0024yeE(int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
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

	public void _0024YeE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Guards.Remove(_1))
		{
			_0024yPb._0024scd();
		}
	}

	public bool _0024zeE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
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

	public void _0024ZeE(int _1, int _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.RefineDemonInfo.CompletedFixOrders.Add(_1))
		{
			_0024yPb._0024scd();
		}
	}

	public int _0024aEE(int _1)
	{
		return _0024pPc(_1)?.RefineDemonInfo.BestRecordScore ?? 0;
	}

	public void _0024AEE(int _1, int _1, DateTime _1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024pPc(_1);
		if (yunShanEntryInfo != null)
		{
			YunShanRefineDemonInfo refineDemonInfo = yunShanEntryInfo.RefineDemonInfo;
			if (refineDemonInfo.BestRecordScore < _1)
			{
				refineDemonInfo.BestRecordScore = _1;
				refineDemonInfo.BestRecordReachTime = _1;
				_0024yPb._0024scd();
			}
		}
	}

	protected YunShanEntryInfo _0024pPc(int _1)
	{
		_0024yPb.m_entries.TryGetValue(_1, out var value);
		return value;
	}
}
