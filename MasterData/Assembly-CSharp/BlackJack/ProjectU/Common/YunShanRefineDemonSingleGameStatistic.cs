using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanRefineDemonSingleGameStatistic
{
	[CompilerGenerated]
	private int _0024uvA;

	[CompilerGenerated]
	private int _0024UvA;

	[CompilerGenerated]
	private int _0024vvA;

	public List<int> FixOrderList = new List<int>();

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024uvA;
		}
		[CompilerGenerated]
		set
		{
			_0024uvA = value;
		}
	}

	public int RandomOrderCount
	{
		[CompilerGenerated]
		get
		{
			return _0024UvA;
		}
		[CompilerGenerated]
		set
		{
			_0024UvA = value;
		}
	}

	public int BonusOrderCount
	{
		[CompilerGenerated]
		get
		{
			return _0024vvA;
		}
		[CompilerGenerated]
		set
		{
			_0024vvA = value;
		}
	}
}
