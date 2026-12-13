namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicTriggerEffectOnEnterWayPoint : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicTriggerEffectOnEnterWayPoint(XiyouRelicInfo _1, IXiyouGameEnv _1)
		: base(_1, _1)
	{
	}

	public void _0024jdd(XiyouEvent _1)
	{
		if (_1 is XiyouEventSelectWayPoint)
		{
			_0024Ync();
		}
	}

	private void _0024Ync()
	{
		m_env._0024qke(_0024znc());
	}

	private int _0024znc()
	{
		return _0024Qnc().P1;
	}
}
