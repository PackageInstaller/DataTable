namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicTriggerEffectOnEnterWayPointWithCardPackCoinLimit : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicTriggerEffectOnEnterWayPointWithCardPackCoinLimit(XiyouRelicInfo p1, IXiyouGameEnv p2)
		: base(p1, p2)
	{
	}

	public void _0024nId(XiyouEvent p1)
	{
		if (p1 is XiyouEventSelectWayPoint && m_env._0024ase() < _0024jsc())
		{
			_0024isc();
		}
	}

	private void _0024isc()
	{
		m_env._0024zRe(_0024Isc());
	}

	private int _0024Isc()
	{
		return _0024Csc().P1;
	}

	private int _0024jsc()
	{
		return _0024Csc().P2;
	}
}
