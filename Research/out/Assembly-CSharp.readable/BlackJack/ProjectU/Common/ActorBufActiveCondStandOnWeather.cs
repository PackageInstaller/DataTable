using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondStandOnWeather : ActorBufActiveCondBase
{
	private readonly int _0024Qh;

	private readonly int _0024rh;

	public ActorBufActiveCondStandOnWeather(ConfigDataActorBufActiveCondInfo p1)
		: base(p1)
	{
		_0024Qh = p1.CondParam1;
		_0024rh = p1.CondParam2;
	}

	public override bool _0024clC(ActorBufBase p1)
	{
		BattleActorWeatherBuf battleActorWeatherBuf = p1._0024El()._0024Xed();
		if (battleActorWeatherBuf == null)
		{
			return false;
		}
		if (_0024rh != 0 && battleActorWeatherBuf.Config.ID != _0024rh)
		{
			return false;
		}
		BattleActorChar battleActorChar = p1._0024al();
		if (_0024Qh == 0)
		{
			return true;
		}
		if (_0024Qh == 1)
		{
			return BattleTeamTypeRelationship._0024bYA(battleActorChar, battleActorWeatherBuf);
		}
		if (_0024Qh == 2)
		{
			return !BattleTeamTypeRelationship._0024bYA(battleActorChar, battleActorWeatherBuf);
		}
		if (_0024Qh == 3)
		{
			return battleActorChar == battleActorWeatherBuf.Master;
		}
		return false;
	}
}
