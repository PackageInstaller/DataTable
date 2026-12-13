using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicGrowAndFixHpMax : LBXiyouRelicGrowWithBattleWinBase, IEventListener<XiyouEvent>
{
	public LBXiyouRelicGrowAndFixHpMax(XiyouRelicInfo _1, IXiyouGameEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024mre()
	{
		int num = _0024Src();
		int num2 = _0024Trc();
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(num2);
		if (configDataActorBufInfo != null && configDataActorBufInfo.LevelMax >= num)
		{
			m_env._0024LQe(_0024Irc().P1);
		}
	}

	private int _0024Trc()
	{
		return _0024Irc().P2;
	}
}
