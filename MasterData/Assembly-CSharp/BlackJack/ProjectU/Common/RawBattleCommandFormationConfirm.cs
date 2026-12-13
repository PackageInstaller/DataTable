using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandFormationConfirm : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private long _0024YgA;

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024YgA;
		}
		[CompilerGenerated]
		set
		{
			_0024YgA = value;
		}
	}

	public RawBattleCommandFormationConfirm(ControllerId _1)
		: base(_1, BattleCommandType.FormationConfirm)
	{
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()}";
	}
}
