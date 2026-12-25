using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompClimbTower(IGamePlayerCompOwner p1) : GamePlayerCompClimbTowerBase(p1), IGamePlayerCompClimbTower, IGamePlayerCompClimbTowerBase, IGamePlayerComp, IGamePlayerClimbTowerBase, IGamePlayerClimbTower
{
	private IGamePlayerCompBag _0024wdb;

	private readonly Dictionary<int, IStaticActor> _0024Wdb = new Dictionary<int, IStaticActor>();

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024wdb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public override void _0024QVd(int p1, int p2, ClimbTowerCompletedWayPointEventResult p3)
	{
		IClimbTowerGame climbTowerGame = _0024GpD(p1);
		if (climbTowerGame != null)
		{
			if (p3.TreaureBoxEventResult != null)
			{
				_0024uIB(climbTowerGame, p3.TreaureBoxEventResult.CompletedRewards, GameFunctionType.GameFunctionType_ClimbTower);
			}
			else if (p3.BattleEventResult != null)
			{
				_0024uIB(climbTowerGame, p3.BattleEventResult.CompletedRewards, GameFunctionType.GameFunctionType_ClimbTower);
			}
			base._0024QVd(p1, p2, p3);
		}
	}

	protected void _0024uIB(IClimbTowerGame p1, List<BagItem> p2, GameFunctionType p3 = GameFunctionType.GameFunctionType_None, string p4 = "")
	{
		List<BagItem> list = new List<BagItem>();
		List<BagItem> list2 = new List<BagItem>();
		ConfigDataClimbTowerGameInfo towerConfig = p1.GetTowerConfig();
		foreach (BagItem item in p2)
		{
			if (item.m_type == ItemType.ItemType_Currency && towerConfig.Currencies.Contains(item.m_itemId))
			{
				list.Add(item);
				continue;
			}
			m_dcBase._0024Bxe(p1.GetTowerId(), item.m_itemId, item.m_count);
			list2.Add(item);
		}
		_0024wdb._0024Rud(list2, p3);
		foreach (BagItem item2 in list)
		{
			p1.AddGameCurrencyCount((CurrencyType)item2.m_itemId, item2.m_count);
		}
	}

	public void _0024rVd(int p1, ClimbTowerEventInfo p2)
	{
		IClimbTowerGame climbTowerGame = _0024GpD(p1);
		if (climbTowerGame == null)
		{
			return;
		}
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(p1);
		if (configDataClimbTowerGameInfo == null)
		{
			return;
		}
		climbTowerGame.SetCurrEventInfo(p2);
		foreach (CurrencyCost item in configDataClimbTowerGameInfo.TreasureCardDropRefreshCost)
		{
			climbTowerGame.AddGameCurrencyCount(item.CurrencyType, -item.Count);
		}
		m_dcBase._0024bxe(p1);
	}

	public IStaticActor _0024RVd(int p1, int p2)
	{
		if (_0024Wdb.TryGetValue(p2, out var value))
		{
			return value;
		}
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(p1);
		if (configDataClimbTowerGameInfo == null)
		{
			return null;
		}
		int actorPool = configDataClimbTowerGameInfo.ActorPool;
		ConfigDataStaticActorPoolInfo configDataStaticActorPoolInfo = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(actorPool);
		value = _0024WqB(p2, configDataStaticActorPoolInfo.Param1);
		_0024Wdb.Add(p2, value);
		return value;
	}

	public bool _0024sVd(int p1, int p2)
	{
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(p1);
		if (configDataClimbTowerGameInfo == null)
		{
			return false;
		}
		int num = m_dcBase._0024cxe(p1);
		ClimbTowerActorUnlockCondition climbTowerActorUnlockCondition = configDataClimbTowerGameInfo.ActorUnlockCondition.Find((ClimbTowerActorUnlockCondition climbTowerActorUnlockCondition2) => climbTowerActorUnlockCondition2.ActorId == p2);
		if (climbTowerActorUnlockCondition != null && climbTowerActorUnlockCondition.FinishCount > num)
		{
			return false;
		}
		return true;
	}

	public int _0024SVd()
	{
		return m_dcBase._0024Dxe();
	}

	public int _0024tVd()
	{
		return m_dcBase._0024fxe();
	}

	public bool _0024TVd(int p1)
	{
		return m_dcBase._0024hxe(p1);
	}
}
