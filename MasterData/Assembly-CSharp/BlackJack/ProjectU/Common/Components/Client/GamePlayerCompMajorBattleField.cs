using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompMajorBattleField : GamePlayerCompMajorBattleFieldBase, IGamePlayerCompMajorBattleField, IGamePlayerCompMajorBattleFieldBase, IGamePlayerComp, IGamePlayerMajorBattleFieldBase, IGamePlayerMajorBattleField, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	private IGamePlayerCompBag _0024oeb;

	public bool _0024STd(BattleType p1, List<int> p2)
	{
		if (p1 != BattleType.BattleType_MajorBattleField)
		{
			return false;
		}
		p2.Clear();
		int num = m_compBattleBase._0024KKd(0);
		int num2 = m_compBattleBase._0024KKd(1);
		MajorBattleFieldTeamInfo majorBattleFieldTeamInfo = _0024PDe(num, num2);
		if (majorBattleFieldTeamInfo == null || !majorBattleFieldTeamInfo.IsDeployed)
		{
			_0024qrB("MajorBattleField recommend formation unavailable: EntryId={0} TeamId={1}", num, num2);
			return true;
		}
		p2.Add(num2);
		foreach (int deputyCharId in majorBattleFieldTeamInfo.DeputyCharIds)
		{
			if (!p2.Contains(deputyCharId))
			{
				p2.Add(deputyCharId);
			}
		}
		return true;
	}

	public bool _0024tTd(BattleType p1)
	{
		return p1 != BattleType.BattleType_MajorBattleField;
	}

	public void _0024TTd(BattleType p1, bool p2, ref bool p3, List<int> p4)
	{
	}

	public bool _0024uTd(BattleType p1, int p2)
	{
		return true;
	}

	public GamePlayerCompMajorBattleField(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024oeb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return _0024oeb != null;
	}

	public bool _0024xYd(int p1, List<int> p2, List<int> p3, out MajorBattleFieldOperationResultInfo p4)
	{
		List<ObjectGameEvent> list = new List<ObjectGameEvent>();
		_0024PZB(p1, p2, p3, list, out p4);
		_0024hac(list);
		return true;
	}

	public bool _0024XYd(int p1, int p2, List<int> p3)
	{
		_0024qZB(p1, p2, p3);
		return true;
	}

	public bool _0024yYd(int p1, int p2)
	{
		_0024QZB(p1, p2);
		return true;
	}

	public bool _0024YYd(int p1, int p2, List<int> p3, out MajorBattleFieldOperationResultInfo p4)
	{
		List<ObjectGameEvent> list = new List<ObjectGameEvent>();
		_0024rZB(p1, p2, p3, list, out p4);
		_0024hac(list);
		return true;
	}

	public bool _0024zYd(int p1, int p2, MajorBattleFieldTeamBattleInfo p3, int p4)
	{
		if (p3 == null || p3.PathGridIds == null || p3.PathGridIds.Count < 2)
		{
			return false;
		}
		List<int> pathGridIds = p3.PathGridIds;
		if (p3.FromGridId != pathGridIds.get_Item(0) || p3.TargetGridId != pathGridIds.get_Item(pathGridIds.Count - 1))
		{
			return false;
		}
		MajorBattleFieldRunInfo majorBattleFieldRunInfo = _0024pDe(p1);
		if (majorBattleFieldRunInfo == null || !majorBattleFieldRunInfo.Teams.ContainsKey(p2) || !_0024TZB(p1, majorBattleFieldRunInfo, p3.TargetGridId, out var p5, out var _))
		{
			return false;
		}
		MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo = majorBattleFieldRunInfo.Enemies.Values.FirstOrDefault((MajorBattleFieldEnemyInfo majorBattleFieldEnemyInfo2) => !majorBattleFieldEnemyInfo2.IsDefeated && majorBattleFieldEnemyInfo2.GridId == p3.TargetGridId);
		m_compBattleBase._0024MKd(p4);
		m_compBattleBase._0024LKd(BattleType.BattleType_MajorBattleField, p1, p2, majorBattleFieldRunInfo.Difficulty, majorBattleFieldEnemyInfo?.EnemyId ?? 0, p5, p3.TargetGridId, p3.FromGridId, majorBattleFieldRunInfo.Supply, majorBattleFieldRunInfo.DeputyCharIds.Count, _0024nZB(p1, p2, p3.TargetGridId));
		m_dcBase._0024bdE(p1, p2, p3);
		return true;
	}

	public bool _0024SOE(int p1, int p2, bool p3, int p4, Dictionary<int, int> p5, List<int> p6, BattleRecord p7, BattleStatisticsInfo p8, out MajorBattleFieldOperationResultInfo p9)
	{
		p9 = null;
		if (m_compBattleBase._0024kKd() != BattleType.BattleType_MajorBattleField || m_compBattleBase._0024KKd(0) != p1 || m_compBattleBase._0024KKd(1) != p2)
		{
			return false;
		}
		_0024wac(p1, p2, p3, p4, p5, p6, p7, p8, out p9);
		m_compBattleBase._0024Dld(p1: true);
		return true;
	}

	public bool _0024azd(int p1, out MajorBattleFieldOperationResultInfo p2)
	{
		List<ObjectGameEvent> list = new List<ObjectGameEvent>();
		_0024sZB(p1, list, out p2);
		_0024hac(list);
		return true;
	}

	public bool _0024Azd(int p1, int p2)
	{
		_0024SZB(p1, p2);
		return true;
	}

	public bool _0024bzd(int p1)
	{
		_0024tZB(p1);
		return true;
	}

	public bool _0024Bzd(int p1, int p2, List<BagItem> p3)
	{
		_0024oeb._0024Rud(p3, GameFunctionType.GameFunctionType_MajorBattleField, p2.ToString());
		m_dcBase._0024kdE(p1, p2);
		return true;
	}

	public bool _0024czd(int p1, int p2, List<BagItem> p3)
	{
		_0024oeb._0024Rud(p3, GameFunctionType.GameFunctionType_MajorBattleField, p2.ToString());
		m_dcBase._0024KdE(p1, p2);
		return true;
	}
}
