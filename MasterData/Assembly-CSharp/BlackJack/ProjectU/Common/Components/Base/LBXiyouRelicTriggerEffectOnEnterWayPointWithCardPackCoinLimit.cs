namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicTriggerEffectOnEnterWayPointWithCardPackCoinLimit : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicTriggerEffectOnEnterWayPointWithCardPackCoinLimit(XiyouRelicInfo _1, IXiyouGameEnv _1)
		: base(_1, _1)
	{
	}

	public void _0024jdd(XiyouEvent _1)
	{
		if (_1 is XiyouEventSelectWayPoint && m_env._0024rke() < _0024xnc())
		{
			_0024wnc();
		}
	}

	private void _0024wnc()
	{
		m_env._0024qke(_0024Wnc());
	}

	private int _0024Wnc()
	{
		return _0024Qnc().P1;
	}

	private int _0024xnc()
	{
		return _0024Qnc().P2;
	}
}
