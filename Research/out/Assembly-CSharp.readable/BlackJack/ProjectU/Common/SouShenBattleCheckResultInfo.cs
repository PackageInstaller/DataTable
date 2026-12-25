using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenBattleCheckResultInfo
{
	[CompilerGenerated]
	private int _0024DSA;

	[CompilerGenerated]
	private bool _0024eSA;

	[CompilerGenerated]
	private List<int> _0024ESA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024fSA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024DSA;
		}
		[CompilerGenerated]
		set
		{
			_0024DSA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024eSA;
		}
		[CompilerGenerated]
		set
		{
			_0024eSA = value;
		}
	}

	public List<int> GainAchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024ESA;
		}
		[CompilerGenerated]
		set
		{
			_0024ESA = value;
		}
	}

	public BattleResultStatInfo Stat
	{
		[CompilerGenerated]
		get
		{
			return _0024fSA;
		}
		[CompilerGenerated]
		set
		{
			_0024fSA = value;
		}
	}

	public SouShenBattleCheckResultInfo()
	{
		ErrCode = 0;
		IsWin = false;
		GainAchievementIds = new List<int>();
	}
}
