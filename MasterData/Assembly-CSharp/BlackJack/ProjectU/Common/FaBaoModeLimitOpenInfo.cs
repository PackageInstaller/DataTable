using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoModeLimitOpenInfo
{
	[CompilerGenerated]
	private int _0024ZEA;

	[CompilerGenerated]
	private DateTime _0024afA;

	[CompilerGenerated]
	private DateTime _0024AfA;

	[CompilerGenerated]
	private ConfigDataFaBaoLimitModeInfo _0024bfA;

	[CompilerGenerated]
	private int _0024BfA;

	public FaBaoActivityModeType ModeType => LimitModeConf.ActivityMode;

	public int LimitModeId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ZEA = value;
		}
	}

	public DateTime StartDate
	{
		[CompilerGenerated]
		get
		{
			return _0024afA;
		}
		[CompilerGenerated]
		private set
		{
			_0024afA = value;
		}
	}

	public DateTime EndDate
	{
		[CompilerGenerated]
		get
		{
			return _0024AfA;
		}
		[CompilerGenerated]
		private set
		{
			_0024AfA = value;
		}
	}

	public ConfigDataFaBaoLimitModeInfo LimitModeConf
	{
		[CompilerGenerated]
		get
		{
			return _0024bfA;
		}
		[CompilerGenerated]
		private set
		{
			_0024bfA = value;
		}
	}

	public int SourceFrom
	{
		[CompilerGenerated]
		get
		{
			return _0024BfA;
		}
		[CompilerGenerated]
		private set
		{
			_0024BfA = value;
		}
	}

	public FaBaoModeLimitOpenInfo(int _1, DateTime _1, DateTime _1, int _1)
	{
		LimitModeId = _1;
		StartDate = _1;
		EndDate = _1;
		SourceFrom = _1;
		LimitModeConf = ConfigDataLoader.Instance.GetConfigDataFaBaoLimitModeInfo(LimitModeId);
	}

	public bool _0024cHb(DateTime _1)
	{
		if (_1 >= StartDate)
		{
			return _1 <= EndDate;
		}
		return false;
	}
}
