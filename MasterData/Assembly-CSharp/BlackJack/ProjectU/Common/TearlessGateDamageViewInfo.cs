using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateDamageViewInfo
{
	[CompilerGenerated]
	private TearlessGateDamageInfo _0024NuA;

	[CompilerGenerated]
	private int _0024ouA;

	[CompilerGenerated]
	private int _0024OuA;

	public TearlessGateDamageInfo Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024NuA;
		}
		[CompilerGenerated]
		set
		{
			_0024NuA = value;
		}
	}

	public int CurrHp
	{
		[CompilerGenerated]
		get
		{
			return _0024ouA;
		}
		[CompilerGenerated]
		set
		{
			_0024ouA = value;
		}
	}

	public int MaxHp
	{
		[CompilerGenerated]
		get
		{
			return _0024OuA;
		}
		[CompilerGenerated]
		set
		{
			_0024OuA = value;
		}
	}
}
