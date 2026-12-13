using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompMountain : GamePlayerCompMountainBase, IGamePlayerCompMountain, IGamePlayerCompMountainBase, IGamePlayerComp, IGamePlayerMountainBase, IGamePlayerMountain
{
	private IGamePlayerCompBattle _0024UDb;

	private IGamePlayerCompBag _0024vDb;

	private IMountainDataContainer _0024VDb;

	public GamePlayerCompMountain(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024VDb = m_dcBase as IMountainDataContainer;
		_0024UDb = _0024fQB()._0024ypD<IGamePlayerCompBattle>("Battle");
		_0024vDb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024Jyd(int _1, DateTime _1, Queue<MountainBattleNodeInfo> _1, Queue<MountainEventNodeInfo> _1)
	{
		if (_0024ZCc())
		{
			_0024lie();
		}
		List<MountainNodeInfo> list = new List<MountainNodeInfo>();
		foreach (ConfigDataMountainChapterInfo chapter in ConfigDataLoader.Instance.GetConfigDataMountainInfo(_1).Chapters)
		{
			foreach (ConfigMountainNodeInfo node in chapter.Nodes)
			{
				switch (node.NodeType)
				{
				case MountainNodeType.MountainNodeType_Battle:
					list.Add(_1.Dequeue());
					break;
				case MountainNodeType.MountainNodeType_Event:
					list.Add(_1.Dequeue());
					break;
				}
			}
		}
		_0024yCc(_1, _1, list);
	}

	public int _0024kyd()
	{
		return m_dcBase._0024bCE();
	}

	public MountainCurrentNodeState _0024Kyd()
	{
		MountainCurrentNodeState mountainCurrentNodeState = new MountainCurrentNodeState(m_dcBase._0024bCE());
		mountainCurrentNodeState.NodeInfo = m_dcBase._0024iCE();
		mountainCurrentNodeState.NodeSelectIndex = m_dcBase._0024CCE();
		mountainCurrentNodeState.ShopBoughtIndexes.AddRange(m_dcBase._0024GCE());
		mountainCurrentNodeState.CurBattleUseArtifact = m_dcBase._0024FCE();
		mountainCurrentNodeState.DialogNodeSelectIndex = m_dcBase._0024DCE();
		mountainCurrentNodeState.BattleIsAngry = m_dcBase._0024ECE();
		return mountainCurrentNodeState;
	}

	public Dictionary<int, int> _0024lyd()
	{
		return m_dcBase._0024mCE();
	}

	public MountainSeasonStatisticsInfo _0024Lyd()
	{
		MountainSeasonStatisticsInfo mountainSeasonStatisticsInfo = new MountainSeasonStatisticsInfo();
		mountainSeasonStatisticsInfo.CharDeadTimes = m_dcBase._0024nCE();
		mountainSeasonStatisticsInfo.ArtifactKinds = m_dcBase._0024qCE().Count;
		mountainSeasonStatisticsInfo.GotRewards.AddRange(m_dcBase._0024KCE());
		mountainSeasonStatisticsInfo.KillEnemyCount = m_dcBase._0024pCE();
		mountainSeasonStatisticsInfo.ManualBattleTimes = m_dcBase._0024oCE();
		mountainSeasonStatisticsInfo.ShopBuyTimes = m_dcBase._0024tCE();
		mountainSeasonStatisticsInfo.BeforeExchangeItems.AddRange(m_beforeExchangeItems);
		mountainSeasonStatisticsInfo.AfterExchangeItems.AddRange(m_afterExchangeItems);
		return mountainSeasonStatisticsInfo;
	}

	public List<MountainNodeInfo> _0024myd()
	{
		return _0024VDb._0024ICE();
	}

	public int _0024Iyd()
	{
		return m_dcBase._0024zcE();
	}

	public void _0024jyd(bool _1, List<BagItem> _1, List<BagItem> _1, BattleRecord _1)
	{
		BattleResultStatInfo battleResultStatInfo = _0024UDb._0024OTd();
		string key = m_compBasicBase._0024ojD();
		List<int> value = null;
		List<int> list = null;
		IEnumerable<int> enumerable = null;
		if (_1)
		{
			list = battleResultStatInfo.m_attackerKillEnemyList;
			enumerable = battleResultStatInfo.m_deadAttackerCharIds;
			battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value);
		}
		_0024YCc(_1, value, list, enumerable, _1, battleResultStatInfo.m_battleTurnCount);
		if (_0024Kie())
		{
			_0024jie();
			m_afterExchangeItems.AddRange(_1);
		}
		if (_1)
		{
			_0024UDb._0024Ckd(BattleType.BattleType_Mountain, _1, battleResultStatInfo._0024MEb());
		}
	}

	public MountainSeasonState _0024Myd()
	{
		if (m_compOldWorldClassic._0024AIe(GameFunctionType.GameFunctionType_Mountain))
		{
			int num = m_dcBase._0024zcE();
			List<MountainNodeInfo> list = m_dcBase._0024ICE();
			if (num == 0 || list.Count == 0)
			{
				return MountainSeasonState.Completed;
			}
			if (!_0024Kie())
			{
				return MountainSeasonState.Working;
			}
			return MountainSeasonState.Completed;
		}
		if (m_dcBase._0024zcE() == 0 || _0024ZCc())
		{
			return MountainSeasonState.NotStart;
		}
		if (_0024Kie())
		{
			return MountainSeasonState.Completed;
		}
		return MountainSeasonState.Working;
	}

	public int _0024nyd()
	{
		return _0024VDb._0024VCE();
	}

	public void _0024Nyd(int _1, List<BagItem> _1)
	{
		_0024vDb._0024Ptd(_1);
		_0024Bdc(_1, _1);
	}
}
