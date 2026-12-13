using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AppointInfo
{
	[CompilerGenerated]
	private int _0024Gy;

	[CompilerGenerated]
	private AppointState _0024hy;

	[CompilerGenerated]
	private DateTime _0024Hy;

	[CompilerGenerated]
	private int _0024iy;

	[CompilerGenerated]
	private int _0024Iy;

	[CompilerGenerated]
	private int _0024jy;

	[CompilerGenerated]
	private int _0024Jy;

	[CompilerGenerated]
	private int _0024ky;

	public List<int> CharIds = new List<int>();

	public List<AppointRewardInfo> RewardList = new List<AppointRewardInfo>();

	[CompilerGenerated]
	private int _0024Ky;

	[CompilerGenerated]
	private int _0024ly;

	public int AppointInfoId
	{
		[CompilerGenerated]
		get
		{
			return _0024Gy;
		}
		[CompilerGenerated]
		set
		{
			_0024Gy = value;
		}
	}

	public AppointState State
	{
		[CompilerGenerated]
		get
		{
			return _0024hy;
		}
		[CompilerGenerated]
		set
		{
			_0024hy = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024Hy;
		}
		[CompilerGenerated]
		set
		{
			_0024Hy = value;
		}
	}

	public int LeftCompleteTimeSec
	{
		[CompilerGenerated]
		get
		{
			return _0024iy;
		}
		[CompilerGenerated]
		set
		{
			_0024iy = value;
		}
	}

	public int CompleteTimeSecPerRound
	{
		[CompilerGenerated]
		get
		{
			return _0024Iy;
		}
		[CompilerGenerated]
		set
		{
			_0024Iy = value;
		}
	}

	public int CompleteRound
	{
		[CompilerGenerated]
		get
		{
			return _0024jy;
		}
		[CompilerGenerated]
		set
		{
			_0024jy = value;
		}
	}

	public int LeftRound
	{
		[CompilerGenerated]
		get
		{
			return _0024Jy;
		}
		[CompilerGenerated]
		set
		{
			_0024Jy = value;
		}
	}

	public int TotalRound
	{
		[CompilerGenerated]
		get
		{
			return _0024ky;
		}
		[CompilerGenerated]
		set
		{
			_0024ky = value;
		}
	}

	public int OriginPlayerLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024Ky;
		}
		[CompilerGenerated]
		set
		{
			_0024Ky = value;
		}
	}

	public int OriginPlayerExp
	{
		[CompilerGenerated]
		get
		{
			return _0024ly;
		}
		[CompilerGenerated]
		set
		{
			_0024ly = value;
		}
	}
}
