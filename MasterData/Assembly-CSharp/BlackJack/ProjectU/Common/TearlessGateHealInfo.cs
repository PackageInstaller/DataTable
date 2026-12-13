using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateHealInfo
{
	[CompilerGenerated]
	private Grid2D _0024CTA;

	[CompilerGenerated]
	private Grid2D _0024dTA;

	[CompilerGenerated]
	private int _0024DTA;

	[CompilerGenerated]
	private int _0024eTA;

	public Grid2D SrcGrid
	{
		[CompilerGenerated]
		get
		{
			return _0024CTA;
		}
		[CompilerGenerated]
		set
		{
			_0024CTA = value;
		}
	}

	public Grid2D DestGrid
	{
		[CompilerGenerated]
		get
		{
			return _0024dTA;
		}
		[CompilerGenerated]
		set
		{
			_0024dTA = value;
		}
	}

	public int HealHp
	{
		[CompilerGenerated]
		get
		{
			return _0024DTA;
		}
		[CompilerGenerated]
		set
		{
			_0024DTA = value;
		}
	}

	public int HealMaxHp
	{
		[CompilerGenerated]
		get
		{
			return _0024eTA;
		}
		[CompilerGenerated]
		set
		{
			_0024eTA = value;
		}
	}
}
