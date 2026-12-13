using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class EnchantmentScrollSelectActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private int _0024nlA;

	[CompilerGenerated]
	private int _0024NlA;

	public List<int> SelectTimesRewardIndexes = new List<int>();

	[CompilerGenerated]
	private int _0024olA;

	public List<int> SelectSsrIds = new List<int>();

	public int FreeTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024nlA;
		}
		[CompilerGenerated]
		set
		{
			_0024nlA = value;
		}
	}

	public int SelectTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024NlA;
		}
		[CompilerGenerated]
		set
		{
			_0024NlA = value;
		}
	}

	public int SelectTimes4NoSsr
	{
		[CompilerGenerated]
		get
		{
			return _0024olA;
		}
		[CompilerGenerated]
		set
		{
			_0024olA = value;
		}
	}
}
