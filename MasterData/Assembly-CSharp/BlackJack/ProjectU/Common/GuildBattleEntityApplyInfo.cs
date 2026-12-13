using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityApplyInfo : GuildBattleEntityInfoBase
{
	[CompilerGenerated]
	private bool _0024OiA;

	[CompilerGenerated]
	private bool _0024piA;

	public bool IsApply
	{
		[CompilerGenerated]
		get
		{
			return _0024OiA;
		}
		[CompilerGenerated]
		set
		{
			_0024OiA = value;
		}
	}

	public bool IsAutoApply
	{
		[CompilerGenerated]
		get
		{
			return _0024piA;
		}
		[CompilerGenerated]
		set
		{
			_0024piA = value;
		}
	}
}
