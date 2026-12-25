using System;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RankQueryItem
{
	[CompilerGenerated]
	private DateTime _0024MOA;

	[CompilerGenerated]
	private int _0024nOA;

	[CompilerGenerated]
	private int _0024NOA;

	public DateTime QueryTime
	{
		[CompilerGenerated]
		get
		{
			return _0024MOA;
		}
		[CompilerGenerated]
		set
		{
			_0024MOA = value;
		}
	}

	public int Rank
	{
		[CompilerGenerated]
		get
		{
			return _0024nOA;
		}
		[CompilerGenerated]
		set
		{
			_0024nOA = value;
		}
	}

	public int RankCount
	{
		[CompilerGenerated]
		get
		{
			return _0024NOA;
		}
		[CompilerGenerated]
		set
		{
			_0024NOA = value;
		}
	}
}
