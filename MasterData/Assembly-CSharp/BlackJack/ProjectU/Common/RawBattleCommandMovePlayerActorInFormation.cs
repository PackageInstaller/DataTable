using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandMovePlayerActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024SGA;

	[CompilerGenerated]
	private Grid2D _0024tGA;

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024SGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024SGA = value;
		}
	}

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024tGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024tGA = value;
		}
	}

	public RawBattleCommandMovePlayerActorInFormation(ControllerId p1, int p2, Grid2D p3)
		: base(p1, BattleCommandType.MovePlayerActorInFormation)
	{
		ActorId = p2;
		Location = p3;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} ActorId:{ActorId} Location:{Location}";
	}
}
