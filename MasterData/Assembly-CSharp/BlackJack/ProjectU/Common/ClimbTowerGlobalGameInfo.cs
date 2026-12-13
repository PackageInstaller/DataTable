using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ClimbTowerGlobalGameInfo
{
	[CompilerGenerated]
	private int _0024fDA;

	[CompilerGenerated]
	private int _0024FDA;

	public Dictionary<int, int> EventCompletedCountRecord = new Dictionary<int, int>();

	[CompilerGenerated]
	private int _0024gDA;

	[CompilerGenerated]
	private int _0024GDA;

	public int TowerId
	{
		[CompilerGenerated]
		get
		{
			return _0024fDA;
		}
		[CompilerGenerated]
		set
		{
			_0024fDA = value;
		}
	}

	public int UnlockedDifficulty
	{
		[CompilerGenerated]
		get
		{
			return _0024FDA;
		}
		[CompilerGenerated]
		set
		{
			_0024FDA = value;
		}
	}

	public int DailyChallengeCount
	{
		[CompilerGenerated]
		get
		{
			return _0024gDA;
		}
		[CompilerGenerated]
		set
		{
			_0024gDA = value;
		}
	}

	public int FinishCount
	{
		[CompilerGenerated]
		get
		{
			return _0024GDA;
		}
		[CompilerGenerated]
		set
		{
			_0024GDA = value;
		}
	}
}
