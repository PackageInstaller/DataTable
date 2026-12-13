using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSoulPlan : GamePlayerCompSoulPlanBase, IGamePlayerCompSoulPlan, IGamePlayerCompSoulPlanBase, IGamePlayerSoulPlanBase, IGamePlayerComp, IGamePlayerSoulPlan
{
	private ISoulPlanDataContainer _0024Udb;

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
		_0024Udb = _0024kPB()._0024PLd() as ISoulPlanDataContainer;
		return true;
	}

	public void _0024hXd(SoulPlanInfo _1)
	{
		_1.m_name = _1.m_name.Trim();
		_0024BGc(_1);
	}

	public void _0024HXd(int _1)
	{
		m_dcBase._0024CBE(_1);
		_0024GGc();
	}

	public void _0024iXd(int _1, int _1)
	{
		SoulItemInfo[] array = m_compCharacter._0024ahD(_1)._0024VDC();
		int _2;
		foreach (SoulItemInfo soulItemInfo in array)
		{
			if (soulItemInfo != null && !m_compCharacter._0024viD(_1, soulItemInfo.InstanceId, out _2))
			{
				_0024mPB("GamePlayerCompSoulPlan::ApplySoulPlan take down soul fail. errCode={0} charId={1} soulInstanceId={2}", _2, _1, soulItemInfo.InstanceId);
				return;
			}
		}
		SoulPlanInfo soulPlanInfo = m_dcBase._0024BBE(_1);
		for (int j = 0; j < soulPlanInfo.m_soulInstanceIds.Length; j++)
		{
			long num = soulPlanInfo.m_soulInstanceIds[j];
			if (num != 0L && !m_compCharacter._0024uiD(_1, num, j, out _2))
			{
				_0024mPB("GamePlayerCompSoulPlan::ApplySoulPlan inlay soul fail. errCode={0} charId={1} soulInstanceId={2} slot={3}", _2, _1, num, j);
				break;
			}
		}
	}

	public void _0024IXd(int _1, bool _1)
	{
		SoulPlanInfo soulPlanInfo = m_dcBase._0024BBE(_1);
		if (soulPlanInfo != null)
		{
			SoulPlanInfo soulPlanInfo2 = soulPlanInfo._0024fmb();
			soulPlanInfo2.m_isTop = _1;
			_0024BGc(soulPlanInfo2);
		}
	}

	public IEnumerable<SoulFilterPlanInfo> _0024jXd()
	{
		return _0024Udb._0024jaD();
	}

	public void _0024JXd(SoulFilterPlanInfo _1)
	{
		_0024eGc(_1);
	}

	public void _0024kXd(int _1, SoulFilterPlanInfo _1)
	{
		_0024EGc(_1, _1);
	}

	public void _0024KXd(int _1, string _1)
	{
		_0024fGc(_1, _1);
	}

	public void _0024lXd(int _1)
	{
		_0024FGc(_1);
	}

	public void _0024LXd(List<SoulFilterPlanInfo> _1)
	{
		_0024gGc(_1);
	}
}
