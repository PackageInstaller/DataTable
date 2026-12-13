using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufChangeWeatherLifeTime : ActorBufTriggerable
{
	public ActorBufChangeWeatherLifeTime(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		BattleActorWeatherBuf battleActorWeatherBuf = ((IBattleActorCompOwner)m_owner)._0024qsC()._0024Vdd();
		if (battleActorWeatherBuf == null)
		{
			DebugUtility._0024qdb("ActorBufChangeWeatherLifeTime, no weather");
			return;
		}
		bool flag = BattleTeamTypeRelationship._0024hyA(m_owner, battleActorWeatherBuf);
		if (!(_0024Pm() ^ flag))
		{
			battleActorWeatherBuf._0024jcA(_0024qm(), _1: true);
		}
	}

	protected bool _0024Pm()
	{
		return m_confInfo.FuncParams.get_Item(0) > 0;
	}

	protected int _0024qm()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
