using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class PlayerBasicRedPointInfo
{
	public HashSet<int> RedPoints = new HashSet<int>();

	[CompilerGenerated]
	private bool _0024yoA;

	public bool Inited
	{
		[CompilerGenerated]
		get
		{
			return _0024yoA;
		}
		[CompilerGenerated]
		set
		{
			_0024yoA = value;
		}
	}

	public PlayerBasicRedPointInfo()
	{
	}

	public PlayerBasicRedPointInfo(PlayerBasicRedPointInfo p1)
	{
		RedPoints = new HashSet<int>(p1.RedPoints);
		Inited = p1.Inited;
	}

	public bool _0024xKb()
	{
		if (_0024XKb())
		{
			return false;
		}
		return !RedPoints.Contains(1);
	}

	public bool _0024XKb()
	{
		return RedPoints.Contains(2);
	}

	public bool _0024yKb(RedPointType p1)
	{
		return RedPoints.Contains((int)p1);
	}
}
