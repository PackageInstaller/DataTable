using System.Runtime.CompilerServices;

namespace BlackJack.ProjectU.Common;

public class RawBattleCommandSetPlayerActorInFormation : AbstractRawBattleCommand
{
	[CompilerGenerated]
	private CharInstanceInfo _0024wgA;

	[CompilerGenerated]
	private Grid2D _0024WgA;

	public CharInstanceInfo CharInstanceInfo
	{
		[CompilerGenerated]
		get
		{
			return _0024wgA;
		}
		[CompilerGenerated]
		private set
		{
			_0024wgA = value;
		}
	}

	public Grid2D Location
	{
		[CompilerGenerated]
		get
		{
			return _0024WgA;
		}
		[CompilerGenerated]
		private set
		{
			_0024WgA = value;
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
		return $"CommandType:{_0024ndd()} ControllerId:{_0024Mdd()} CharId:{CharInstanceInfo.m_charId} Location:{Location}";
	}
}
