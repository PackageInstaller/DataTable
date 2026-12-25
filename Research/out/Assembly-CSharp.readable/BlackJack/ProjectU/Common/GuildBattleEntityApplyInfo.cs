using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class GuildBattleEntityApplyInfo : GuildBattleEntityInfoBase
{
	[CompilerGenerated]
	private bool _0024JIA;

	[CompilerGenerated]
	private bool _0024kIA;

	public bool IsApply
	{
		[CompilerGenerated]
		get
		{
			return _0024JIA;
		}
		[CompilerGenerated]
		set
		{
			_0024JIA = value;
		}
	}

	public bool IsAutoApply
	{
		[CompilerGenerated]
		get
		{
			return _0024kIA;
		}
		[CompilerGenerated]
		set
		{
			_0024kIA = value;
		}
	}
}
