using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class EnchantmentScrollSelectActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private int _0024CKA;

	[CompilerGenerated]
	private int _0024dKA;

	public List<int> SelectTimesRewardIndexes = new List<int>();

	[CompilerGenerated]
	private int _0024DKA;

	public List<int> SelectSsrIds = new List<int>();

	public int FreeTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024CKA;
		}
		[CompilerGenerated]
		set
		{
			_0024CKA = value;
		}
	}

	public int SelectTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024dKA;
		}
		[CompilerGenerated]
		set
		{
			_0024dKA = value;
		}
	}

	public int SelectTimes4NoSsr
	{
		[CompilerGenerated]
		get
		{
			return _0024DKA;
		}
		[CompilerGenerated]
		set
		{
			_0024DKA = value;
		}
	}
}
