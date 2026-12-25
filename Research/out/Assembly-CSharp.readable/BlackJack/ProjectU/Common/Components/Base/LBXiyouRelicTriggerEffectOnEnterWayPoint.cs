namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicTriggerEffectOnEnterWayPoint : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicTriggerEffectOnEnterWayPoint(XiyouRelicInfo p1, IXiyouGameEnv p2)
		: base(p1, p2)
	{
	}

	public void _0024nId(XiyouEvent p1)
	{
		if (p1 is XiyouEventSelectWayPoint)
		{
			_0024Ksc();
		}
	}

	private void _0024Ksc()
	{
		m_env._0024zRe(_0024lsc());
	}

	private int _0024lsc()
	{
		return _0024Csc().P1;
	}
}
