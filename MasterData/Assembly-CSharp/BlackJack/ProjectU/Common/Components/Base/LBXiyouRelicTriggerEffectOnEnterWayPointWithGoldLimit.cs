namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicTriggerEffectOnEnterWayPointWithGoldLimit : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicTriggerEffectOnEnterWayPointWithGoldLimit(XiyouRelicInfo _1, IXiyouGameEnv _1)
		: base(_1, _1)
	{
	}

	public void _0024lHd(XiyouEvent _1)
	{
		if (_1 is XiyouEventSelectWayPoint && m_env._0024KQe() < _0024Nrc())
		{
			_0024Mrc();
		}
	}

	private void _0024Mrc()
	{
		m_env._0024kQe(_0024nrc());
	}

	private int _0024nrc()
	{
		return _0024Irc().P1;
	}

	private int _0024Nrc()
	{
		return _0024Irc().P2;
	}
}
