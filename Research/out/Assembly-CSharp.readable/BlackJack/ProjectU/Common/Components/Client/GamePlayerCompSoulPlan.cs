using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSoulPlan : GamePlayerCompSoulPlanBase, IGamePlayerCompSoulPlan, IGamePlayerCompSoulPlanBase, IGamePlayerSoulPlanBase, IGamePlayerComp, IGamePlayerSoulPlan
{
	private ISoulPlanDataContainer _0024OFb;

	public GamePlayerCompSoulPlan(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024OFb = _0024NrB()._0024Urd() as ISoulPlanDataContainer;
		return true;
	}

	public void _0024tdD(SoulPlanInfo p1)
	{
		p1.m_name = p1.m_name.Trim();
		_0024pJc(p1);
	}

	public void _0024TdD(int p1)
	{
		m_dcBase._0024BJE(p1);
		_0024uJc();
	}

	public void _0024udD(int p1, int p2)
	{
		SoulItemInfo[] array = m_compCharacter._0024snD(p2)._0024njC();
		int p3;
		foreach (SoulItemInfo soulItemInfo in array)
		{
			if (soulItemInfo != null && !m_compCharacter._0024nOD(p2, soulItemInfo.InstanceId, out p3))
			{
				_0024PrB("GamePlayerCompSoulPlan::ApplySoulPlan take down soul fail. errCode={0} charId={1} soulInstanceId={2}", p3, p2, soulItemInfo.InstanceId);
				return;
			}
		}
		SoulPlanInfo soulPlanInfo = m_dcBase._0024AJE(p1);
		for (int j = 0; j < soulPlanInfo.m_soulInstanceIds.Length; j++)
		{
			long num = soulPlanInfo.m_soulInstanceIds[j];
			if (num != 0L && !m_compCharacter._0024mOD(p2, num, j, out p3))
			{
				_0024PrB("GamePlayerCompSoulPlan::ApplySoulPlan inlay soul fail. errCode={0} charId={1} soulInstanceId={2} slot={3}", p3, p2, num, j);
				break;
			}
		}
	}

	public void _0024UdD(int p1, bool p2)
	{
		SoulPlanInfo soulPlanInfo = m_dcBase._0024AJE(p1);
		if (soulPlanInfo != null)
		{
			SoulPlanInfo soulPlanInfo2 = soulPlanInfo._0024OMb();
			soulPlanInfo2.m_isTop = p2;
			_0024pJc(soulPlanInfo2);
		}
	}

	public IEnumerable<SoulFilterPlanInfo> _0024vdD()
	{
		return _0024OFb._0024IgD();
	}

	public void _0024VdD(SoulFilterPlanInfo p1)
	{
		_0024RJc(p1);
	}

	public void _0024wdD(int p1, SoulFilterPlanInfo p2)
	{
		_0024sJc(p1, p2);
	}

	public void _0024WdD(int p1, string p2)
	{
		_0024SJc(p1, p2);
	}

	public void _0024xdD(int p1)
	{
		_0024tJc(p1);
	}

	public void _0024XdD(List<SoulFilterPlanInfo> p1)
	{
		_0024TJc(p1);
	}
}
