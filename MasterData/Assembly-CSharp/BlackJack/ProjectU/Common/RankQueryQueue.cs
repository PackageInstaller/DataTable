using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RankQueryQueue
{
	[CompilerGenerated]
	private List<RankQueryItem> _0024oOA;

	private const int _0024OOA = 2;

	public List<RankQueryItem> RankQueryItems
	{
		[CompilerGenerated]
		get
		{
			return _0024oOA;
		}
		[CompilerGenerated]
		set
		{
			_0024oOA = value;
		}
	}

	public RankQueryQueue()
	{
		RankQueryItems = new List<RankQueryItem>();
	}

	public RankQueryQueue(List<RankQueryItem> p1)
	{
		RankQueryItems = p1;
	}

	private void _0024Glb(RankQueryItem p1)
	{
		RankQueryItems.Add(p1);
	}

	private bool _0024hlb()
	{
		if (RankQueryItems.Count > 0)
		{
			RankQueryItems.RemoveAt(0);
			return true;
		}
		return false;
	}

	public DateTime _0024Hlb()
	{
		if (RankQueryItems == null || RankQueryItems.Count == 0)
		{
			return DateTime.MinValue;
		}
		return RankQueryItems.Max((RankQueryItem p1) => p1.QueryTime);
	}

	public int _0024ilb(DateTime p1)
	{
		if (RankQueryItems == null)
		{
			return int.MaxValue;
		}
		List<RankQueryItem> list = RankQueryItems.FindAll((RankQueryItem rankQueryItem) => rankQueryItem.QueryTime.Date < p1.Date);
		if (list.Count == 0)
		{
			return int.MaxValue;
		}
		DateTime dt = list.Max((RankQueryItem rankQueryItem) => rankQueryItem.QueryTime);
		return list.Find((RankQueryItem rankQueryItem) => rankQueryItem.QueryTime == dt).Rank;
	}

	public int _0024Ilb(DateTime p1)
	{
		if (RankQueryItems == null)
		{
			return int.MinValue;
		}
		List<RankQueryItem> list = RankQueryItems.FindAll((RankQueryItem rankQueryItem) => rankQueryItem.QueryTime.Date == p1.Date);
		if (list.Count == 0)
		{
			return int.MinValue;
		}
		DateTime dt = list.Max((RankQueryItem rankQueryItem) => rankQueryItem.QueryTime);
		return list.Find((RankQueryItem rankQueryItem) => rankQueryItem.QueryTime == dt).RankCount;
	}

	public void _0024jlb(DateTime p1, int p2, int p3)
	{
		RankQueryItem rankQueryItem = RankQueryItems.Find((RankQueryItem rankQueryItem2) => rankQueryItem2.QueryTime.Date == p1.Date);
		if (rankQueryItem != null)
		{
			rankQueryItem.Rank = p2;
			rankQueryItem.QueryTime = p1;
			rankQueryItem.RankCount = p3;
			return;
		}
		if (RankQueryItems.Count >= 2)
		{
			_0024hlb();
		}
		_0024Glb(new RankQueryItem
		{
			QueryTime = p1,
			Rank = p2,
			RankCount = p3
		});
	}
}
