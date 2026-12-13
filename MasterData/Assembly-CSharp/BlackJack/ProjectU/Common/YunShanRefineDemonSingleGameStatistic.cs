using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class YunShanRefineDemonSingleGameStatistic
{
	[CompilerGenerated]
	private int _0024lxA;

	[CompilerGenerated]
	private int _0024LxA;

	[CompilerGenerated]
	private int _0024mxA;

	public List<int> FixOrderList = new List<int>();

	public int Score
	{
		[CompilerGenerated]
		get
		{
			return _0024lxA;
		}
		[CompilerGenerated]
		set
		{
			_0024lxA = value;
		}
	}

	public int RandomOrderCount
	{
		[CompilerGenerated]
		get
		{
			return _0024LxA;
		}
		[CompilerGenerated]
		set
		{
			_0024LxA = value;
		}
	}

	public int BonusOrderCount
	{
		[CompilerGenerated]
		get
		{
			return _0024mxA;
		}
		[CompilerGenerated]
		set
		{
			_0024mxA = value;
		}
	}
}
