using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class RankingListInfo
{
	[CompilerGenerated]
	private RankingListType _0024OoA;

	[CompilerGenerated]
	private int _0024poA;

	[CompilerGenerated]
	private int _0024PoA;

	[CompilerGenerated]
	private int _0024qoA;

	[CompilerGenerated]
	private int _0024QoA;

	[CompilerGenerated]
	private List<RankingListPlayerInfo> _0024roA;

	[CompilerGenerated]
	private List<GuildSimpleInfo> _0024RoA;

	[CompilerGenerated]
	private int _0024soA;

	public RankingListType RankingListType
	{
		[CompilerGenerated]
		get
		{
			return _0024OoA;
		}
		[CompilerGenerated]
		set
		{
			_0024OoA = value;
		}
	}

	public int P1
	{
		[CompilerGenerated]
		get
		{
			return _0024poA;
		}
		[CompilerGenerated]
		set
		{
			_0024poA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024PoA;
		}
		[CompilerGenerated]
		set
		{
			_0024PoA = value;
		}
	}

	public int CurrRank
	{
		[CompilerGenerated]
		get
		{
			return _0024qoA;
		}
		[CompilerGenerated]
		set
		{
			_0024qoA = value;
		}
	}

	public int LastRank
	{
		[CompilerGenerated]
		get
		{
			return _0024QoA;
		}
		[CompilerGenerated]
		set
		{
			_0024QoA = value;
		}
	}

	public List<RankingListPlayerInfo> PlayerList
	{
		[CompilerGenerated]
		get
		{
			return _0024roA;
		}
		[CompilerGenerated]
		set
		{
			_0024roA = value;
		}
	}

	public List<GuildSimpleInfo> GuildList
	{
		[CompilerGenerated]
		get
		{
			return _0024RoA;
		}
		[CompilerGenerated]
		set
		{
			_0024RoA = value;
		}
	}

	public int RankCount
	{
		[CompilerGenerated]
		get
		{
			return _0024soA;
		}
		[CompilerGenerated]
		set
		{
			_0024soA = value;
		}
	}

	public override string ToString()
	{
		return $"RankingListType={RankingListType} Score={Score} CurrRank={CurrRank} LastRank={LastRank} P1={P1}";
	}
}
