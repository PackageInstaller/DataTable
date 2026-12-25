using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityScoreInfo : GuildBattleEntityInfoBase
{
	[CompilerGenerated]
	private int _0024CIA;

	[CompilerGenerated]
	private int _0024dIA;

	public DateTime LastScoreUpdateTime = DateTime.MaxValue;

	public DateTime ReachDestinationTime = DateTime.MaxValue;

	public int LastBattleStageRank = -1;

	[CompilerGenerated]
	private int _0024DIA;

	[CompilerGenerated]
	private int _0024eIA;

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024CIA;
		}
		[CompilerGenerated]
		set
		{
			_0024CIA = value;
		}
	}

	public int Distance
	{
		[CompilerGenerated]
		get
		{
			return _0024dIA;
		}
		[CompilerGenerated]
		set
		{
			_0024dIA = value;
		}
	}

	public int LastBattleStageDistanceAddByFormation
	{
		[CompilerGenerated]
		get
		{
			return _0024DIA;
		}
		[CompilerGenerated]
		set
		{
			_0024DIA = value;
		}
	}

	public int SeasonTotalScore
	{
		[CompilerGenerated]
		get
		{
			return _0024eIA;
		}
		[CompilerGenerated]
		set
		{
			_0024eIA = value;
		}
	}
}
