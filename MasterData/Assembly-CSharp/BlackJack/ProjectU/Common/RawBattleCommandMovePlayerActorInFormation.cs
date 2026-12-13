using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandMovePlayerActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024XgA;

	[CompilerGenerated]
	private Grid2D _0024ygA;

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024XgA;
		}
		[CompilerGenerated]
		private set
		{
			_0024XgA = value;
		}
	}

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024ygA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ygA = value;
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
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} ActorId:{ActorId} Location:{Location}";
	}
}
