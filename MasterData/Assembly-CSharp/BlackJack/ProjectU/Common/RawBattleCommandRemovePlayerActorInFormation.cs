using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandRemovePlayerActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024aGA;

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024aGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024aGA = value;
		}
	}

	public RawBattleCommandRemovePlayerActorInFormation(ControllerId _1, int _1)
		: base(_1, BattleCommandType.RemovePlayerActorInFormation)
	{
		ActorId = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} ActorId:{ActorId}";
	}
}
