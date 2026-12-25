using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufChangeWeatherLifeTime : ActorBufTriggerable
{
	public ActorBufChangeWeatherLifeTime(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		BattleActorWeatherBuf battleActorWeatherBuf = ((IBattleActorCompOwner)m_owner)._0024OtC()._0024Xed();
		if (battleActorWeatherBuf == null)
		{
			DebugUtility._0024VDb("ActorBufChangeWeatherLifeTime, no weather");
			return;
		}
		bool flag = BattleTeamTypeRelationship._0024bYA(m_owner, battleActorWeatherBuf);
		if (!(_0024Pm() ^ flag))
		{
			battleActorWeatherBuf._0024ocA(_0024qm(), p2: true);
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
