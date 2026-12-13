using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class BattleReportWallShowInfo
{
	[CompilerGenerated]
	private ulong _0024IaA;

	public List<int> WinCharIds = new List<int>();

	public List<int> LoseCharIds = new List<int>();

	public List<int> Tags = new List<int>();

	[CompilerGenerated]
	private long _0024jaA;

	[CompilerGenerated]
	private bool _0024JaA;

	[CompilerGenerated]
	private long _0024kaA;

	[CompilerGenerated]
	private long _0024KaA;

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024IaA;
		}
		[CompilerGenerated]
		set
		{
			_0024IaA = value;
		}
	}

	public long CreatedTime
	{
		[CompilerGenerated]
		get
		{
			return _0024jaA;
		}
		[CompilerGenerated]
		set
		{
			_0024jaA = value;
		}
	}

	public bool IsLike
	{
		[CompilerGenerated]
		get
		{
			return _0024JaA;
		}
		[CompilerGenerated]
		set
		{
			_0024JaA = value;
		}
	}

	public long WatchCount
	{
		[CompilerGenerated]
		get
		{
			return _0024kaA;
		}
		[CompilerGenerated]
		set
		{
			_0024kaA = value;
		}
	}

	public long LikeCount
	{
		[CompilerGenerated]
		get
		{
			return _0024KaA;
		}
		[CompilerGenerated]
		set
		{
			_0024KaA = value;
		}
	}
}
