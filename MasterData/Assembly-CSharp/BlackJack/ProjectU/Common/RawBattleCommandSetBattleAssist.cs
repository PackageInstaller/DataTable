using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetBattleAssist : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024LGA;

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024LGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024LGA = value;
		}
	}

	public RawBattleCommandSetBattleAssist(ControllerId _1, int _1)
		: base(_1, BattleCommandType.SetBattleAssist)
	{
		BattleAssistId = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} BattleAssistId:{BattleAssistId} ";
	}
}
