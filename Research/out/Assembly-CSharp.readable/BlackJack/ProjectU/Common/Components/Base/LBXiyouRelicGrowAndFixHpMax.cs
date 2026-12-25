using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouRelicGrowAndFixHpMax : LBXiyouRelicGrowWithBattleWinBase, IEventListener<XiyouEvent>
{
	public LBXiyouRelicGrowAndFixHpMax(XiyouRelicInfo p1, IXiyouGameEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024bSe()
	{
		int num = _0024Msc();
		int p = _0024Nsc();
		ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p);
		if (configDataActorBufInfo != null && configDataActorBufInfo.LevelMax >= num)
		{
			m_env._0024Ase(_0024Csc().P1);
		}
	}

	private int _0024Nsc()
	{
		return _0024Csc().P2;
	}
}
