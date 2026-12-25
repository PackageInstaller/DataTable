using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetFirstAction : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private bool _0024hhA;

	[CompilerGenerated]
	private long _0024HhA;

	public bool IsFirstAction
	{
		[CompilerGenerated]
		get
		{
			return _0024hhA;
		}
		[CompilerGenerated]
		set
		{
			_0024hhA = value;
		}
	}

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024HhA;
		}
		[CompilerGenerated]
		set
		{
			_0024HhA = value;
		}
	}

	public RawBattleCommandSetFirstAction(ControllerId p1, bool p2)
		: base(p1, BattleCommandType.SetFirstAction)
	{
		IsFirstAction = p2;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} IsFirstAction:{IsFirstAction} ";
	}
}
