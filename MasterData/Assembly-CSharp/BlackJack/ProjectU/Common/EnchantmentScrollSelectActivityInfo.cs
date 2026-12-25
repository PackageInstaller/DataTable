using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public sealed class EnchantmentScrollSelectActivityInfo : OperationalActivityInfoBase
{
	[CompilerGenerated]
	private int _0024gLA;

	[CompilerGenerated]
	private int _0024GLA;

	public List<int> SelectTimesRewardIndexes = new List<int>();

	[CompilerGenerated]
	private int _0024hLA;

	public List<int> SelectSsrIds = new List<int>();

	public int FreeTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024gLA;
		}
		[CompilerGenerated]
		set
		{
			_0024gLA = value;
		}
	}

	public int SelectTimes
	{
		[CompilerGenerated]
		get
		{
			return _0024GLA;
		}
		[CompilerGenerated]
		set
		{
			_0024GLA = value;
		}
	}

	public int SelectTimes4NoSsr
	{
		[CompilerGenerated]
		get
		{
			return _0024hLA;
		}
		[CompilerGenerated]
		set
		{
			_0024hLA = value;
		}
	}
}
