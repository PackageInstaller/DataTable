using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RankQueryItem
{
	[CompilerGenerated]
	private DateTime _0024ToA;

	[CompilerGenerated]
	private int _0024uoA;

	[CompilerGenerated]
	private int _0024UoA;

	public DateTime QueryTime
	{
		[CompilerGenerated]
		get
		{
			return _0024ToA;
		}
		[CompilerGenerated]
		set
		{
			_0024ToA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024uoA;
		}
		[CompilerGenerated]
		set
		{
			_0024uoA = value;
		}
	}

	public int RankCount
	{
		[CompilerGenerated]
		get
		{
			return _0024UoA;
		}
		[CompilerGenerated]
		set
		{
			_0024UoA = value;
		}
	}
}
