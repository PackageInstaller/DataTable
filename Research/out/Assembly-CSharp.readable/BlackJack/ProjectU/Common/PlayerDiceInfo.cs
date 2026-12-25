using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PlayerDiceInfo
{
	[CompilerGenerated]
	private int _0024kEA;

	[CompilerGenerated]
	private int _0024KEA;

	[CompilerGenerated]
	private int _0024lEA;

	[CompilerGenerated]
	private int _0024LEA;

	[CompilerGenerated]
	private int _0024mEA;

	[CompilerGenerated]
	private int _0024MEA;

	public List<int> ClaimedRoundList = new List<int>();

	public List<DiceHistoryInfo> DiceHistoryList = new List<DiceHistoryInfo>();

	public int ActivityId
	{
		[CompilerGenerated]
		get
		{
			return _0024kEA;
		}
		[CompilerGenerated]
		set
		{
			_0024kEA = value;
		}
	}

	public int FreeCount
	{
		[CompilerGenerated]
		get
		{
			return _0024KEA;
		}
		[CompilerGenerated]
		set
		{
			_0024KEA = value;
		}
	}

	public int CurrentSlot
	{
		[CompilerGenerated]
		get
		{
			return _0024lEA;
		}
		[CompilerGenerated]
		set
		{
			_0024lEA = value;
		}
	}

	public int DiceRound
	{
		[CompilerGenerated]
		get
		{
			return _0024LEA;
		}
		[CompilerGenerated]
		set
		{
			_0024LEA = value;
		}
	}

	public int LuckyValue
	{
		[CompilerGenerated]
		get
		{
			return _0024mEA;
		}
		[CompilerGenerated]
		set
		{
			_0024mEA = value;
		}
	}

	public int DailyRollCount
	{
		[CompilerGenerated]
		get
		{
			return _0024MEA;
		}
		[CompilerGenerated]
		set
		{
			_0024MEA = value;
		}
	}

	public void _0024AHb(int p1)
	{
		ActivityId = p1;
		FreeCount = 0;
		CurrentSlot = 0;
		DiceRound = 0;
		LuckyValue = 0;
		DailyRollCount = 0;
		ClaimedRoundList.Clear();
		DiceHistoryList.Clear();
	}
}
