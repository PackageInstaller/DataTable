using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawPeakArenaExtraInfo
{
	[CompilerGenerated]
	private int _0024MhA;

	[CompilerGenerated]
	private int _0024nhA;

	[CompilerGenerated]
	private int _0024NhA;

	[CompilerGenerated]
	private int _0024ohA;

	[CompilerGenerated]
	private long _0024OhA;

	public List<CharInstanceInfo> SelfPlayerBox = new List<CharInstanceInfo>();

	public List<CharInstanceInfo> PublicPlayerBox = new List<CharInstanceInfo>();

	public List<CharInstanceInfo> PrepareTeamBox = new List<CharInstanceInfo>();

	public List<CharInstanceInfo> AllPublicPlayerBox = new List<CharInstanceInfo>();

	public List<int> InitSelfCharIds = new List<int>();

	public List<int> InitPublicCharIds = new List<int>();

	public List<int> InitPrepareCharIds = new List<int>();

	[CompilerGenerated]
	private int _0024phA;

	public List<int> AchieveTagIds = new List<int>();

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024MhA;
		}
		[CompilerGenerated]
		set
		{
			_0024MhA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024nhA;
		}
		[CompilerGenerated]
		set
		{
			_0024nhA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024NhA;
		}
		[CompilerGenerated]
		set
		{
			_0024NhA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024ohA;
		}
		[CompilerGenerated]
		set
		{
			_0024ohA = value;
		}
	}

	public long WaitingTime
	{
		[CompilerGenerated]
		get
		{
			return _0024OhA;
		}
		[CompilerGenerated]
		set
		{
			_0024OhA = value;
		}
	}

	public int MatchWinCount
	{
		[CompilerGenerated]
		get
		{
			return _0024phA;
		}
		[CompilerGenerated]
		set
		{
			_0024phA = value;
		}
	}
}
