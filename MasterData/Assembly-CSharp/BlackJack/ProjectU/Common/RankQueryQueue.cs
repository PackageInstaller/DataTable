using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RankQueryQueue
{
	[CompilerGenerated]
	private List<RankQueryItem> _0024KNA;

	private const int _0024lNA = 2;

	public List<RankQueryItem> RankQueryItems
	{
		[CompilerGenerated]
		get
		{
			return _0024KNA;
		}
		[CompilerGenerated]
		set
		{
			_0024KNA = value;
		}
	}

	public RankQueryQueue()
	{
		RankQueryItems = new List<RankQueryItem>();
	}

	public RankQueryQueue(List<RankQueryItem> _1)
	{
		RankQueryItems = _1;
	}

	private void _0024xkb(RankQueryItem _1)
	{
		RankQueryItems.Add(_1);
	}

	private bool _0024Xkb()
	{
		if (RankQueryItems.Count > 0)
		{
			RankQueryItems.RemoveAt(0);
			return true;
		}
		return false;
	}

	public DateTime _0024ykb()
	{
		if (RankQueryItems == null || RankQueryItems.Count == 0)
		{
			return DateTime.MinValue;
		}
		return RankQueryItems.Max((RankQueryItem rankQueryItem) => rankQueryItem.QueryTime);
	}

	public int _0024Ykb(DateTime _1)
	{
		if (RankQueryItems == null)
		{
			return int.MaxValue;
		}
		List<RankQueryItem> list = RankQueryItems.FindAll((RankQueryItem rankQueryItem) => rankQueryItem.QueryTime.Date < _1.Date);
		if (list.Count == 0)
		{
			return int.MaxValue;
		}
		DateTime dt = list.Max((RankQueryItem rankQueryItem) => rankQueryItem.QueryTime);
		return list.Find((RankQueryItem rankQueryItem) => rankQueryItem.QueryTime == dt).Rank;
	}

	public int _0024zkb(DateTime _1)
	{
		if (RankQueryItems == null)
		{
			return int.MinValue;
		}
		List<RankQueryItem> list = RankQueryItems.FindAll((RankQueryItem rankQueryItem) => rankQueryItem.QueryTime.Date == _1.Date);
		if (list.Count == 0)
		{
			return int.MinValue;
		}
		DateTime dt = list.Max((RankQueryItem rankQueryItem) => rankQueryItem.QueryTime);
		return list.Find((RankQueryItem rankQueryItem) => rankQueryItem.QueryTime == dt).RankCount;
	}

	public void _0024Zkb(DateTime _1, int _1, int _1)
	{
		RankQueryItem rankQueryItem = RankQueryItems.Find((RankQueryItem rankQueryItem2) => rankQueryItem2.QueryTime.Date == _1.Date);
		if (rankQueryItem != null)
		{
			rankQueryItem.Rank = _1;
			rankQueryItem.QueryTime = _1;
			rankQueryItem.RankCount = _1;
			return;
		}
		if (RankQueryItems.Count >= 2)
		{
			_0024Xkb();
		}
		_0024xkb(new RankQueryItem
		{
			QueryTime = _1,
			Rank = _1,
			RankCount = _1
		});
	}
}
