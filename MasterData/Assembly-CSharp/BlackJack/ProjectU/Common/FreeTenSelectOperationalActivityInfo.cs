using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class FreeTenSelectOperationalActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private DateTime _0024fKA;

	[CompilerGenerated]
	private int _0024FKA;

	public DateTime LastSelectDateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fKA;
		}
		[CompilerGenerated]
		set
		{
			_0024fKA = value;
		}
	}

	public int SelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024FKA;
		}
		[CompilerGenerated]
		set
		{
			_0024FKA = value;
		}
	}
}
