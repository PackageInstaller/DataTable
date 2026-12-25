using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallShowInfo
{
	[CompilerGenerated]
	private ulong _0024AAA;

	public List<int> WinCharIds = new List<int>();

	public List<int> LoseCharIds = new List<int>();

	public List<int> Tags = new List<int>();

	[CompilerGenerated]
	private long _0024bAA;

	[CompilerGenerated]
	private bool _0024BAA;

	[CompilerGenerated]
	private long _0024cAA;

	[CompilerGenerated]
	private long _0024CAA;

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024AAA;
		}
		[CompilerGenerated]
		set
		{
			_0024AAA = value;
		}
	}

	public long CreatedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024bAA;
		}
		[CompilerGenerated]
		set
		{
			_0024bAA = value;
		}
	}

	public bool IsLike
	{
		[CompilerGenerated]
		get
		{
			return _0024BAA;
		}
		[CompilerGenerated]
		set
		{
			_0024BAA = value;
		}
	}

	public long WatchCount
	{
		[CompilerGenerated]
		get
		{
			return _0024cAA;
		}
		[CompilerGenerated]
		set
		{
			_0024cAA = value;
		}
	}

	public long LikeCount
	{
		[CompilerGenerated]
		get
		{
			return _0024CAA;
		}
		[CompilerGenerated]
		set
		{
			_0024CAA = value;
		}
	}
}
