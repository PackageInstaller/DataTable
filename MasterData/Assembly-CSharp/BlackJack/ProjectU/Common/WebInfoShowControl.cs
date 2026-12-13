using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WebInfoShowControl
{
	[CompilerGenerated]
	private DateTime _0024rkA;

	[CompilerGenerated]
	private DateTime _0024RkA;

	public DateTime BeginTime
	{
		[CompilerGenerated]
		get
		{
			return _0024rkA;
		}
		[CompilerGenerated]
		set
		{
			_0024rkA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024RkA;
		}
		[CompilerGenerated]
		set
		{
			_0024RkA = value;
		}
	}

	public WebInfoShowControl(WebInfoShowControl _1)
	{
		BeginTime = _1.BeginTime;
		EndTime = _1.EndTime;
	}

	public WebInfoShowControl()
	{
	}
}
