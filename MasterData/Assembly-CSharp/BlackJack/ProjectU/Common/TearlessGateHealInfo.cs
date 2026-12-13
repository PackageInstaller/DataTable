using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateHealInfo
{
	[CompilerGenerated]
	private Grid2D _0024sSA;

	[CompilerGenerated]
	private Grid2D _0024SSA;

	[CompilerGenerated]
	private int _0024tSA;

	[CompilerGenerated]
	private int _0024TSA;

	public Grid2D SrcGrid
	{
		[CompilerGenerated]
		get
		{
			return _0024sSA;
		}
		[CompilerGenerated]
		set
		{
			_0024sSA = value;
		}
	}

	public Grid2D DestGrid
	{
		[CompilerGenerated]
		get
		{
			return _0024SSA;
		}
		[CompilerGenerated]
		set
		{
			_0024SSA = value;
		}
	}

	public int HealHp
	{
		[CompilerGenerated]
		get
		{
			return _0024tSA;
		}
		[CompilerGenerated]
		set
		{
			_0024tSA = value;
		}
	}

	public int HealMaxHp
	{
		[CompilerGenerated]
		get
		{
			return _0024TSA;
		}
		[CompilerGenerated]
		set
		{
			_0024TSA = value;
		}
	}
}
