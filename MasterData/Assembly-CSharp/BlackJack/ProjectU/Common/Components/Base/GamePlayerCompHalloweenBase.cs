using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompHalloweenBase : GamePlayerCompBase, IGamePlayerCompHalloweenBase, IGamePlayerComp, IGamePlayerHalloweenBase
{
	protected IHalloweenDataContainerBase m_dcBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IOperateLog m_operateLog;

	public GamePlayerCompHalloweenBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override string GetName()
	{
		return "Halloween";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024Lqd();
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		return true;
	}

	public bool _0024QYD(int _1, out int _1)
	{
		ConfigDataHalloweenLevel configDataHalloweenLevel = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(_1);
		if (configDataHalloweenLevel == null)
		{
			_1 = 6704;
			return false;
		}
		if (!m_dcBase._0024yaE().Contains(_1) && !m_compBagBase._0024WhD(ItemType.ItemType_Material, configDataHalloweenLevel.NeedItemId, 1))
		{
			_1 = 3005;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024rYD(int _1)
	{
		ConfigDataHalloweenLevel configDataHalloweenLevel = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(_1);
		if (configDataHalloweenLevel != null)
		{
			m_operateLog.OutputFightOperateLog(configDataHalloweenLevel.BattleSceneId, BattleType.BattleType_Halloween, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		}
		m_compBattleBase._0024JJd(BattleType.BattleType_Halloween, _1, configDataHalloweenLevel.BattleSceneId);
	}

	public void _0024RYD(bool _1, int _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		if (_1)
		{
			if (!m_dcBase._0024yaE().Contains(_1))
			{
				ConfigDataHalloweenLevel configDataHalloweenLevel = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(_1);
				m_compBagBase._0024MhD(ItemType.ItemType_Material, configDataHalloweenLevel.NeedItemId, 1, GameFunctionType.GameFunctionType_HalloweenLevel);
				m_dcBase._0024YaE(_1);
				int groupId = configDataHalloweenLevel.GroupId;
				bool flag = true;
				foreach (int item in m_dcBase._0024yaE())
				{
					ConfigDataHalloweenLevel configDataHalloweenLevel2 = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(item);
					if (configDataHalloweenLevel2 != null && item != _1 && configDataHalloweenLevel2.GroupId == groupId)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.HalloweenBattleNewGroupComplete, groupId));
				}
				_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.HalloweenBattleFinish, _1));
			}
			m_compBattleBase._0024Ckd(BattleType.BattleType_Halloween, _1, _1);
		}
		m_compBattleBase._0024pJd();
	}

	public bool _0024sYD(int _1, out int _1)
	{
		if (m_dcBase._0024zaE().Contains(_1))
		{
			_1 = 6703;
			return false;
		}
		HashSet<int> hashSet = m_dcBase._0024yaE();
		foreach (ConfigDataHalloweenLevel level in ConfigDataLoader.Instance.GetConfigDataHalloweenLevelGroup(_1).Levels)
		{
			if (!hashSet.Contains(level.ID))
			{
				_1 = 6702;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public void _0024SYD(int _1)
	{
		m_dcBase._0024ZaE(_1);
	}
}
