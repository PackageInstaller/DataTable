using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SBSectMatchUserSummary
{
	[CompilerGenerated]
	private int _0024TQA;

	[CompilerGenerated]
	private SBSectDefencePlayerInfo _0024uQA;

	[CompilerGenerated]
	private SBSectDefencePlayerSummaryInfo _0024UQA;

	public int CurRank
	{
		[CompilerGenerated]
		get
		{
			return _0024TQA;
		}
		[CompilerGenerated]
		set
		{
			_0024TQA = value;
		}
	}

	public SBSectDefencePlayerInfo DefencePlayerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024uQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024uQA = value;
		}
	}

	public SBSectDefencePlayerSummaryInfo DefencePlayerSummaryInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024UQA;
		}
		[CompilerGenerated]
		private set
		{
			_0024UQA = value;
		}
	}

	public SBSectMatchUserSummary(SBSectDefencePlayerInfo p1, SBSectDefencePlayerSummaryInfo p2, int p3 = 0)
	{
		DefencePlayerInfo = p1;
		DefencePlayerSummaryInfo = p2;
		CurRank = p3;
	}
}
