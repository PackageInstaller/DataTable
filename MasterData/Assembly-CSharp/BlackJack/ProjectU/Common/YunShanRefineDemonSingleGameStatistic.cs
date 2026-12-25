using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanRefineDemonSingleGameStatistic
{
	[CompilerGenerated]
	private int _0024GXA;

	[CompilerGenerated]
	private int _0024hXA;

	[CompilerGenerated]
	private int _0024HXA;

	public List<int> FixOrderList = new List<int>();

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024GXA;
		}
		[CompilerGenerated]
		set
		{
			_0024GXA = value;
		}
	}

	public int RandomOrderCount
	{
		[CompilerGenerated]
		get
		{
			return _0024hXA;
		}
		[CompilerGenerated]
		set
		{
			_0024hXA = value;
		}
	}

	public int BonusOrderCount
	{
		[CompilerGenerated]
		get
		{
			return _0024HXA;
		}
		[CompilerGenerated]
		set
		{
			_0024HXA = value;
		}
	}
}
