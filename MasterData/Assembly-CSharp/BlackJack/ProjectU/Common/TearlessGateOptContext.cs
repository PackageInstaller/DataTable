using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateOptContext
{
	[CompilerGenerated]
	private Grid2D _0024XTA;

	[CompilerGenerated]
	private int _0024yTA;

	[CompilerGenerated]
	private int _0024YTA;

	[CompilerGenerated]
	private Grid2D _0024zTA;

	[CompilerGenerated]
	private int _0024ZTA;

	[CompilerGenerated]
	private int _0024auA;

	public List<TearlessGateBattleGridInfo> Targets = new List<TearlessGateBattleGridInfo>();

	public Grid2D SelectGrid
	{
		[CompilerGenerated]
		get
		{
			return _0024XTA;
		}
		[CompilerGenerated]
		set
		{
			_0024XTA = value;
		}
	}

	public int UseItemId
	{
		[CompilerGenerated]
		get
		{
			return _0024yTA;
		}
		[CompilerGenerated]
		set
		{
			_0024yTA = value;
		}
	}

	public int UseFaBaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024YTA;
		}
		[CompilerGenerated]
		set
		{
			_0024YTA = value;
		}
	}

	public Grid2D CurrDamageTarget
	{
		[CompilerGenerated]
		get
		{
			return _0024zTA;
		}
		[CompilerGenerated]
		set
		{
			_0024zTA = value;
		}
	}

	public int CurrDamageId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZTA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZTA = value;
		}
	}

	public int MonsterDeadCount
	{
		[CompilerGenerated]
		get
		{
			return _0024auA;
		}
		[CompilerGenerated]
		set
		{
			_0024auA = value;
		}
	}
}
