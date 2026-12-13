using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandRemovePlayerActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024xgA;

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024xgA;
		}
		[CompilerGenerated]
		private set
		{
			_0024xgA = value;
		}
	}

	public RawBattleCommandRemovePlayerActorInFormation(ControllerId _1, int _1)
		: base(_1, BattleCommandType.RemovePlayerActorInFormation)
	{
		ActorId = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} ActorId:{ActorId}";
	}
}
