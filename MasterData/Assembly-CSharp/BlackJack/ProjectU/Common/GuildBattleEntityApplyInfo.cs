using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityApplyInfo : GuildBattleEntityInfoBase
{
	[CompilerGenerated]
	private bool _0024RiA;

	[CompilerGenerated]
	private bool _0024siA;

	public bool IsApply
	{
		[CompilerGenerated]
		get
		{
			return _0024RiA;
		}
		[CompilerGenerated]
		set
		{
			_0024RiA = value;
		}
	}

	public bool IsAutoApply
	{
		[CompilerGenerated]
		get
		{
			return _0024siA;
		}
		[CompilerGenerated]
		set
		{
			_0024siA = value;
		}
	}
}
