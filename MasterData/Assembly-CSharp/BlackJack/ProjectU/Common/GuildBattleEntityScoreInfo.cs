using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityScoreInfo : GuildBattleEntityInfoBase
{
	[CompilerGenerated]
	private int _0024HiA;

	[CompilerGenerated]
	private int _0024iiA;

	public DateTime LastScoreUpdateTime = DateTime.MaxValue;

	public DateTime ReachDestinationTime = DateTime.MaxValue;

	public int LastBattleStageRank = -1;

	[CompilerGenerated]
	private int _0024IiA;

	[CompilerGenerated]
	private int _0024jiA;

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024HiA;
		}
		[CompilerGenerated]
		set
		{
			_0024HiA = value;
		}
	}

	public int Distance
	{
		[CompilerGenerated]
		get
		{
			return _0024iiA;
		}
		[CompilerGenerated]
		set
		{
			_0024iiA = value;
		}
	}

	public int LastBattleStageDistanceAddByFormation
	{
		[CompilerGenerated]
		get
		{
			return _0024IiA;
		}
		[CompilerGenerated]
		set
		{
			_0024IiA = value;
		}
	}

	public int SeasonTotalScore
	{
		[CompilerGenerated]
		get
		{
			return _0024jiA;
		}
		[CompilerGenerated]
		set
		{
			_0024jiA = value;
		}
	}
}
