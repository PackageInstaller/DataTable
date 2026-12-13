using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerGlobalGameInfo
{
	[CompilerGenerated]
	private int _0024cDA;

	[CompilerGenerated]
	private int _0024CDA;

	public Dictionary<int, int> EventCompletedCountRecord = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024dDA;

	[CompilerGenerated]
	private int _0024DDA;

	public int TowerId
	{
		[CompilerGenerated]
		get
		{
			return _0024cDA;
		}
		[CompilerGenerated]
		set
		{
			_0024cDA = value;
		}
	}

	public int UnlockedDifficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024CDA;
		}
		[CompilerGenerated]
		set
		{
			_0024CDA = value;
		}
	}

	public int DailyChallengeCount
	{
		[CompilerGenerated]
		get
		{
			return _0024dDA;
		}
		[CompilerGenerated]
		set
		{
			_0024dDA = value;
		}
	}

	public int FinishCount
	{
		[CompilerGenerated]
		get
		{
			return _0024DDA;
		}
		[CompilerGenerated]
		set
		{
			_0024DDA = value;
		}
	}
}
