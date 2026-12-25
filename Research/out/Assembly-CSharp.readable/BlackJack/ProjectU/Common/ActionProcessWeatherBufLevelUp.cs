using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActionProcessWeatherBufLevelUp : ActionProcess
{
	public float m_level;

	public float m_lifeTime;

	public BattleActorWeatherBuf m_curWeatherBuf;

	public ActionProcessWeatherBufLevelUp(int p1)
		: base(p1)
	{
		m_type = ProcessType.ProcessType_WeatherLevel;
	}
}
