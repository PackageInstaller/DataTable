namespace BlackJack.ProjectU.Common.Components.Base;

public class LBSpringFestivalMakeMoneyOperationalActivityBase : LBOperationalActivityBase, ILBSpringFestivalMakeMoneyOperationalActivityBase, ILBOperationalActivityBase
{
	private readonly MakeMoneyInfo _0024Hob;

	public LBSpringFestivalMakeMoneyOperationalActivityBase(OperationalActivityInfoBase p1, ILBOperationalActivityEnv p2)
		: base(p1, p2)
	{
		_0024Hob = (MakeMoneyInfo)p1;
	}

	public override void _0024Nke()
	{
		base._0024Nke();
		m_env._0024Sle(this);
	}

	public int _0024CKe()
	{
		if (m_config.OperationalActivityParms.Count > 0)
		{
			return m_config.OperationalActivityParms.get_Item(0).P2;
		}
		return 0;
	}

	public int _0024dKe()
	{
		return _0024Hob.Level;
	}

	public int _0024DKe()
	{
		return _0024Hob.Exp;
	}

	public int _0024eKe()
	{
		return _0024Hob.TodayMakeMoneyTimes;
	}

	public int _0024EKe()
	{
		return _0024Hob.HighestScore;
	}

	public int _0024fKe(int p1)
	{
		if (!_0024Hob.AccumulateKillMonsterCount.ContainsKey(p1))
		{
			return 0;
		}
		return _0024Hob.AccumulateKillMonsterCount.get_Item(p1);
	}

	public int _0024FKe()
	{
		return _0024Hob.AccumulateCompletedCount;
	}
}
