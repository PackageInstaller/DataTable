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
		m_dcBase = _0024kPB()._0024ILd();
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public bool _0024ztD(int _1, out int _1)
	{
		ConfigDataHalloweenLevel configDataHalloweenLevel = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(_1);
		if (configDataHalloweenLevel == null)
		{
			_1 = 6704;
			return false;
		}
		if (!m_dcBase._0024eue().Contains(_1) && !m_compBagBase._0024ycD(ItemType.ItemType_Material, configDataHalloweenLevel.NeedItemId, 1))
		{
			_1 = 3005;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024ZtD(int _1)
	{
		ConfigDataHalloweenLevel configDataHalloweenLevel = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(_1);
		if (configDataHalloweenLevel != null)
		{
			m_operateLog.OutputFightOperateLog(configDataHalloweenLevel.BattleSceneId, BattleType.BattleType_Halloween, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		}
		m_compBattleBase._0024Hfd(BattleType.BattleType_Halloween, _1, configDataHalloweenLevel.BattleSceneId);
	}

	public void _0024aTD(bool _1, int _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		if (_1)
		{
			if (!m_dcBase._0024eue().Contains(_1))
			{
				ConfigDataHalloweenLevel configDataHalloweenLevel = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(_1);
				m_compBagBase._0024ocD(ItemType.ItemType_Material, configDataHalloweenLevel.NeedItemId, 1, GameFunctionType.GameFunctionType_HalloweenLevel);
				m_dcBase._0024Eue(_1);
				int groupId = configDataHalloweenLevel.GroupId;
				bool flag = true;
				foreach (int item in m_dcBase._0024eue())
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
					_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.HalloweenBattleNewGroupComplete, groupId));
				}
				_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.HalloweenBattleFinish, _1));
			}
			m_compBattleBase._0024aFd(BattleType.BattleType_Halloween, _1, _1);
		}
		m_compBattleBase._0024nfd();
	}

	public bool _0024ATD(int _1, out int _1)
	{
		if (m_dcBase._0024fue().Contains(_1))
		{
			_1 = 6703;
			return false;
		}
		HashSet<int> hashSet = m_dcBase._0024eue();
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

	public void _0024bTD(int _1)
	{
		m_dcBase._0024Fue(_1);
	}
}
