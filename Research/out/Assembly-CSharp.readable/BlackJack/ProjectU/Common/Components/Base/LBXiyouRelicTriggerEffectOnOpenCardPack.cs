namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicTriggerEffectOnOpenCardPack : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicTriggerEffectOnOpenCardPack(XiyouRelicInfo p1, IXiyouGameEnv p2)
		: base(p1, p2)
	{
	}

	public void _0024nId(XiyouEvent p1)
	{
		if (p1 is XiyouEventOpenCardPackage)
		{
			_0024Lsc();
		}
	}

	private void _0024Lsc()
	{
		m_env._0024zRe(_0024msc());
	}

	private int _0024msc()
	{
		return _0024Csc().P1;
	}
}
