using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WuDaoCupSectPassRecord : IComparable<WuDaoCupSectPassRecord>
{
	[CompilerGenerated]
	private int _0024tuA;

	[CompilerGenerated]
	private int _0024TuA;

	[CompilerGenerated]
	private int _0024uuA;

	public int SectId
	{
		[CompilerGenerated]
		get
		{
			return _0024tuA;
		}
		[CompilerGenerated]
		set
		{
			_0024tuA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024TuA;
		}
		[CompilerGenerated]
		set
		{
			_0024TuA = value;
		}
	}

	public int ProsperityLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024uuA;
		}
		[CompilerGenerated]
		set
		{
			_0024uuA = value;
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
	public static bool _0024inb(WuDaoCupSectPassRecord _1, WuDaoCupSectPassRecord _1)
	{
		return _1.CompareTo(_1) < 0;
	}

	[SpecialName]
	public static bool _0024Inb(WuDaoCupSectPassRecord _1, WuDaoCupSectPassRecord _1)
	{
		return _1.CompareTo(_1) > 0;
	}
}
