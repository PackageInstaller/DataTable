using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PlayerBasicRedPointInfo
{
	public HashSet<int> RedPoints = new HashSet<int>();

	[CompilerGenerated]
	private bool _0024UnA;

	public bool Inited
	{
		[CompilerGenerated]
		get
		{
			return _0024UnA;
		}
		[CompilerGenerated]
		set
		{
			_0024UnA = value;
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

	public bool _0024Nkb()
	{
		if (_0024okb())
		{
			return false;
		}
		return !RedPoints.Contains(1);
	}

	public bool _0024okb()
	{
		return RedPoints.Contains(2);
	}

	public bool _0024Okb(RedPointType _1)
	{
		return RedPoints.Contains((int)_1);
	}
}
