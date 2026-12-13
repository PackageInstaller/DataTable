using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectMatchUserSummary
{
	[CompilerGenerated]
	private int _0024AQA;

	[CompilerGenerated]
	private SBSectDefencePlayerInfo _0024bQA;

	[CompilerGenerated]
	private SBSectDefencePlayerSummaryInfo _0024BQA;

	public int CurRank
	{
		[CompilerGenerated]
		get
		{
			return _0024AQA;
		}
		[CompilerGenerated]
		set
		{
			_0024AQA = value;
		}
	}

	public SBSectDefencePlayerInfo DefencePlayerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024bQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024bQA = value;
		}
	}

	public SBSectDefencePlayerSummaryInfo DefencePlayerSummaryInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024BQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024BQA = value;
		}
	}

	public SBSectMatchUserSummary(SBSectDefencePlayerInfo _1, SBSectDefencePlayerSummaryInfo _1, int _1 = 0)
	{
		DefencePlayerInfo = _1;
		DefencePlayerSummaryInfo = _1;
		CurRank = _1;
	}
}
