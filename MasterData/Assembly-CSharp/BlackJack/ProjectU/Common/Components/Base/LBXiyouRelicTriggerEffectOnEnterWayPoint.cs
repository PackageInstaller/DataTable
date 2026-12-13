namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicTriggerEffectOnEnterWayPoint : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicTriggerEffectOnEnterWayPoint(XiyouRelicInfo _1, IXiyouGameEnv _1)
		: base(_1, _1)
	{
	}

	public void _0024lHd(XiyouEvent _1)
	{
		if (_1 is XiyouEventSelectWayPoint)
		{
			_0024Qrc();
		}
	}

	private void _0024Qrc()
	{
		m_env._0024kQe(_0024rrc());
	}

	private int _0024rrc()
	{
		return _0024Irc().P1;
	}
}
