using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawPeakArenaExtraInfo
{
	[CompilerGenerated]
	private int _0024HHA;

	[CompilerGenerated]
	private int _0024iHA;

	[CompilerGenerated]
	private int _0024IHA;

	[CompilerGenerated]
	private int _0024jHA;

	[CompilerGenerated]
	private long _0024JHA;

	public List<CharInstanceInfo> SelfPlayerBox = new List<CharInstanceInfo>();

	public List<CharInstanceInfo> PublicPlayerBox = new List<CharInstanceInfo>();

	public List<CharInstanceInfo> PrepareTeamBox = new List<CharInstanceInfo>();

	public List<CharInstanceInfo> AllPublicPlayerBox = new List<CharInstanceInfo>();

	public List<int> InitSelfCharIds = new List<int>();

	public List<int> InitPublicCharIds = new List<int>();

	public List<int> InitPrepareCharIds = new List<int>();

	[CompilerGenerated]
	private int _0024kHA;

	public List<int> AchieveTagIds = new List<int>();

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024HHA;
		}
		[CompilerGenerated]
		set
		{
			_0024HHA = value;
		}
	}

	public int Grade
	{
		[CompilerGenerated]
		get
		{
			return _0024iHA;
		}
		[CompilerGenerated]
		set
		{
			_0024iHA = value;
		}
	}

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024IHA;
		}
		[CompilerGenerated]
		set
		{
			_0024IHA = value;
		}
	}

	public int Star
	{
		[CompilerGenerated]
		get
		{
			return _0024jHA;
		}
		[CompilerGenerated]
		set
		{
			_0024jHA = value;
		}
	}

	public long WaitingTime
	{
		[CompilerGenerated]
		get
		{
			return _0024JHA;
		}
		[CompilerGenerated]
		set
		{
			_0024JHA = value;
		}
	}

	public int MatchWinCount
	{
		[CompilerGenerated]
		get
		{
			return _0024kHA;
		}
		[CompilerGenerated]
		set
		{
			_0024kHA = value;
		}
	}
}
