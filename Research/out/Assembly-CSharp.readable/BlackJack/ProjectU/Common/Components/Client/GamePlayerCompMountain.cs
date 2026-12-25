using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompMountain : GamePlayerCompMountainBase, IGamePlayerCompMountain, IGamePlayerCompMountainBase, IGamePlayerComp, IGamePlayerMountainBase, IGamePlayerMountain
{
	private IGamePlayerCompBattle _0024seb;

	private IGamePlayerCompBag _0024Seb;

	private IMountainDataContainer _0024teb;

	public GamePlayerCompMountain(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024teb = m_dcBase as IMountainDataContainer;
		_0024seb = _0024NrB()._0024aQD<IGamePlayerCompBattle>("Battle");
		_0024Seb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public void _0024Lzd(int p1, DateTime p2, Queue<MountainBattleNodeInfo> p3, Queue<MountainEventNodeInfo> p4)
	{
		if (_0024NDc())
		{
			_0024aJe();
		}
		List<MountainNodeInfo> list = new List<MountainNodeInfo>();
		foreach (ConfigDataMountainChapterInfo chapter in ConfigDataLoader.Instance.GetConfigDataMountainInfo(p1).Chapters)
		{
			foreach (ConfigMountainNodeInfo node in chapter.Nodes)
			{
				switch (node.NodeType)
				{
				case MountainNodeType.MountainNodeType_Battle:
					list.Add(p3.Dequeue());
					break;
				case MountainNodeType.MountainNodeType_Event:
					list.Add(p4.Dequeue());
					break;
				}
			}
		}
		_0024mDc(p1, p2, list);
	}

	public int _0024mzd()
	{
		return m_dcBase._0024RDE();
	}

	public MountainCurrentNodeState _0024Mzd()
	{
		MountainCurrentNodeState mountainCurrentNodeState = new MountainCurrentNodeState(m_dcBase._0024RDE());
		mountainCurrentNodeState.NodeInfo = m_dcBase._0024YDE();
		mountainCurrentNodeState.NodeSelectIndex = m_dcBase._0024tDE();
		mountainCurrentNodeState.ShopBoughtIndexes.AddRange(m_dcBase._0024xDE());
		mountainCurrentNodeState.CurBattleUseArtifact = m_dcBase._0024wDE();
		mountainCurrentNodeState.DialogNodeSelectIndex = m_dcBase._0024uDE();
		mountainCurrentNodeState.BattleIsAngry = m_dcBase._0024vDE();
		return mountainCurrentNodeState;
	}

	public Dictionary<int, int> _0024nzd()
	{
		return m_dcBase._0024CeE();
	}

	public MountainSeasonStatisticsInfo _0024Nzd()
	{
		MountainSeasonStatisticsInfo mountainSeasonStatisticsInfo = new MountainSeasonStatisticsInfo();
		mountainSeasonStatisticsInfo.CharDeadTimes = m_dcBase._0024DeE();
		mountainSeasonStatisticsInfo.ArtifactKinds = m_dcBase._0024GeE().Count;
		mountainSeasonStatisticsInfo.GotRewards.AddRange(m_dcBase._0024beE());
		mountainSeasonStatisticsInfo.KillEnemyCount = m_dcBase._0024FeE();
		mountainSeasonStatisticsInfo.ManualBattleTimes = m_dcBase._0024EeE();
		mountainSeasonStatisticsInfo.ShopBuyTimes = m_dcBase._0024JeE();
		mountainSeasonStatisticsInfo.BeforeExchangeItems.AddRange(m_beforeExchangeItems);
		mountainSeasonStatisticsInfo.AfterExchangeItems.AddRange(m_afterExchangeItems);
		return mountainSeasonStatisticsInfo;
	}

	public List<MountainNodeInfo> _0024ozd()
	{
		return _0024teb._0024zDE();
	}

	public int _0024Kzd()
	{
		return m_dcBase._0024PDE();
	}

	public void _0024lzd(bool p1, List<BagItem> p2, List<BagItem> p3, BattleRecord p4)
	{
		BattleResultStatInfo battleResultStatInfo = _0024seb._0024QUd();
		string key = m_compBasicBase._0024qkD();
		List<int> value = null;
		List<int> p5 = null;
		IEnumerable<int> p6 = null;
		if (p1)
		{
			p5 = battleResultStatInfo.m_attackerKillEnemyList;
			p6 = battleResultStatInfo.m_deadAttackerCharIds;
			battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value);
		}
		_0024MDc(p1, value, p5, p6, p2, battleResultStatInfo.m_battleTurnCount);
		if (_0024Zje())
		{
			_0024yje();
			m_afterExchangeItems.AddRange(p3);
		}
		if (p1)
		{
			_0024seb._0024Eld(BattleType.BattleType_Mountain, p4, battleResultStatInfo._0024Sfb());
		}
	}

	public MountainSeasonState _0024Ozd()
	{
		if (m_compOldWorldClassic._0024PJe(GameFunctionType.GameFunctionType_Mountain))
		{
			int num = m_dcBase._0024PDE();
			List<MountainNodeInfo> list = m_dcBase._0024zDE();
			if (num == 0 || list.Count == 0)
			{
				return MountainSeasonState.Completed;
			}
			if (!_0024Zje())
			{
				return MountainSeasonState.Working;
			}
			return MountainSeasonState.Completed;
		}
		if (m_dcBase._0024PDE() == 0 || _0024NDc())
		{
			return MountainSeasonState.NotStart;
		}
		if (_0024Zje())
		{
			return MountainSeasonState.Completed;
		}
		return MountainSeasonState.Working;
	}

	public int _0024pzd()
	{
		return _0024teb._0024meE();
	}

	public void _0024Pzd(int p1, List<BagItem> p2)
	{
		_0024Seb._0024Rud(p2);
		_0024PDc(p1, p2);
	}
}
