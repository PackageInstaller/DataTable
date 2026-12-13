using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetFirstAction : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private bool _0024mGA;

	[CompilerGenerated]
	private long _0024MGA;

	public bool IsFirstAction
	{
		[CompilerGenerated]
		get
		{
			return _0024mGA;
		}
		[CompilerGenerated]
		set
		{
			_0024mGA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024MGA;
		}
		[CompilerGenerated]
		set
		{
			_0024MGA = value;
		}
	}

	public RawBattleCommandSetFirstAction(ControllerId _1, bool _1)
		: base(_1, BattleCommandType.SetFirstAction)
	{
		IsFirstAction = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} IsFirstAction:{IsFirstAction} ";
	}
}
