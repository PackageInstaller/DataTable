using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class PlayerDiceInfo
{
	[CompilerGenerated]
	private int _0024peA;

	[CompilerGenerated]
	private int _0024PeA;

	[CompilerGenerated]
	private int _0024qeA;

	[CompilerGenerated]
	private int _0024QeA;

	[CompilerGenerated]
	private int _0024reA;

	[CompilerGenerated]
	private int _0024ReA;

	public List<int> ClaimedRoundList = new List<int>();

	public List<DiceHistoryInfo> DiceHistoryList = new List<DiceHistoryInfo>();

	public int ActivityId
	{
		[CompilerGenerated]
		get
		{
			return _0024peA;
		}
		[CompilerGenerated]
		set
		{
			_0024peA = value;
		}
	}

	public int FreeCount
	{
		[CompilerGenerated]
		get
		{
			return _0024PeA;
		}
		[CompilerGenerated]
		set
		{
			_0024PeA = value;
		}
	}

	public int CurrentSlot
	{
		[CompilerGenerated]
		get
		{
			return _0024qeA;
		}
		[CompilerGenerated]
		set
		{
			_0024qeA = value;
		}
	}

	public int DiceRound
	{
		[CompilerGenerated]
		get
		{
			return _0024QeA;
		}
		[CompilerGenerated]
		set
		{
			_0024QeA = value;
		}
	}

	public int LuckyValue
	{
		[CompilerGenerated]
		get
		{
			return _0024reA;
		}
		[CompilerGenerated]
		set
		{
			_0024reA = value;
		}
	}

	public int DailyRollCount
	{
		[CompilerGenerated]
		get
		{
			return _0024ReA;
		}
		[CompilerGenerated]
		set
		{
			_0024ReA = value;
		}
	}

	public void _0024sGb(int _1)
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
