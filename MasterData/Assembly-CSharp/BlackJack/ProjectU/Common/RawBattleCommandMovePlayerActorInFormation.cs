using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandMovePlayerActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024AGA;

	[CompilerGenerated]
	private Grid2D _0024bGA;

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024AGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024AGA = value;
		}
	}

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024bGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024bGA = value;
		}
	}

	public RawBattleCommandMovePlayerActorInFormation(ControllerId _1, int _1, Grid2D _1)
		: base(_1, BattleCommandType.MovePlayerActorInFormation)
	{
		ActorId = _1;
		Location = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} ActorId:{ActorId} Location:{Location}";
	}
}
