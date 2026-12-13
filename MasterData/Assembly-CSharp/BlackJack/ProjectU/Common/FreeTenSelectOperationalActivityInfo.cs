using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class FreeTenSelectOperationalActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private DateTime _0024PlA;

	[CompilerGenerated]
	private int _0024qlA;

	public DateTime LastSelectDateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024PlA;
		}
		[CompilerGenerated]
		set
		{
			_0024PlA = value;
		}
	}

	public int SelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024qlA;
		}
		[CompilerGenerated]
		set
		{
			_0024qlA = value;
		}
	}
}
