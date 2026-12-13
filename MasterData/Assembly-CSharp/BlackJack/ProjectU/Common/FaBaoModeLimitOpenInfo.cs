using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoModeLimitOpenInfo
{
	[CompilerGenerated]
	private int _0024WEA;

	[CompilerGenerated]
	private DateTime _0024xEA;

	[CompilerGenerated]
	private DateTime _0024XEA;

	[CompilerGenerated]
	private ConfigDataFaBaoLimitModeInfo _0024yEA;

	[CompilerGenerated]
	private int _0024YEA;

	public FaBaoActivityModeType ModeType => LimitModeConf.ActivityMode;

	public int LimitModeId
	{
		[CompilerGenerated]
		get
		{
			return _0024WEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024WEA = value;
		}
	}

	public DateTime StartDate
	{
		[CompilerGenerated]
		get
		{
			return _0024xEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024xEA = value;
		}
	}

	public DateTime EndDate
	{
		[CompilerGenerated]
		get
		{
			return _0024XEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024XEA = value;
		}
	}

	public ConfigDataFaBaoLimitModeInfo LimitModeConf
	{
		[CompilerGenerated]
		get
		{
			return _0024yEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024yEA = value;
		}
	}

	public int SourceFrom
	{
		[CompilerGenerated]
		get
		{
			return _0024YEA;
		}
		[CompilerGenerated]
		private set
		{
			_0024YEA = value;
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

	public bool _0024Zhb(DateTime _1)
	{
		if (_1 >= StartDate)
		{
			return _1 <= EndDate;
		}
		return false;
	}
}
