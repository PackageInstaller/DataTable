using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityScoreInfo : GuildBattleEntityInfoBase
{
	[CompilerGenerated]
	private int _0024KiA;

	[CompilerGenerated]
	private int _0024liA;

	public DateTime LastScoreUpdateTime = DateTime.MaxValue;

	public DateTime ReachDestinationTime = DateTime.MaxValue;

	public int LastBattleStageRank = -1;

	[CompilerGenerated]
	private int _0024LiA;

	[CompilerGenerated]
	private int _0024miA;

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024KiA;
		}
		[CompilerGenerated]
		set
		{
			_0024KiA = value;
		}
	}

	public int Distance
	{
		[CompilerGenerated]
		get
		{
			return _0024liA;
		}
		[CompilerGenerated]
		set
		{
			_0024liA = value;
		}
	}

	public int LastBattleStageDistanceAddByFormation
	{
		[CompilerGenerated]
		get
		{
			return _0024LiA;
		}
		[CompilerGenerated]
		set
		{
			_0024LiA = value;
		}
	}

	public int SeasonTotalScore
	{
		[CompilerGenerated]
		get
		{
			return _0024miA;
		}
		[CompilerGenerated]
		set
		{
			_0024miA = value;
		}
	}
}
