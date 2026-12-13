using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AppointInfo
{
	[CompilerGenerated]
	private int _0024Jy;

	[CompilerGenerated]
	private AppointState _0024ky;

	[CompilerGenerated]
	private DateTime _0024Ky;

	[CompilerGenerated]
	private int _0024ly;

	[CompilerGenerated]
	private int _0024Ly;

	[CompilerGenerated]
	private int _0024my;

	[CompilerGenerated]
	private int _0024My;

	[CompilerGenerated]
	private int _0024ny;

	public List<int> CharIds = new List<int>();

	public List<AppointRewardInfo> RewardList = new List<AppointRewardInfo>();

	[CompilerGenerated]
	private int _0024Ny;

	[CompilerGenerated]
	private int _0024oy;

	public int AppointInfoId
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

	public AppointState State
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

	public DateTime StartTime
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

	public int LeftCompleteTimeSec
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

	public int CompleteTimeSecPerRound
	{
		[CompilerGenerated]
		get
		{
			return _0024Ly;
		}
		[CompilerGenerated]
		set
		{
			_0024Ly = value;
		}
	}

	public int CompleteRound
	{
		[CompilerGenerated]
		get
		{
			return _0024my;
		}
		[CompilerGenerated]
		set
		{
			_0024my = value;
		}
	}

	public int LeftRound
	{
		[CompilerGenerated]
		get
		{
			return _0024My;
		}
		[CompilerGenerated]
		set
		{
			_0024My = value;
		}
	}

	public int TotalRound
	{
		[CompilerGenerated]
		get
		{
			return _0024ny;
		}
		[CompilerGenerated]
		set
		{
			_0024ny = value;
		}
	}

	public int OriginPlayerLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024Ny;
		}
		[CompilerGenerated]
		set
		{
			_0024Ny = value;
		}
	}

	public int OriginPlayerExp
	{
		[CompilerGenerated]
		get
		{
			return _0024oy;
		}
		[CompilerGenerated]
		set
		{
			_0024oy = value;
		}
	}
}
