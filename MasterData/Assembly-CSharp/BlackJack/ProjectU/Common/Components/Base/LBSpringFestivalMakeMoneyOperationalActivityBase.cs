namespace BlackJack.ProjectU.Common.Components.Base;

public class LBSpringFestivalMakeMoneyOperationalActivityBase : LBOperationalActivityBase, ILBSpringFestivalMakeMoneyOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly MakeMoneyInfo _0024kNb;

	public LBSpringFestivalMakeMoneyOperationalActivityBase(OperationalActivityInfoBase _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024kNb = (MakeMoneyInfo)_1;
	}

	public override void _0024YIe()
	{
		base._0024YIe();
		m_env._0024Dke(this);
	}

	public int _0024Nje()
	{
		if (m_config.OperationalActivityParms.Count > 0)
		{
			return m_config.OperationalActivityParms.get_Item(0).P2;
		}
		return 0;
	}

	public int _0024oje()
	{
		return _0024kNb.Level;
	}

	public int _0024Oje()
	{
		return _0024kNb.Exp;
	}

	public int _0024pje()
	{
		return _0024kNb.TodayMakeMoneyTimes;
	}

	public int _0024Pje()
	{
		return _0024kNb.HighestScore;
	}

	public int _0024qje(int _1)
	{
		if (!_0024kNb.AccumulateKillMonsterCount.ContainsKey(_1))
		{
			return 0;
		}
		return _0024kNb.AccumulateKillMonsterCount.get_Item(_1);
	}

	public int _0024Qje()
	{
		return _0024kNb.AccumulateCompletedCount;
	}
}
