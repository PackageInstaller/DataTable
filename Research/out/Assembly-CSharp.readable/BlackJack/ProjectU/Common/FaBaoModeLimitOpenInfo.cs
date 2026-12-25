using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class FaBaoModeLimitOpenInfo
{
	[CompilerGenerated]
	private int _0024RfA;

	[CompilerGenerated]
	private DateTime _0024sfA;

	[CompilerGenerated]
	private DateTime _0024SfA;

	[CompilerGenerated]
	private ConfigDataFaBaoLimitModeInfo _0024tfA;

	[CompilerGenerated]
	private int _0024TfA;

	public FaBaoActivityModeType ModeType => LimitModeConf.ActivityMode;

	public int LimitModeId
	{
		[CompilerGenerated]
		get
		{
			return _0024RfA;
		}
		[CompilerGenerated]
		private set
		{
			_0024RfA = value;
		}
	}

	public DateTime StartDate
	{
		[CompilerGenerated]
		get
		{
			return _0024sfA;
		}
		[CompilerGenerated]
		private set
		{
			_0024sfA = value;
		}
	}

	public DateTime EndDate
	{
		[CompilerGenerated]
		get
		{
			return _0024SfA;
		}
		[CompilerGenerated]
		private set
		{
			_0024SfA = value;
		}
	}

	public ConfigDataFaBaoLimitModeInfo LimitModeConf
	{
		[CompilerGenerated]
		get
		{
			return _0024tfA;
		}
		[CompilerGenerated]
		private set
		{
			_0024tfA = value;
		}
	}

	public int SourceFrom
	{
		[CompilerGenerated]
		get
		{
			return _0024TfA;
		}
		[CompilerGenerated]
		private set
		{
			_0024TfA = value;
		}
	}

	public FaBaoModeLimitOpenInfo(int p1, DateTime p2, DateTime p3, int p4)
	{
		LimitModeId = p1;
		StartDate = p2;
		EndDate = p3;
		SourceFrom = p4;
		LimitModeConf = ConfigDataLoader.Instance.GetConfigDataFaBaoLimitModeInfo(LimitModeId);
	}

	public bool _0024iib(DateTime p1)
	{
		if (p1 >= StartDate)
		{
			return p1 <= EndDate;
		}
		return false;
	}
}
