using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandFormationConfirm : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private long _0024BGA;

	public long ExecuteTime
	{
		[CompilerGenerated]
		get
		{
			return _0024BGA;
		}
		[CompilerGenerated]
		set
		{
			_0024BGA = value;
		}
	}

	public RawBattleCommandFormationConfirm(ControllerId _1)
		: base(_1, BattleCommandType.FormationConfirm)
	{
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()}";
	}
}
