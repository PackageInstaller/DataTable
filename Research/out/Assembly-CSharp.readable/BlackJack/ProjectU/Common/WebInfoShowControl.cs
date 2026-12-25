using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WebInfoShowControl
{
	[CompilerGenerated]
	private DateTime _0024UlA;

	[CompilerGenerated]
	private DateTime _0024vlA;

	public DateTime BeginTime
	{
		[CompilerGenerated]
		get
		{
			return _0024UlA;
		}
		[CompilerGenerated]
		set
		{
			_0024UlA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024vlA;
		}
		[CompilerGenerated]
		set
		{
			_0024vlA = value;
		}
	}

	public WebInfoShowControl(WebInfoShowControl p1)
	{
		BeginTime = p1.BeginTime;
		EndTime = p1.EndTime;
	}

	public WebInfoShowControl()
	{
	}
}
