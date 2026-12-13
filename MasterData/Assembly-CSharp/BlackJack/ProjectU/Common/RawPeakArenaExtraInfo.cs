using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawPeakArenaExtraInfo
{
	[CompilerGenerated]
	private int _0024PhA;

	[CompilerGenerated]
	private int _0024qhA;

	[CompilerGenerated]
	private int _0024QhA;

	[CompilerGenerated]
	private int _0024rhA;

	[CompilerGenerated]
	private long _0024RhA;

	public List<CharInstanceInfo> SelfPlayerBox = new List<CharInstanceInfo>();

	public List<CharInstanceInfo> PublicPlayerBox = new List<CharInstanceInfo>();

	public List<CharInstanceInfo> PrepareTeamBox = new List<CharInstanceInfo>();

	public List<CharInstanceInfo> AllPublicPlayerBox = new List<CharInstanceInfo>();

	public List<int> InitSelfCharIds = new List<int>();

	public List<int> InitPublicCharIds = new List<int>();

	public List<int> InitPrepareCharIds = new List<int>();

	[CompilerGenerated]
	private int _0024shA;

	public List<int> AchieveTagIds = new List<int>();

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024PhA;
		}
		[CompilerGenerated]
		set
		{
			_0024PhA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024qhA;
		}
		[CompilerGenerated]
		set
		{
			_0024qhA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024QhA;
		}
		[CompilerGenerated]
		set
		{
			_0024QhA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024rhA;
		}
		[CompilerGenerated]
		set
		{
			_0024rhA = value;
		}
	}

	public long WaitingTime
	{
		[CompilerGenerated]
		get
		{
			return _0024RhA;
		}
		[CompilerGenerated]
		set
		{
			_0024RhA = value;
		}
	}

	public int MatchWinCount
	{
		[CompilerGenerated]
		get
		{
			return _0024shA;
		}
		[CompilerGenerated]
		set
		{
			_0024shA = value;
		}
	}
}
