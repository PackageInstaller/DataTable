using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WuDaoCupSectPassRecord : IComparable<WuDaoCupSectPassRecord>
{
	[CompilerGenerated]
	private int _0024FWA;

	[CompilerGenerated]
	private int _0024gWA;

	[CompilerGenerated]
	private int _0024GWA;

	public int SectId
	{
		[CompilerGenerated]
		get
		{
			return _0024FWA;
		}
		[CompilerGenerated]
		set
		{
			_0024FWA = value;
		}
	}

	public int Difficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024gWA;
		}
		[CompilerGenerated]
		set
		{
			_0024gWA = value;
		}
	}

	public int ProsperityLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024GWA;
		}
		[CompilerGenerated]
		set
		{
			_0024GWA = value;
		}
	}

	public int CompareTo(WuDaoCupSectPassRecord p1)
	{
		if (p1 == null)
		{
			return 1;
		}
		if (Difficulty < p1.Difficulty)
		{
			return -1;
		}
		return ProsperityLevel - p1.ProsperityLevel;
	}

	[SpecialName]
	public static bool _0024RNb(WuDaoCupSectPassRecord p1, WuDaoCupSectPassRecord p2)
	{
		return p1.CompareTo(p2) < 0;
	}

	[SpecialName]
	public static bool _0024sNb(WuDaoCupSectPassRecord p1, WuDaoCupSectPassRecord p2)
	{
		return p1.CompareTo(p2) > 0;
	}
}
