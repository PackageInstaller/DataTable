using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class SouShenPVPFastMatchingInfo
{
	[CompilerGenerated]
	private string _0024LSA;

	[CompilerGenerated]
	private BattleType _0024mSA;

	[CompilerGenerated]
	private DateTime _0024MSA;

	[CompilerGenerated]
	private DateTime _0024nSA;

	[CompilerGenerated]
	private SouShenPVPFastMatchingStatus _0024NSA;

	[CompilerGenerated]
	private FormationPlayerInfo _0024oSA;

	[CompilerGenerated]
	private SouShenCardGroupInfo _0024OSA;

	[CompilerGenerated]
	private int _0024pSA;

	public string UserId
	{
		[CompilerGenerated]
		get
		{
			return _0024LSA;
		}
		[CompilerGenerated]
		set
		{
			_0024LSA = value;
		}
	}

	public BattleType BattleType
	{
		[CompilerGenerated]
		get
		{
			return _0024mSA;
		}
		[CompilerGenerated]
		set
		{
			_0024mSA = value;
		}
	}

	public DateTime StartMatchTime
	{
		[CompilerGenerated]
		get
		{
			return _0024MSA;
		}
		[CompilerGenerated]
		set
		{
			_0024MSA = value;
		}
	}

	public DateTime MatchedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024nSA;
		}
		[CompilerGenerated]
		set
		{
			_0024nSA = value;
		}
	}

	public SouShenPVPFastMatchingStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024NSA;
		}
		[CompilerGenerated]
		set
		{
			_0024NSA = value;
		}
	}

	public FormationPlayerInfo PlayerInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024oSA;
		}
		[CompilerGenerated]
		set
		{
			_0024oSA = value;
		}
	}

	public SouShenCardGroupInfo CardGroupInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024OSA;
		}
		[CompilerGenerated]
		set
		{
			_0024OSA = value;
		}
	}

	public int UsedAlterEffectId
	{
		[CompilerGenerated]
		get
		{
			return _0024pSA;
		}
		[CompilerGenerated]
		set
		{
			_0024pSA = value;
		}
	}

	public bool _0024hMb(DateTime p1, int p2)
	{
		if (Status != SouShenPVPFastMatchingStatus.Waiting)
		{
			return false;
		}
		return p1 > StartMatchTime.AddSeconds(p2);
	}

	public bool _0024HMb(DateTime p1, int p2)
	{
		if (Status != SouShenPVPFastMatchingStatus.Matched)
		{
			return false;
		}
		return p1 > MatchedTime.AddSeconds(p2);
	}
}
