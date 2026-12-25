using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandGiveUp : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private readonly GiveUpType _0024dhA;

	public GiveUpType GiveUpType
	{
		[CompilerGenerated]
		get
		{
			return _0024dhA;
		}
	}

	public RawBattleCommandGiveUp(ControllerId p1, GiveUpType p2)
		: base(p1, BattleCommandType.GiveUp)
	{
		_0024dhA = p2;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()}";
	}
}
