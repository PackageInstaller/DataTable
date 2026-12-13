using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateOptContext
{
	[CompilerGenerated]
	private Grid2D _0024ETA;

	[CompilerGenerated]
	private int _0024fTA;

	[CompilerGenerated]
	private int _0024FTA;

	[CompilerGenerated]
	private Grid2D _0024gTA;

	[CompilerGenerated]
	private int _0024GTA;

	[CompilerGenerated]
	private int _0024hTA;

	public List<TearlessGateBattleGridInfo> Targets = new List<TearlessGateBattleGridInfo>();

	public Grid2D SelectGrid
	{
		[CompilerGenerated]
		get
		{
			return _0024ETA;
		}
		[CompilerGenerated]
		set
		{
			_0024ETA = value;
		}
	}

	public int UseItemId
	{
		[CompilerGenerated]
		get
		{
			return _0024fTA;
		}
		[CompilerGenerated]
		set
		{
			_0024fTA = value;
		}
	}

	public int UseFaBaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024FTA;
		}
		[CompilerGenerated]
		set
		{
			_0024FTA = value;
		}
	}

	public Grid2D CurrDamageTarget
	{
		[CompilerGenerated]
		get
		{
			return _0024gTA;
		}
		[CompilerGenerated]
		set
		{
			_0024gTA = value;
		}
	}

	public int CurrDamageId
	{
		[CompilerGenerated]
		get
		{
			return _0024GTA;
		}
		[CompilerGenerated]
		set
		{
			_0024GTA = value;
		}
	}

	public int MonsterDeadCount
	{
		[CompilerGenerated]
		get
		{
			return _0024hTA;
		}
		[CompilerGenerated]
		set
		{
			_0024hTA = value;
		}
	}
}
