using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetBattleAssist : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024DhA;

	public int BattleAssistId
	{
		[CompilerGenerated]
		get
		{
			return _0024DhA;
		}
		[CompilerGenerated]
		private set
		{
			_0024DhA = value;
		}
	}

	public RawBattleCommandSetBattleAssist(ControllerId p1, int p2)
		: base(p1, BattleCommandType.SetBattleAssist)
	{
		BattleAssistId = p2;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} BattleAssistId:{BattleAssistId} ";
	}
}
