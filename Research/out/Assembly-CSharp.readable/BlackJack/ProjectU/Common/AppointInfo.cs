using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class AppointInfo
{
	[CompilerGenerated]
	private int _0024aY;

	[CompilerGenerated]
	private AppointState _0024AY;

	[CompilerGenerated]
	private DateTime _0024bY;

	[CompilerGenerated]
	private int _0024BY;

	[CompilerGenerated]
	private int _0024cY;

	[CompilerGenerated]
	private int _0024CY;

	[CompilerGenerated]
	private int _0024dY;

	[CompilerGenerated]
	private int _0024DY;

	public List<int> CharIds = new List<int>();

	public List<AppointRewardInfo> RewardList = new List<AppointRewardInfo>();

	[CompilerGenerated]
	private int _0024eY;

	[CompilerGenerated]
	private int _0024EY;

	public int AppointInfoId
	{
		[CompilerGenerated]
		get
		{
			return _0024aY;
		}
		[CompilerGenerated]
		set
		{
			_0024aY = value;
		}
	}

	public AppointState State
	{
		[CompilerGenerated]
		get
		{
			return _0024AY;
		}
		[CompilerGenerated]
		set
		{
			_0024AY = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024bY;
		}
		[CompilerGenerated]
		set
		{
			_0024bY = value;
		}
	}

	public int LeftCompleteTimeSec
	{
		[CompilerGenerated]
		get
		{
			return _0024BY;
		}
		[CompilerGenerated]
		set
		{
			_0024BY = value;
		}
	}

	public int CompleteTimeSecPerRound
	{
		[CompilerGenerated]
		get
		{
			return _0024cY;
		}
		[CompilerGenerated]
		set
		{
			_0024cY = value;
		}
	}

	public int CompleteRound
	{
		[CompilerGenerated]
		get
		{
			return _0024CY;
		}
		[CompilerGenerated]
		set
		{
			_0024CY = value;
		}
	}

	public int LeftRound
	{
		[CompilerGenerated]
		get
		{
			return _0024dY;
		}
		[CompilerGenerated]
		set
		{
			_0024dY = value;
		}
	}

	public int TotalRound
	{
		[CompilerGenerated]
		get
		{
			return _0024DY;
		}
		[CompilerGenerated]
		set
		{
			_0024DY = value;
		}
	}

	public int OriginPlayerLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024eY;
		}
		[CompilerGenerated]
		set
		{
			_0024eY = value;
		}
	}

	public int OriginPlayerExp
	{
		[CompilerGenerated]
		get
		{
			return _0024EY;
		}
		[CompilerGenerated]
		set
		{
			_0024EY = value;
		}
	}
}
