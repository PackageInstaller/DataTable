using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class RankingListInfo
{
	[CompilerGenerated]
	private RankingListType _0024HOA;

	[CompilerGenerated]
	private int _0024iOA;

	[CompilerGenerated]
	private int _0024IOA;

	[CompilerGenerated]
	private int _0024jOA;

	[CompilerGenerated]
	private int _0024JOA;

	[CompilerGenerated]
	private List<RankingListPlayerInfo> _0024kOA;

	[CompilerGenerated]
	private List<GuildSimpleInfo> _0024KOA;

	[CompilerGenerated]
	private int _0024lOA;

	public RankingListType RankingListType
	{
		[CompilerGenerated]
		get
		{
			return _0024HOA;
		}
		[CompilerGenerated]
		set
		{
			_0024HOA = value;
		}
	}

	public int P1
	{
		[CompilerGenerated]
		get
		{
			return _0024iOA;
		}
		[CompilerGenerated]
		set
		{
			_0024iOA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024IOA;
		}
		[CompilerGenerated]
		set
		{
			_0024IOA = value;
		}
	}

	public int CurrRank
	{
		[CompilerGenerated]
		get
		{
			return _0024jOA;
		}
		[CompilerGenerated]
		set
		{
			_0024jOA = value;
		}
	}

	public int LastRank
	{
		[CompilerGenerated]
		get
		{
			return _0024JOA;
		}
		[CompilerGenerated]
		set
		{
			_0024JOA = value;
		}
	}

	public List<RankingListPlayerInfo> PlayerList
	{
		[CompilerGenerated]
		get
		{
			return _0024kOA;
		}
		[CompilerGenerated]
		set
		{
			_0024kOA = value;
		}
	}

	public List<GuildSimpleInfo> GuildList
	{
		[CompilerGenerated]
		get
		{
			return _0024KOA;
		}
		[CompilerGenerated]
		set
		{
			_0024KOA = value;
		}
	}

	public int RankCount
	{
		[CompilerGenerated]
		get
		{
			return _0024lOA;
		}
		[CompilerGenerated]
		set
		{
			_0024lOA = value;
		}
	}

	public override string ToString()
	{
		return $"RankingListType={RankingListType} Score={Score} CurrRank={CurrRank} LastRank={LastRank} P1={P1}";
	}
}
