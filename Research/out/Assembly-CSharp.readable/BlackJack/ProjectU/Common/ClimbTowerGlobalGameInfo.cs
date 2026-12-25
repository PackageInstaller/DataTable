using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerGlobalGameInfo
{
	[CompilerGenerated]
	private int _0024xDA;

	[CompilerGenerated]
	private int _0024XDA;

	public Dictionary<int, int> EventCompletedCountRecord = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024yDA;

	[CompilerGenerated]
	private int _0024YDA;

	public int TowerId
	{
		[CompilerGenerated]
		get
		{
			return _0024xDA;
		}
		[CompilerGenerated]
		set
		{
			_0024xDA = value;
		}
	}

	public int UnlockedDifficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024XDA;
		}
		[CompilerGenerated]
		set
		{
			_0024XDA = value;
		}
	}

	public int DailyChallengeCount
	{
		[CompilerGenerated]
		get
		{
			return _0024yDA;
		}
		[CompilerGenerated]
		set
		{
			_0024yDA = value;
		}
	}

	public int FinishCount
	{
		[CompilerGenerated]
		get
		{
			return _0024YDA;
		}
		[CompilerGenerated]
		set
		{
			_0024YDA = value;
		}
	}
}
