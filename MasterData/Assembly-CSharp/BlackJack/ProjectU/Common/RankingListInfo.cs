using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class RankingListInfo
{
	[CompilerGenerated]
	private RankingListType _0024eNA;

	[CompilerGenerated]
	private int _0024ENA;

	[CompilerGenerated]
	private int _0024fNA;

	[CompilerGenerated]
	private int _0024FNA;

	[CompilerGenerated]
	private int _0024gNA;

	[CompilerGenerated]
	private List<RankingListPlayerInfo> _0024GNA;

	[CompilerGenerated]
	private List<GuildSimpleInfo> _0024hNA;

	[CompilerGenerated]
	private int _0024HNA;

	public RankingListType RankingListType
	{
		[CompilerGenerated]
		get
		{
			return _0024eNA;
		}
		[CompilerGenerated]
		set
		{
			_0024eNA = value;
		}
	}

	public int P1
	{
		[CompilerGenerated]
		get
		{
			return _0024ENA;
		}
		[CompilerGenerated]
		set
		{
			_0024ENA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024fNA;
		}
		[CompilerGenerated]
		set
		{
			_0024fNA = value;
		}
	}

	public int CurrRank
	{
		[CompilerGenerated]
		get
		{
			return _0024FNA;
		}
		[CompilerGenerated]
		set
		{
			_0024FNA = value;
		}
	}

	public int LastRank
	{
		[CompilerGenerated]
		get
		{
			return _0024gNA;
		}
		[CompilerGenerated]
		set
		{
			_0024gNA = value;
		}
	}

	public List<RankingListPlayerInfo> PlayerList
	{
		[CompilerGenerated]
		get
		{
			return _0024GNA;
		}
		[CompilerGenerated]
		set
		{
			_0024GNA = value;
		}
	}

	public List<GuildSimpleInfo> GuildList
	{
		[CompilerGenerated]
		get
		{
			return _0024hNA;
		}
		[CompilerGenerated]
		set
		{
			_0024hNA = value;
		}
	}

	public int RankCount
	{
		[CompilerGenerated]
		get
		{
			return _0024HNA;
		}
		[CompilerGenerated]
		set
		{
			_0024HNA = value;
		}
	}

	public override string ToString()
	{
		return $"RankingListType={RankingListType} Score={Score} CurrRank={CurrRank} LastRank={LastRank} P1={P1}";
	}
}
