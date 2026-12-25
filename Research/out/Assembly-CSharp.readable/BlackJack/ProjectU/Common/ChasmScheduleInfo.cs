using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class ChasmScheduleInfo
{
	[CompilerGenerated]
	private int _0024cDA;

	[CompilerGenerated]
	private DateTime _0024CDA;

	[CompilerGenerated]
	private DateTime _0024dDA;

	[CompilerGenerated]
	private int _0024DDA;

	public int ChasmId
	{
		[CompilerGenerated]
		get
		{
			return _0024cDA;
		}
		[CompilerGenerated]
		set
		{
			_0024cDA = value;
		}
	}

	public DateTime StartTime
	{
		[CompilerGenerated]
		get
		{
			return _0024CDA;
		}
		[CompilerGenerated]
		set
		{
			_0024CDA = value;
		}
	}

	public DateTime EndTime
	{
		[CompilerGenerated]
		get
		{
			return _0024dDA;
		}
		[CompilerGenerated]
		set
		{
			_0024dDA = value;
		}
	}

	public int InitPlayerPoint
	{
		[CompilerGenerated]
		get
		{
			return _0024DDA;
		}
		[CompilerGenerated]
		set
		{
			_0024DDA = value;
		}
	}
}
