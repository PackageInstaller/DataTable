using System;
using System.Collections.Generic;
using System.Linq;

namespace BlackJack.ProjectU.Common.Components.Base;

public class YunShanDataContainerBase : IYunShanDataContainerBase
{
	private YunShanDataSectionBase _0024rtb;

	public virtual void _0024WgD(YunShanDataSectionBase p1)
	{
		_0024rtb = p1;
	}

	public void _0024RME(int p1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo == null)
		{
			yunShanEntryInfo = new YunShanEntryInfo();
			yunShanEntryInfo.Id = p1;
			yunShanEntryInfo.Level = 1;
			_0024rtb.m_entries.Add(p1, yunShanEntryInfo);
			_0024rtb._0024wHd();
		}
	}

	public void _0024sME(int p1)
	{
		_0024fvc(p1)?._0024aob();
	}

	public void _0024SME(int p1, int p2, int p3)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < p3; i++)
		{
			if (!yunShanEntryInfo._0024Aob(p2))
			{
				break;
			}
			flag = true;
		}
		if (flag)
		{
			_0024rtb._0024wHd();
		}
	}

	public bool _0024tME(int p1, int p2)
	{
		return _0024fvc(p1)?.Guards.ContainsKey(p2) ?? false;
	}

	public int _0024TME(int p1, int p2)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo == null)
		{
			return 0;
		}
		if (!yunShanEntryInfo.Guards.TryGetValue(p2, out var value))
		{
			return 0;
		}
		return value.ItemId;
	}

	public int _0024uME(int p1, int p2)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo == null)
		{
			return 0;
		}
		if (!yunShanEntryInfo.Guards.TryGetValue(p2, out var value))
		{
			return 0;
		}
		return value.CharId;
	}

	public void _0024UME(int p1, int p2)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.ReceivedRewardAreas.Add(p2))
		{
			_0024rtb._0024wHd();
		}
	}

	public bool _0024vME(int p1, int p2)
	{
		return _0024fvc(p1)?.ReceivedRewardAreas.Contains(p2) ?? false;
	}

	public void _0024VME(int p1, YunShanActorInfo p2)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null && !yunShanEntryInfo.Actors.ContainsKey(p2.CharId))
		{
			yunShanEntryInfo.Actors.Add(p2.CharId, p2);
			_0024rtb._0024wHd();
		}
	}

	public void _0024wME(int p1, int p2)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(p2, out var value))
		{
			value.CanUse = false;
			_0024rtb._0024wHd();
		}
	}

	public bool _0024WME(int p1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo == null)
		{
			return false;
		}
		return yunShanEntryInfo.Actors.Count > 0;
	}

	public YunShanActorInfo _0024xME(int p1, int p2)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo == null)
		{
			return null;
		}
		if (!yunShanEntryInfo.Actors.TryGetValue(p2, out var value) || !value.CanUse)
		{
			return null;
		}
		return value;
	}

	public IEnumerable<YunShanActorInfo> _0024XME(int p1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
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

	public List<int> _0024yME(int p1)
	{
		return _0024fvc(p1)?.Actors.Keys.ToList();
	}

	public void _0024YME(int p1, int p2, bool p3, int p4)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(p2, out var value))
		{
			(p3 ? value.Skills : value.PassiveSkills).Add(p4);
			_0024rtb._0024wHd();
		}
	}

	public void _0024zME(int p1, int p2, bool p3, int p4)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(p2, out var value) && (p3 ? value.Skills : value.PassiveSkills).Remove(p4))
		{
			_0024rtb._0024wHd();
		}
	}

	public void _0024ZME(int p1, int p2, ushort p3, int p4)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(p2, out var value) && yunShanEntryInfo.Guards.TryGetValue(p4, out var value2) && value._0024Cob(p4, p3))
		{
			value2.CharId = p2;
			_0024rtb._0024wHd();
		}
	}

	public void _0024anE(int p1, int p2, ushort p3)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo == null || !yunShanEntryInfo.Actors.TryGetValue(p2, out var value))
		{
			return;
		}
		int num = value._0024cob(p3);
		if (num != 0)
		{
			value._0024dob(p3);
			if (yunShanEntryInfo.Guards.TryGetValue(num, out var value2))
			{
				value2.CharId = 0;
			}
			_0024rtb._0024wHd();
		}
	}

	public void _0024AnE(int p1, int p2, int p3)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Actors.TryGetValue(p2, out var value))
		{
			value._0024Dob(p3);
			if (yunShanEntryInfo.Guards.TryGetValue(p3, out var value2))
			{
				value2.CharId = 0;
			}
			_0024rtb._0024wHd();
		}
	}

	public int _0024bnE(int p1, int p2, ushort p3)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo == null)
		{
			return 0;
		}
		if (!yunShanEntryInfo.Actors.TryGetValue(p2, out var value))
		{
			return 0;
		}
		return value._0024cob(p3);
	}

	public void _0024BnE(int p1, int p2, int p3)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null && (yunShanEntryInfo.Level != p2 || yunShanEntryInfo.Exp != p3))
		{
			yunShanEntryInfo.Level = p2;
			yunShanEntryInfo.Exp = p3;
			_0024rtb._0024wHd();
		}
	}

	public void _0024cnE(int p1, out int p2, out int p3)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null)
		{
			p2 = yunShanEntryInfo.Level;
			p3 = yunShanEntryInfo.Exp;
		}
		else
		{
			p2 = 1;
			p3 = 0;
		}
	}

	public int _0024CnE(int p1)
	{
		return _0024fvc(p1)?.Level ?? 1;
	}

	public void _0024dnE(int p1, int p2)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.FinishedEvents.Add(p2))
		{
			_0024rtb._0024wHd();
		}
	}

	public bool _0024DnE(int p1, int p2)
	{
		return _0024fvc(p1)?.FinishedEvents.Contains(p2) ?? false;
	}

	public void _0024enE(int p1, int p2)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.FinishedRepeats.Add(p2))
		{
			_0024rtb._0024wHd();
		}
	}

	public bool _0024EnE(int p1, int p2)
	{
		return _0024fvc(p1)?.FinishedRepeats.Contains(p2) ?? false;
	}

	public void _0024fnE(int p1, int p2)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.FinishedEvents.Remove(p2))
		{
			_0024rtb._0024wHd();
		}
	}

	public void _0024FnE(int p1, YunShanActorInfo p2)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null && (!yunShanEntryInfo.Actors.TryGetValue(p2.CharId, out var value) || !value.CanUse))
		{
			yunShanEntryInfo.Actors.set_Item(p2.CharId, p2);
			_0024rtb._0024wHd();
		}
	}

	public List<int> _0024gnE(int p1)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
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

	public void _0024GnE(int p1, int p2)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.Guards.Remove(p2))
		{
			_0024rtb._0024wHd();
		}
	}

	public bool _0024hnE(int p1, int p2)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo == null)
		{
			return false;
		}
		if (yunShanEntryInfo.RefineDemonInfo.CompletedFixOrders.Contains(p2))
		{
			return true;
		}
		return false;
	}

	public void _0024HnE(int p1, int p2)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null && yunShanEntryInfo.RefineDemonInfo.CompletedFixOrders.Add(p2))
		{
			_0024rtb._0024wHd();
		}
	}

	public int _0024inE(int p1)
	{
		return _0024fvc(p1)?.RefineDemonInfo.BestRecordScore ?? 0;
	}

	public void _0024InE(int p1, int p2, DateTime p3)
	{
		YunShanEntryInfo yunShanEntryInfo = _0024fvc(p1);
		if (yunShanEntryInfo != null)
		{
			YunShanRefineDemonInfo refineDemonInfo = yunShanEntryInfo.RefineDemonInfo;
			if (refineDemonInfo.BestRecordScore < p2)
			{
				refineDemonInfo.BestRecordScore = p2;
				refineDemonInfo.BestRecordReachTime = p3;
				_0024rtb._0024wHd();
			}
		}
	}

	protected YunShanEntryInfo _0024fvc(int p1)
	{
		_0024rtb.m_entries.TryGetValue(p1, out var value);
		return value;
	}
}
