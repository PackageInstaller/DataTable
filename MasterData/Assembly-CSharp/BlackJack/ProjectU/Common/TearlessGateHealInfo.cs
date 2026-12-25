using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateHealInfo
{
	[CompilerGenerated]
	private Grid2D _0024VTA;

	[CompilerGenerated]
	private Grid2D _0024wTA;

	[CompilerGenerated]
	private int _0024WTA;

	[CompilerGenerated]
	private int _0024xTA;

	public Grid2D SrcGrid
	{
		[CompilerGenerated]
		get
		{
			return _0024VTA;
		}
		[CompilerGenerated]
		set
		{
			_0024VTA = value;
		}
	}

	public Grid2D DestGrid
	{
		[CompilerGenerated]
		get
		{
			return _0024wTA;
		}
		[CompilerGenerated]
		set
		{
			_0024wTA = value;
		}
	}

	public int HealHp
	{
		[CompilerGenerated]
		get
		{
			return _0024WTA;
		}
		[CompilerGenerated]
		set
		{
			_0024WTA = value;
		}
	}

	public int HealMaxHp
	{
		[CompilerGenerated]
		get
		{
			return _0024xTA;
		}
		[CompilerGenerated]
		set
		{
			_0024xTA = value;
		}
	}
}
