namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicTriggerEffectOnEnterWayPointWithGoldLimit : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicTriggerEffectOnEnterWayPointWithGoldLimit(XiyouRelicInfo p1, IXiyouGameEnv p2)
		: base(p1, p2)
	{
	}

	public void _0024nId(XiyouEvent p1)
	{
		if (p1 is XiyouEventSelectWayPoint && m_env._0024ZRe() < _0024Hsc())
		{
			_0024Gsc();
		}
	}

	private void _0024Gsc()
	{
		m_env._0024zRe(_0024hsc());
	}

	private int _0024hsc()
	{
		return _0024Csc().P1;
	}

	private int _0024Hsc()
	{
		return _0024Csc().P2;
	}
}
