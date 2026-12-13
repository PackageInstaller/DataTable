using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class SouShenBattleCheckResultInfo
{
	[CompilerGenerated]
	private int _0024aRA;

	[CompilerGenerated]
	private bool _0024ARA;

	[CompilerGenerated]
	private List<int> _0024bRA;

	[CompilerGenerated]
	private BattleResultStatInfo _0024BRA;

	public int ErrCode
	{
		[CompilerGenerated]
		get
		{
			return _0024aRA;
		}
		[CompilerGenerated]
		set
		{
			_0024aRA = value;
		}
	}

	public bool IsWin
	{
		[CompilerGenerated]
		get
		{
			return _0024ARA;
		}
		[CompilerGenerated]
		set
		{
			_0024ARA = value;
		}
	}

	public List<int> GainAchievementIds
	{
		[CompilerGenerated]
		get
		{
			return _0024bRA;
		}
		[CompilerGenerated]
		set
		{
			_0024bRA = value;
		}
	}

	public BattleResultStatInfo Stat
	{
		[CompilerGenerated]
		get
		{
			return _0024BRA;
		}
		[CompilerGenerated]
		set
		{
			_0024BRA = value;
		}
	}

	public SouShenBattleCheckResultInfo()
	{
		ErrCode = 0;
		IsWin = false;
		GainAchievementIds = new List<int>();
	}
}
