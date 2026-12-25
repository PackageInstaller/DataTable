using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandRemovePlayerActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private int _0024sGA;

	public int ActorId
	{
		[CompilerGenerated]
		get
		{
			return _0024sGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024sGA = value;
		}
	}

	public RawBattleCommandRemovePlayerActorInFormation(ControllerId p1, int p2)
		: base(p1, BattleCommandType.RemovePlayerActorInFormation)
	{
		ActorId = p2;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} ActorId:{ActorId}";
	}
}
