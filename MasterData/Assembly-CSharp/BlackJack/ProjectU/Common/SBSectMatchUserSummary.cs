using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectMatchUserSummary
{
	[CompilerGenerated]
	private int _0024qPA;

	[CompilerGenerated]
	private SBSectDefencePlayerInfo _0024QPA;

	[CompilerGenerated]
	private SBSectDefencePlayerSummaryInfo _0024rPA;

	public int CurRank
	{
		[CompilerGenerated]
		get
		{
			return _0024qPA;
		}
		[CompilerGenerated]
		set
		{
			_0024qPA = value;
		}
	}

	public SBSectDefencePlayerInfo DefencePlayerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024QPA;
		}
		[CompilerGenerated]
		private set
		{
			_0024QPA = value;
		}
	}

	public SBSectDefencePlayerSummaryInfo DefencePlayerSummaryInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024rPA;
		}
		[CompilerGenerated]
		private set
		{
			_0024rPA = value;
		}
	}

	public SBSectMatchUserSummary(SBSectDefencePlayerInfo _1, SBSectDefencePlayerSummaryInfo _1, int _1 = 0)
	{
		DefencePlayerInfo = _1;
		DefencePlayerSummaryInfo = _1;
		CurRank = _1;
	}
}
