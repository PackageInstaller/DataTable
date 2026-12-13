namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicTriggerEffectOnOpenCardPack : LBXiyouRelic, IEventListener<XiyouEvent>
{
	public LBXiyouRelicTriggerEffectOnOpenCardPack(XiyouRelicInfo _1, IXiyouGameEnv _1)
		: base(_1, _1)
	{
	}

	public void _0024lHd(XiyouEvent _1)
	{
		if (_1 is XiyouEventOpenCardPackage)
		{
			_0024Rrc();
		}
	}

	private void _0024Rrc()
	{
		m_env._0024kQe(_0024src());
	}

	private int _0024src()
	{
		return _0024Irc().P1;
	}
}
