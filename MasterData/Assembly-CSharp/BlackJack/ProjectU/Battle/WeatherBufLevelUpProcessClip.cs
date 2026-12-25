using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class WeatherBufLevelUpProcessClip : ActionProcessClip
{
	protected override void OnStartClip()
	{
		if (!(m_actionProcess is ActionProcessWeatherBufLevelUp actionProcessWeatherBufLevelUp) || isInstant)
		{
			End();
			return;
		}
		BattleActorWeatherBuf curWeatherBuf = actionProcessWeatherBufLevelUp.m_curWeatherBuf;
		Singleton<EventManager>.Instance._0024BOb(EventID.BattleEvent_WeatherSkillChange, curWeatherBuf);
		End();
	}
}
