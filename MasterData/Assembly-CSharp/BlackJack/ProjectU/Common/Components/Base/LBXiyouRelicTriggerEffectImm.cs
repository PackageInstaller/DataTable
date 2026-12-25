namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicTriggerEffectImm : LBXiyouRelic
{
	public LBXiyouRelicTriggerEffectImm(XiyouRelicInfo p1, IXiyouGameEnv p2)
		: base(p1, p2)
	{
	}

	public void _0024Jsc()
	{
		m_env._0024zRe(_0024ksc());
	}

	private int _0024ksc()
	{
		return _0024Csc().P1;
	}
}
