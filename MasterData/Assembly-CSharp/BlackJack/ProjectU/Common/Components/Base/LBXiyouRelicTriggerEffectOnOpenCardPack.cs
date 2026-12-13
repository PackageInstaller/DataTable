namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicTriggerEffectOnOpenCardPack : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicTriggerEffectOnOpenCardPack(XiyouRelicInfo _1, IXiyouGameEnv _1)
		: base(_1, _1)
	{
	}

	public void _0024jdd(XiyouEvent _1)
	{
		if (_1 is XiyouEventOpenCardPackage)
		{
			_0024Znc();
		}
	}

	private void _0024Znc()
	{
		m_env._0024qke(_0024aNc());
	}

	private int _0024aNc()
	{
		return _0024Qnc().P1;
	}
}
