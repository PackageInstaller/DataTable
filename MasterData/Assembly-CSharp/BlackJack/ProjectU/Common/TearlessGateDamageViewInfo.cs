using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class TearlessGateDamageViewInfo
{
	[CompilerGenerated]
	private TearlessGateDamageInfo _0024UTA;

	[CompilerGenerated]
	private int _0024vTA;

	[CompilerGenerated]
	private int _0024VTA;

	public TearlessGateDamageInfo Damage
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

	public int CurrHp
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

	public int MaxHp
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
}
