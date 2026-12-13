using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class WebInfoShowControl
{
	[CompilerGenerated]
	private DateTime _0024BlA;

	[CompilerGenerated]
	private DateTime _0024clA;

	public DateTime BeginTime
	{
		[CompilerGenerated]
		get
		{
			return _0024BlA;
		}
		[CompilerGenerated]
		set
		{
			_0024BlA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024clA;
		}
		[CompilerGenerated]
		set
		{
			_0024clA = value;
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
