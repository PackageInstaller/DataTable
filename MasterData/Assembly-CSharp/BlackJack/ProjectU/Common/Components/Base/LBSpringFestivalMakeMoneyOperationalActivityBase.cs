namespace BlackJack.ProjectU.Common.Components.Base;

public class LBSpringFestivalMakeMoneyOperationalActivityBase : LBOperationalActivityBase, ILBSpringFestivalMakeMoneyOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly MakeMoneyInfo _0024Jlb;

	public LBSpringFestivalMakeMoneyOperationalActivityBase(OperationalActivityInfoBase _1, ILBOperationalActivityEnv _1)
		: base(_1, _1)
	{
		_0024Jlb = (MakeMoneyInfo)_1;
	}

	public override void _0024MCe()
	{
		base._0024MCe();
		m_env._0024RDe(this);
	}

	public int _0024Bde()
	{
		if (m_config.OperationalActivityParms.Count > 0)
		{
			return m_config.OperationalActivityParms.get_Item(0).P2;
		}
		return 0;
	}

	public int _0024cde()
	{
		return _0024Jlb.Level;
	}

	public int _0024Cde()
	{
		return _0024Jlb.Exp;
	}

	public int _0024dde()
	{
		return _0024Jlb.TodayMakeMoneyTimes;
	}

	public int _0024Dde()
	{
		return _0024Jlb.HighestScore;
	}

	public int _0024ede(int _1)
	{
		if (!_0024Jlb.AccumulateKillMonsterCount.ContainsKey(_1))
		{
			return 0;
		}
		return _0024Jlb.AccumulateKillMonsterCount.get_Item(_1);
	}

	public int _0024Ede()
	{
		return _0024Jlb.AccumulateCompletedCount;
	}
}
