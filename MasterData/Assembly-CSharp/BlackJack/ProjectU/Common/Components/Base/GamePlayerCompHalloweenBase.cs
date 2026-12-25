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

	public GamePlayerCompHalloweenBase(IGamePlayerCompOwner p1)
		: base(p1)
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
		m_dcBase = _0024NrB()._0024Nrd();
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public bool _0024SZD(int p1, out int p2)
	{
		ConfigDataHalloweenLevel configDataHalloweenLevel = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(p1);
		if (configDataHalloweenLevel == null)
		{
			p2 = 6704;
			return false;
		}
		if (!m_dcBase._0024nBE().Contains(p1) && !m_compBagBase._0024YiD(ItemType.ItemType_Material, configDataHalloweenLevel.NeedItemId, 1))
		{
			p2 = 3005;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p2 = 8946;
			return false;
		}
		p2 = 0;
		return true;
	}

	public void _0024tZD(int p1)
	{
		ConfigDataHalloweenLevel configDataHalloweenLevel = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(p1);
		if (configDataHalloweenLevel != null)
		{
			m_operateLog.OutputFightOperateLog(configDataHalloweenLevel.BattleSceneId, BattleType.BattleType_Halloween, BattleControlType.BattleControlType_Mone, BattleResult.Start);
		}
		m_compBattleBase._0024LKd(BattleType.BattleType_Halloween, p1, configDataHalloweenLevel.BattleSceneId);
	}

	public void _0024TZD(bool p1, int p2, BattleRecord p3, BattleStatisticsInfo p4)
	{
		if (p1)
		{
			if (!m_dcBase._0024nBE().Contains(p2))
			{
				ConfigDataHalloweenLevel configDataHalloweenLevel = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(p2);
				m_compBagBase._0024OiD(ItemType.ItemType_Material, configDataHalloweenLevel.NeedItemId, 1, GameFunctionType.GameFunctionType_HalloweenLevel);
				m_dcBase._0024NBE(p2);
				int groupId = configDataHalloweenLevel.GroupId;
				bool flag = true;
				foreach (int item in m_dcBase._0024nBE())
				{
					ConfigDataHalloweenLevel configDataHalloweenLevel2 = ConfigDataLoader.Instance.GetConfigDataHalloweenLevel(item);
					if (configDataHalloweenLevel2 != null && item != p2 && configDataHalloweenLevel2.GroupId == groupId)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.HalloweenBattleNewGroupComplete, groupId));
				}
				_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.HalloweenBattleFinish, p2));
			}
			m_compBattleBase._0024Eld(BattleType.BattleType_Halloween, p3, p4);
		}
		m_compBattleBase._0024rKd();
	}

	public bool _0024uZD(int p1, out int p2)
	{
		if (m_dcBase._0024oBE().Contains(p1))
		{
			p2 = 6703;
			return false;
		}
		HashSet<int> hashSet = m_dcBase._0024nBE();
		foreach (ConfigDataHalloweenLevel level in ConfigDataLoader.Instance.GetConfigDataHalloweenLevelGroup(p1).Levels)
		{
			if (!hashSet.Contains(level.ID))
			{
				p2 = 6702;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public void _0024UZD(int p1)
	{
		m_dcBase._0024OBE(p1);
	}
}
