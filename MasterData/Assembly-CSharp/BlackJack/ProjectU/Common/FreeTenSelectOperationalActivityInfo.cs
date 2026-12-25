using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class FreeTenSelectOperationalActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private DateTime _0024ILA;

	[CompilerGenerated]
	private int _0024jLA;

	public DateTime LastSelectDateTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ILA;
		}
		[CompilerGenerated]
		set
		{
			_0024ILA = value;
		}
	}

	public int SelectedTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024jLA;
		}
		[CompilerGenerated]
		set
		{
			_0024jLA = value;
		}
	}
}
