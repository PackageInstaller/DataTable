using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandGiveUp : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private readonly GiveUpType _0024lGA;

	public GiveUpType GiveUpType
	{
		[CompilerGenerated]
		get
		{
			return _0024lGA;
		}
	}

	public RawBattleCommandGiveUp(ControllerId _1, GiveUpType _1)
		: base(_1, BattleCommandType.GiveUp)
	{
		_0024lGA = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()}";
	}
}
