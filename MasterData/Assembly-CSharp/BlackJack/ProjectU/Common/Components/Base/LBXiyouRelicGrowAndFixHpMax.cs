using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicGrowAndFixHpMax : LBXiyouRelicGrowWithBattleWinBase, IEventListener<XiyouEvent>
{
	public LBXiyouRelicGrowAndFixHpMax(XiyouRelicInfo _1, IXiyouGameEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024sKe()
	{
		int num = _0024ANc();
		int num2 = _0024BNc();
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(num2);
		if (configDataActorBufInfo != null && configDataActorBufInfo.LevelMax >= num)
		{
			m_env._0024Rke(_0024Qnc().P1);
		}
	}

	private int _0024BNc()
	{
		return _0024Qnc().P2;
	}
}
