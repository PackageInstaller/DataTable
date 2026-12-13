using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PlayerDiceInfo
{
	[CompilerGenerated]
	private int _0024seA;

	[CompilerGenerated]
	private int _0024SeA;

	[CompilerGenerated]
	private int _0024teA;

	[CompilerGenerated]
	private int _0024TeA;

	[CompilerGenerated]
	private int _0024ueA;

	[CompilerGenerated]
	private int _0024UeA;

	public List<int> ClaimedRoundList = new List<int>();

	public List<DiceHistoryInfo> DiceHistoryList = new List<DiceHistoryInfo>();

	public int ActivityId
	{
		[CompilerGenerated]
		get
		{
			return _0024seA;
		}
		[CompilerGenerated]
		set
		{
			_0024seA = value;
		}
	}

	public int FreeCount
	{
		[CompilerGenerated]
		get
		{
			return _0024SeA;
		}
		[CompilerGenerated]
		set
		{
			_0024SeA = value;
		}
	}

	public int CurrentSlot
	{
		[CompilerGenerated]
		get
		{
			return _0024teA;
		}
		[CompilerGenerated]
		set
		{
			_0024teA = value;
		}
	}

	public int DiceRound
	{
		[CompilerGenerated]
		get
		{
			return _0024TeA;
		}
		[CompilerGenerated]
		set
		{
			_0024TeA = value;
		}
	}

	public int LuckyValue
	{
		[CompilerGenerated]
		get
		{
			return _0024ueA;
		}
		[CompilerGenerated]
		set
		{
			_0024ueA = value;
		}
	}

	public int DailyRollCount
	{
		[CompilerGenerated]
		get
		{
			return _0024UeA;
		}
		[CompilerGenerated]
		set
		{
			_0024UeA = value;
		}
	}

	public void _0024UGb(int _1)
	{
		ActivityId = _1;
		FreeCount = 0;
		CurrentSlot = 0;
		DiceRound = 0;
		LuckyValue = 0;
		DailyRollCount = 0;
		ClaimedRoundList.Clear();
		DiceHistoryList.Clear();
	}
}
