using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateDamageInfo
{
	[CompilerGenerated]
	private int _0024TTA;

	[CompilerGenerated]
	private int _0024uTA;

	[CompilerGenerated]
	private Grid2D _0024UTA;

	[CompilerGenerated]
	private int _0024vTA;

	public int Damage
	{
		[CompilerGenerated]
		get
		{
			return _0024TTA;
		}
		[CompilerGenerated]
		set
		{
			_0024TTA = value;
		}
	}

	public int ReduceMaxHp
	{
		[CompilerGenerated]
		get
		{
			return _0024uTA;
		}
		[CompilerGenerated]
		set
		{
			_0024uTA = value;
		}
	}

	public Grid2D Target
	{
		[CompilerGenerated]
		get
		{
			return _0024UTA;
		}
		[CompilerGenerated]
		set
		{
			_0024UTA = value;
		}
	}

	public int DamageFlag
	{
		[CompilerGenerated]
		get
		{
			return _0024vTA;
		}
		[CompilerGenerated]
		set
		{
			_0024vTA = value;
		}
	}

	public void _0024enb(TearlessGateDamageResultFlag p1)
	{
		DamageFlag |= (int)p1;
	}

	public bool _0024Enb(TearlessGateDamageResultFlag p1)
	{
		return TearlessGateHelper._0024rnb(DamageFlag, p1);
	}
}
