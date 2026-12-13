using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PlayerBasicRedPointInfo
{
	public HashSet<int> RedPoints = new HashSet<int>();

	[CompilerGenerated]
	private bool _0024foA;

	public bool Inited
	{
		[CompilerGenerated]
		get
		{
			return _0024foA;
		}
		[CompilerGenerated]
		set
		{
			_0024foA = value;
		}
	}

	public PlayerBasicRedPointInfo()
	{
	}

	public PlayerBasicRedPointInfo(PlayerBasicRedPointInfo _1)
	{
		RedPoints = new HashSet<int>(_1.RedPoints);
		Inited = _1.Inited;
	}

	public bool _0024rkb()
	{
		if (_0024Rkb())
		{
			return false;
		}
		return !RedPoints.Contains(1);
	}

	public bool _0024Rkb()
	{
		return RedPoints.Contains(2);
	}

	public bool _0024skb(RedPointType _1)
	{
		return RedPoints.Contains((int)_1);
	}
}
