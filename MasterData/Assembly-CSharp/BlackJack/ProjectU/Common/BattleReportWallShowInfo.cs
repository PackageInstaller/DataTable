using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallShowInfo
{
	[CompilerGenerated]
	private ulong _0024FaA;

	public List<int> WinCharIds = new List<int>();

	public List<int> LoseCharIds = new List<int>();

	public List<int> Tags = new List<int>();

	[CompilerGenerated]
	private long _0024gaA;

	[CompilerGenerated]
	private bool _0024GaA;

	[CompilerGenerated]
	private long _0024haA;

	[CompilerGenerated]
	private long _0024HaA;

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024FaA;
		}
		[CompilerGenerated]
		set
		{
			_0024FaA = value;
		}
	}

	public long CreatedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024gaA;
		}
		[CompilerGenerated]
		set
		{
			_0024gaA = value;
		}
	}

	public bool IsLike
	{
		[CompilerGenerated]
		get
		{
			return _0024GaA;
		}
		[CompilerGenerated]
		set
		{
			_0024GaA = value;
		}
	}

	public long WatchCount
	{
		[CompilerGenerated]
		get
		{
			return _0024haA;
		}
		[CompilerGenerated]
		set
		{
			_0024haA = value;
		}
	}

	public long LikeCount
	{
		[CompilerGenerated]
		get
		{
			return _0024HaA;
		}
		[CompilerGenerated]
		set
		{
			_0024HaA = value;
		}
	}
}
