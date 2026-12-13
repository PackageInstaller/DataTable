namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicTriggerEffectOnEnterWayPointWithCardPackCoinLimit : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicTriggerEffectOnEnterWayPointWithCardPackCoinLimit(XiyouRelicInfo _1, IXiyouGameEnv _1)
		: base(_1, _1)
	{
	}

	public void _0024lHd(XiyouEvent _1)
	{
		if (_1 is XiyouEventSelectWayPoint && m_env._0024lQe() < _0024prc())
		{
			_0024orc();
		}
	}

	private void _0024orc()
	{
		m_env._0024kQe(_0024Orc());
	}

	private int _0024Orc()
	{
		return _0024Irc().P1;
	}

	private int _0024prc()
	{
		return _0024Irc().P2;
	}
}
