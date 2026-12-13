using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateDamageInfo
{
	[CompilerGenerated]
	private int _0024ATA;

	[CompilerGenerated]
	private int _0024bTA;

	[CompilerGenerated]
	private Grid2D _0024BTA;

	[CompilerGenerated]
	private int _0024cTA;

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024ATA;
		}
		[CompilerGenerated]
		set
		{
			_0024ATA = value;
		}
	}

	public int ReduceMaxHp
	{
		[CompilerGenerated]
		get
		{
			return _0024bTA;
		}
		[CompilerGenerated]
		set
		{
			_0024bTA = value;
		}
	}

	public Grid2D Target
	{
		[CompilerGenerated]
		get
		{
			return _0024BTA;
		}
		[CompilerGenerated]
		set
		{
			_0024BTA = value;
		}
	}

	public int DamageFlag
	{
		[CompilerGenerated]
		get
		{
			return _0024cTA;
		}
		[CompilerGenerated]
		set
		{
			_0024cTA = value;
		}
	}

	public void _0024ymb(TearlessGateDamageResultFlag _1)
	{
		DamageFlag |= (int)_1;
	}

	public bool _0024Ymb(TearlessGateDamageResultFlag _1)
	{
		return TearlessGateHelper._0024lMb(DamageFlag, _1);
	}
}
