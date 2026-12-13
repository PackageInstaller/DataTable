using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandGiveUp : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private readonly GiveUpType _0024iGA;

	public GiveUpType GiveUpType
	{
		[CompilerGenerated]
		get
		{
			return _0024iGA;
		}
	}

	public RawBattleCommandGiveUp(ControllerId _1, GiveUpType _1)
		: base(_1, BattleCommandType.GiveUp)
	{
		_0024iGA = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()}";
	}
}
