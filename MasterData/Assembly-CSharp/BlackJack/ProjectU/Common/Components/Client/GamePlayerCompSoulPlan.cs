using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSoulPlan : GamePlayerCompSoulPlanBase, IGamePlayerCompSoulPlan, IGamePlayerCompSoulPlanBase, IGamePlayerSoulPlanBase, IGamePlayerComp, IGamePlayerSoulPlan
{
	private ISoulPlanDataContainer _0024rfb;

	public GamePlayerCompSoulPlan(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024rfb = _0024fQB()._0024Sqd() as ISoulPlanDataContainer;
		return true;
	}

	public void _0024rcD(SoulPlanInfo _1)
	{
		_1.m_name = _1.m_name.Trim();
		_0024bjc(_1);
	}

	public void _0024RcD(int _1)
	{
		m_dcBase._0024liE(_1);
		_0024gjc();
	}

	public void _0024scD(int _1, int _1)
	{
		SoulItemInfo[] array = m_compCharacter._0024qmD(_1)._0024riC();
		int _2;
		foreach (SoulItemInfo soulItemInfo in array)
		{
			if (soulItemInfo != null && !m_compCharacter._0024lND(_1, soulItemInfo.InstanceId, out _2))
			{
				_0024hQB("GamePlayerCompSoulPlan::ApplySoulPlan take down soul fail. errCode={0} charId={1} soulInstanceId={2}", _2, _1, soulItemInfo.InstanceId);
				return;
			}
		}
		SoulPlanInfo soulPlanInfo = m_dcBase._0024kiE(_1);
		for (int j = 0; j < soulPlanInfo.m_soulInstanceIds.Length; j++)
		{
			long num = soulPlanInfo.m_soulInstanceIds[j];
			if (num != 0L && !m_compCharacter._0024kND(_1, num, j, out _2))
			{
				_0024hQB("GamePlayerCompSoulPlan::ApplySoulPlan inlay soul fail. errCode={0} charId={1} soulInstanceId={2} slot={3}", _2, _1, num, j);
				break;
			}
		}
	}

	public void _0024ScD(int _1, bool _1)
	{
		SoulPlanInfo soulPlanInfo = m_dcBase._0024kiE(_1);
		if (soulPlanInfo != null)
		{
			SoulPlanInfo soulPlanInfo2 = soulPlanInfo._0024Imb();
			soulPlanInfo2.m_isTop = _1;
			_0024bjc(soulPlanInfo2);
		}
	}

	public IEnumerable<SoulFilterPlanInfo> _0024tcD()
	{
		return _0024rfb._0024GfD();
	}

	public void _0024TcD(SoulFilterPlanInfo _1)
	{
		_0024Djc(_1);
	}

	public void _0024ucD(int _1, SoulFilterPlanInfo _1)
	{
		_0024ejc(_1, _1);
	}

	public void _0024UcD(int _1, string _1)
	{
		_0024Ejc(_1, _1);
	}

	public void _0024vcD(int _1)
	{
		_0024fjc(_1);
	}

	public void _0024VcD(List<SoulFilterPlanInfo> _1)
	{
		_0024Fjc(_1);
	}
}
