using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenPVPFastMatchingInfo
{
	[CompilerGenerated]
	private string _0024SsA;

	[CompilerGenerated]
	private BattleType _0024tsA;

	[CompilerGenerated]
	private DateTime _0024TsA;

	[CompilerGenerated]
	private DateTime _0024usA;

	[CompilerGenerated]
	private SouShenPVPFastMatchingStatus _0024UsA;

	[CompilerGenerated]
	private FormationPlayerInfo _0024vsA;

	[CompilerGenerated]
	private SouShenCardGroupInfo _0024VsA;

	[CompilerGenerated]
	private int _0024wsA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024SsA;
		}
		[CompilerGenerated]
		set
		{
			_0024SsA = value;
		}
	}

	public BattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024tsA;
		}
		[CompilerGenerated]
		set
		{
			_0024tsA = value;
		}
	}

	public DateTime StartMatchTime
	{
		[CompilerGenerated]
		get
		{
			return _0024TsA;
		}
		[CompilerGenerated]
		set
		{
			_0024TsA = value;
		}
	}

	public DateTime MatchedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024usA;
		}
		[CompilerGenerated]
		set
		{
			_0024usA = value;
		}
	}

	public SouShenPVPFastMatchingStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024UsA;
		}
		[CompilerGenerated]
		set
		{
			_0024UsA = value;
		}
	}

	public FormationPlayerInfo PlayerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024vsA;
		}
		[CompilerGenerated]
		set
		{
			_0024vsA = value;
		}
	}

	public SouShenCardGroupInfo CardGroupInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024VsA;
		}
		[CompilerGenerated]
		set
		{
			_0024VsA = value;
		}
	}

	public int UsedAlterEffectId
	{
		[CompilerGenerated]
		get
		{
			return _0024wsA;
		}
		[CompilerGenerated]
		set
		{
			_0024wsA = value;
		}
	}

	public bool _0024bmb(DateTime _1, int _1)
	{
		if (Status != SouShenPVPFastMatchingStatus.Waiting)
		{
			return false;
		}
		return _1 > StartMatchTime.AddSeconds(_1);
	}

	public bool _0024Bmb(DateTime _1, int _1)
	{
		if (Status != SouShenPVPFastMatchingStatus.Matched)
		{
			return false;
		}
		return _1 > MatchedTime.AddSeconds(_1);
	}
}
