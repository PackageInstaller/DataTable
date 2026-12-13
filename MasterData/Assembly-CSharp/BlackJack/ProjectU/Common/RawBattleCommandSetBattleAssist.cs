using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetBattleAssist : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024IGA;

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024IGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024IGA = value;
		}
	}

	public RawBattleCommandSetBattleAssist(ControllerId _1, int _1)
		: base(_1, BattleCommandType.SetBattleAssist)
	{
		BattleAssistId = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} BattleAssistId:{BattleAssistId} ";
	}
}
