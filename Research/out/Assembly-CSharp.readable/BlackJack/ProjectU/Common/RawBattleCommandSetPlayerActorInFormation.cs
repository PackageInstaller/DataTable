using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetPlayerActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private CharInstanceInfo _0024rGA;

	[CompilerGenerated]
	private Grid2D _0024RGA;

	public CharInstanceInfo CharInstanceInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024rGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024rGA = value;
		}
	}

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024RGA;
		}
		[CompilerGenerated]
		private set
		{
			_0024RGA = value;
		}
	}

	public RawBattleCommandSetPlayerActorInFormation(ControllerId p1, CharInstanceInfo p2, Grid2D p3)
		: base(p1, BattleCommandType.SetPlayerActorInFormation)
	{
		CharInstanceInfo = p2;
		Location = p3;
	}

	public override string ToString()
	{
		return $"CommandType:{_0024rId()} ControllerId:{_0024QId()} CharId:{CharInstanceInfo.m_charId} Location:{Location}";
	}
}
