using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WuDaoCupSectPassRecord : IComparable<WuDaoCupSectPassRecord>
{
	[CompilerGenerated]
	private int _0024kwA;

	[CompilerGenerated]
	private int _0024KwA;

	[CompilerGenerated]
	private int _0024lwA;

	public int SectId
	{
		[CompilerGenerated]
		get
		{
			return _0024kwA;
		}
		[CompilerGenerated]
		set
		{
			_0024kwA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024KwA;
		}
		[CompilerGenerated]
		set
		{
			_0024KwA = value;
		}
	}

	public int ProsperityLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024lwA;
		}
		[CompilerGenerated]
		set
		{
			_0024lwA = value;
		}
	}

	public int CompareTo(WuDaoCupSectPassRecord _1)
	{
		if (_1 == null)
		{
			return 1;
		}
		if (Difficulty < _1.Difficulty)
		{
			return -1;
		}
		return ProsperityLevel - _1.ProsperityLevel;
	}

	[SpecialName]
	public static bool _0024Lnb(WuDaoCupSectPassRecord _1, WuDaoCupSectPassRecord _1)
	{
		return _1.CompareTo(_1) < 0;
	}

	[SpecialName]
	public static bool _0024mnb(WuDaoCupSectPassRecord _1, WuDaoCupSectPassRecord _1)
	{
		return _1.CompareTo(_1) > 0;
	}
}
