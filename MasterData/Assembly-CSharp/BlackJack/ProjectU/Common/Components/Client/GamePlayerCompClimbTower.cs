using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using ProjectU.LogicComp.Comp.Base.ClimbTower;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompClimbTower(IGamePlayerCompOwner _1) : GamePlayerCompClimbTowerBase(_1), IGamePlayerCompClimbTower, IGamePlayerCompClimbTowerBase, IGamePlayerComp, IGamePlayerClimbTowerBase, IGamePlayerClimbTower
{
	private IGamePlayerCompBag _0024dbb;

	private readonly Dictionary<int, IStaticActor> _0024Dbb = new Dictionary<int, IStaticActor>();

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024dbb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public override void _0024Kqd(int _1, int _1, ClimbTowerCompletedWayPointEventResult _1)
	{
		IClimbTowerGame climbTowerGame = _0024OID(_1);
		if (climbTowerGame != null)
		{
			if (_1.TreaureBoxEventResult != null)
			{
				_0024aHB(climbTowerGame, _1.TreaureBoxEventResult.CompletedRewards, GameFunctionType.GameFunctionType_ClimbTower);
			}
			else if (_1.BattleEventResult != null)
			{
				_0024aHB(climbTowerGame, _1.BattleEventResult.CompletedRewards, GameFunctionType.GameFunctionType_ClimbTower);
			}
			base._0024Kqd(_1, _1, _1);
		}
	}

	protected void _0024aHB(IClimbTowerGame _1, List<BagItem> _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_None, string _1 = "")
	{
		List<BagItem> list = new List<BagItem>();
		List<BagItem> list2 = new List<BagItem>();
		ConfigDataClimbTowerGameInfo towerConfig = _1.GetTowerConfig();
		foreach (BagItem item in _1)
		{
			if (item.m_type == ItemType.ItemType_Currency && towerConfig.Currencies.Contains(item.m_itemId))
			{
				list.Add(item);
				continue;
			}
			m_dcBase._0024Spe(_1.GetTowerId(), item.m_itemId, item.m_count);
			list2.Add(item);
		}
		_0024dbb._0024LOd(list2, _1);
		foreach (BagItem item2 in list)
		{
			_1.AddGameCurrencyCount((CurrencyType)item2.m_itemId, item2.m_count);
		}
	}

	public void _0024lqd(int _1, ClimbTowerEventInfo _1)
	{
		IClimbTowerGame climbTowerGame = _0024OID(_1);
		if (climbTowerGame == null)
		{
			return;
		}
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1);
		if (configDataClimbTowerGameInfo == null)
		{
			return;
		}
		climbTowerGame.SetCurrEventInfo(_1);
		foreach (CurrencyCost item in configDataClimbTowerGameInfo.TreasureCardDropRefreshCost)
		{
			climbTowerGame.AddGameCurrencyCount(item.CurrencyType, -item.Count);
		}
		m_dcBase._0024spe(_1);
	}

	public IStaticActor _0024Lqd(int _1, int _1)
	{
		if (_0024Dbb.TryGetValue(_1, out var value))
		{
			return value;
		}
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1);
		if (configDataClimbTowerGameInfo == null)
		{
			return null;
		}
		int actorPool = configDataClimbTowerGameInfo.ActorPool;
		ConfigDataStaticActorPoolInfo configDataStaticActorPoolInfo = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(actorPool);
		value = _0024tOB(_1, configDataStaticActorPoolInfo.Param1);
		_0024Dbb.Add(_1, value);
		return value;
	}

	public bool _0024mqd(int _1, int _1)
	{
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1);
		if (configDataClimbTowerGameInfo == null)
		{
			return false;
		}
		int num = m_dcBase._0024tpe(_1);
		ClimbTowerActorUnlockCondition climbTowerActorUnlockCondition = configDataClimbTowerGameInfo.ActorUnlockCondition.Find((ClimbTowerActorUnlockCondition climbTowerActorUnlockCondition2) => climbTowerActorUnlockCondition2.ActorId == _1);
		if (climbTowerActorUnlockCondition != null && climbTowerActorUnlockCondition.FinishCount > num)
		{
			return false;
		}
		return true;
	}

	public int _0024Mqd()
	{
		return m_dcBase._0024Upe();
	}

	public int _0024nqd()
	{
		return m_dcBase._0024wpe();
	}

	public bool _0024Nqd(int _1)
	{
		return m_dcBase._0024ype(_1);
	}
}
