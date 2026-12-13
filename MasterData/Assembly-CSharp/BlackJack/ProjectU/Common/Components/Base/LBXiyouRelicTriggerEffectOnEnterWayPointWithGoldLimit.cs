namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicTriggerEffectOnEnterWayPointWithGoldLimit : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicTriggerEffectOnEnterWayPointWithGoldLimit(XiyouRelicInfo _1, IXiyouGameEnv _1)
		: base(_1, _1)
	{
	}

	public void _0024jdd(XiyouEvent _1)
	{
		if (_1 is XiyouEventSelectWayPoint && m_env._0024Qke() < _0024Vnc())
		{
			_0024Unc();
		}
	}

	private void _0024Unc()
	{
		m_env._0024qke(_0024vnc());
	}

	private int _0024vnc()
	{
		return _0024Qnc().P1;
	}

	private int _0024Vnc()
	{
		return _0024Qnc().P2;
	}
}
