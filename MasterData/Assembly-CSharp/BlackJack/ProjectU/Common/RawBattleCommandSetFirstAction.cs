using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetFirstAction : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private bool _0024pGA;

	[CompilerGenerated]
	private long _0024PGA;

	public bool IsFirstAction
	{
		[CompilerGenerated]
		get
		{
			return _0024pGA;
		}
		[CompilerGenerated]
		set
		{
			_0024pGA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024PGA;
		}
		[CompilerGenerated]
		set
		{
			_0024PGA = value;
		}
	}

	public RawBattleCommandSetFirstAction(ControllerId _1, bool _1)
		: base(_1, BattleCommandType.SetFirstAction)
	{
		IsFirstAction = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} IsFirstAction:{IsFirstAction} ";
	}
}
