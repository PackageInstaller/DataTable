using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetPlayerActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private CharInstanceInfo _0024zgA;

	[CompilerGenerated]
	private Grid2D _0024ZgA;

	public CharInstanceInfo CharInstanceInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024zgA;
		}
		[CompilerGenerated]
		private set
		{
			_0024zgA = value;
		}
	}

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024ZgA;
		}
		[CompilerGenerated]
		private set
		{
			_0024ZgA = value;
		}
	}

	public RawBattleCommandSetPlayerActorInFormation(ControllerId _1, CharInstanceInfo _1, Grid2D _1)
		: base(_1, BattleCommandType.SetPlayerActorInFormation)
	{
		CharInstanceInfo = _1;
		Location = _1;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024pHd()} ControllerId:{_0024OHd()} CharId:{CharInstanceInfo.m_charId} Location:{Location}";
	}
}
