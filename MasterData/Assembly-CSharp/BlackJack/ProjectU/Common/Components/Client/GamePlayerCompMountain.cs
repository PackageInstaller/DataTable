using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompMountain : GamePlayerCompMountainBase, IGamePlayerCompMountain, IGamePlayerCompMountainBase, IGamePlayerComp, IGamePlayerMountainBase, IGamePlayerMountain
{
	private IGamePlayerCompBattle _0024yBb;

	private IGamePlayerCompBag _0024YBb;

	private IMountainDataContainer _0024zBb;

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
		_0024zBb = m_dcBase as IMountainDataContainer;
		_0024yBb = _0024kPB()._0024ikD<IGamePlayerCompBattle>("Battle");
		_0024YBb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024Ztd(int _1, DateTime _1, Queue<MountainBattleNodeInfo> _1, Queue<MountainEventNodeInfo> _1)
	{
		if (_0024aAc())
		{
			_0024zBe();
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
		_0024Yac(_1, _1, list);
	}

	public int _0024aTd()
	{
		return m_dcBase._0024SVe();
	}

	public MountainCurrentNodeState _0024ATd()
	{
		MountainCurrentNodeState mountainCurrentNodeState = new MountainCurrentNodeState(m_dcBase._0024SVe());
		mountainCurrentNodeState.NodeInfo = m_dcBase._0024ZVe();
		mountainCurrentNodeState.NodeSelectIndex = m_dcBase._0024uVe();
		mountainCurrentNodeState.ShopBoughtIndexes.AddRange(m_dcBase._0024yVe());
		mountainCurrentNodeState.CurBattleUseArtifact = m_dcBase._0024xVe();
		mountainCurrentNodeState.DialogNodeSelectIndex = m_dcBase._0024vVe();
		mountainCurrentNodeState.BattleIsAngry = m_dcBase._0024wVe();
		return mountainCurrentNodeState;
	}

	public Dictionary<int, int> _0024bTd()
	{
		return m_dcBase._0024Dwe();
	}

	public MountainSeasonStatisticsInfo _0024BTd()
	{
		MountainSeasonStatisticsInfo mountainSeasonStatisticsInfo = new MountainSeasonStatisticsInfo();
		mountainSeasonStatisticsInfo.CharDeadTimes = m_dcBase._0024Ewe();
		mountainSeasonStatisticsInfo.ArtifactKinds = m_dcBase._0024Hwe().Count;
		mountainSeasonStatisticsInfo.GotRewards.AddRange(m_dcBase._0024cwe());
		mountainSeasonStatisticsInfo.KillEnemyCount = m_dcBase._0024Gwe();
		mountainSeasonStatisticsInfo.ManualBattleTimes = m_dcBase._0024Fwe();
		mountainSeasonStatisticsInfo.ShopBuyTimes = m_dcBase._0024Kwe();
		mountainSeasonStatisticsInfo.BeforeExchangeItems.AddRange(m_beforeExchangeItems);
		mountainSeasonStatisticsInfo.AfterExchangeItems.AddRange(m_afterExchangeItems);
		return mountainSeasonStatisticsInfo;
	}

	public List<MountainNodeInfo> _0024cTd()
	{
		return _0024zBb._0024awe();
	}

	public int _0024Ytd()
	{
		return m_dcBase._0024QVe();
	}

	public void _0024ztd(bool _1, List<BagItem> _1, List<BagItem> _1, BattleRecord _1)
	{
		BattleResultStatInfo battleResultStatInfo = _0024yBb._0024Kpd();
		string key = m_compBasicBase._0024PeD();
		List<int> value = null;
		List<int> list = null;
		IEnumerable<int> enumerable = null;
		if (_1)
		{
			list = battleResultStatInfo.m_attackerKillEnemyList;
			enumerable = battleResultStatInfo.m_deadAttackerCharIds;
			battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value);
		}
		_0024zac(_1, value, list, enumerable, _1, battleResultStatInfo.m_battleTurnCount);
		if (_0024YBe())
		{
			_0024xBe();
			m_afterExchangeItems.AddRange(_1);
		}
		if (_1)
		{
			_0024yBb._0024aFd(BattleType.BattleType_Mountain, _1, battleResultStatInfo._0024lEb());
		}
	}

	public MountainSeasonState _0024CTd()
	{
		if (m_compOldWorldClassic._0024Oce(GameFunctionType.GameFunctionType_Mountain))
		{
			int num = m_dcBase._0024QVe();
			List<MountainNodeInfo> list = m_dcBase._0024awe();
			if (num == 0 || list.Count == 0)
			{
				return MountainSeasonState.Completed;
			}
			if (!_0024YBe())
			{
				return MountainSeasonState.Working;
			}
			return MountainSeasonState.Completed;
		}
		if (m_dcBase._0024QVe() == 0 || _0024aAc())
		{
			return MountainSeasonState.NotStart;
		}
		if (_0024YBe())
		{
			return MountainSeasonState.Completed;
		}
		return MountainSeasonState.Working;
	}

	public int _0024dTd()
	{
		return _0024zBb._0024nwe();
	}

	public void _0024DTd(int _1, List<BagItem> _1)
	{
		_0024YBb._0024LOd(_1);
		_0024cAc(_1, _1);
	}
}
