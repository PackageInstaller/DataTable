using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenBattleCheckResultInfo
{
	[CompilerGenerated]
	private int _0024KsA;

	[CompilerGenerated]
	private bool _0024lsA;

	[CompilerGenerated]
	private List<int> _0024LsA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024msA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024KsA;
		}
		[CompilerGenerated]
		set
		{
			_0024KsA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024lsA;
		}
		[CompilerGenerated]
		set
		{
			_0024lsA = value;
		}
	}

	public List<int> GainAchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024LsA;
		}
		[CompilerGenerated]
		set
		{
			_0024LsA = value;
		}
	}

	public BattleResultStatInfo Stat
	{
		[CompilerGenerated]
		get
		{
			return _0024msA;
		}
		[CompilerGenerated]
		set
		{
			_0024msA = value;
		}
	}

	public SouShenBattleCheckResultInfo()
	{
		ErrCode = 0;
		IsWin = false;
		GainAchievementIds = new List<int>();
	}
}
