using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufActiveCondStandOnWeather : ActorBufActiveCondBase
{
	private readonly int _0024Qh;

	private readonly int _0024rh;

	public ActorBufActiveCondStandOnWeather(ConfigDataActorBufActiveCondInfo _1)
		: base(_1)
	{
		_0024Qh = _1.CondParam1;
		_0024rh = _1.CondParam2;
	}

	public override bool _0024iFC(ActorBufBase _1)
	{
		BattleActorWeatherBuf battleActorWeatherBuf = _1._0024El()._0024TYC();
		if (battleActorWeatherBuf == null)
		{
			return false;
		}
		if (_0024rh != 0 && battleActorWeatherBuf.Config.ID != _0024rh)
		{
			return false;
		}
		BattleActorChar battleActorChar = _1._0024al();
		if (_0024Qh == 0)
		{
			return true;
		}
		if (_0024Qh == 1)
		{
			return BattleTeamTypeRelationship._0024FyA(battleActorChar, battleActorWeatherBuf);
		}
		if (_0024Qh == 2)
		{
			return !BattleTeamTypeRelationship._0024FyA(battleActorChar, battleActorWeatherBuf);
		}
		if (_0024Qh == 3)
		{
			return battleActorChar == battleActorWeatherBuf.Master;
		}
		return false;
	}
}
