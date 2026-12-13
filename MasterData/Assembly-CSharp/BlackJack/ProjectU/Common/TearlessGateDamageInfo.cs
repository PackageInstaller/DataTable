using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateDamageInfo
{
	[CompilerGenerated]
	private int _0024qSA;

	[CompilerGenerated]
	private int _0024QSA;

	[CompilerGenerated]
	private Grid2D _0024rSA;

	[CompilerGenerated]
	private int _0024RSA;

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024qSA;
		}
		[CompilerGenerated]
		set
		{
			_0024qSA = value;
		}
	}

	public int ReduceMaxHp
	{
		[CompilerGenerated]
		get
		{
			return _0024QSA;
		}
		[CompilerGenerated]
		set
		{
			_0024QSA = value;
		}
	}

	public Grid2D Target
	{
		[CompilerGenerated]
		get
		{
			return _0024rSA;
		}
		[CompilerGenerated]
		set
		{
			_0024rSA = value;
		}
	}

	public int DamageFlag
	{
		[CompilerGenerated]
		get
		{
			return _0024RSA;
		}
		[CompilerGenerated]
		set
		{
			_0024RSA = value;
		}
	}

	public void _0024Umb(TearlessGateDamageResultFlag _1)
	{
		DamageFlag |= (int)_1;
	}

	public bool _0024vmb(TearlessGateDamageResultFlag _1)
	{
		return TearlessGateHelper._0024HMb(DamageFlag, _1);
	}
}
