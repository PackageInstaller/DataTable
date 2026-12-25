using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompPreviewLevelBase : GamePlayerCompBase, IGamePlayerCompPreviewLevelBase, IGamePlayerComp, IGamePlayerPreviewLevelBase
{
	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IOperateLog m_operateLog;

	private IPreviewLevelDataContainerBase _0024Xob;

	protected GamePlayerCompPreviewLevelBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override string GetName()
	{
		return "PreviewLevel";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		_0024Xob = _0024NrB()._0024jRd();
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public bool _0024ode(int p1, int p2, out int p3)
	{
		if (ConfigDataLoader.Instance.GetConfigDataPreviewLevelInfo(p2) == null)
		{
			p3 = 3101;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p3 = 8946;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024ABe(p1);
		if (iLBOperationalActivityBase == null)
		{
			p3 = 3604;
			return false;
		}
		if (!iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
		{
			p3 = 3604;
			return false;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024Fke();
		if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.OperationalActivityParms.Count == 0)
		{
			p3 = 3101;
			return false;
		}
		ConfigDataPreviewLevelGroupInfo configDataPreviewLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataPreviewLevelGroupInfo(configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2);
		if (configDataPreviewLevelGroupInfo == null || !configDataPreviewLevelGroupInfo.LevelIdList.Contains(p2))
		{
			p3 = 13450;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024Ode(int p1)
	{
		return _0024Xob._0024uFE(p1);
	}

	protected void _0024Jfc(int p1, int p2)
	{
		ConfigDataPreviewLevelInfo configDataPreviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataPreviewLevelInfo(p2);
		m_compBattleBase._0024LKd(BattleType.BattleType_PreviewLevel, p1, p2, configDataPreviewLevelInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(p2, BattleType.BattleType_PreviewLevel, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024kfc(int p1, int p2, bool p3, List<int> p4, BattleRecord p5, BattleStatisticsInfo p6)
	{
		if (!p3)
		{
			m_compBattleBase._0024rKd();
		}
		else
		{
			if (ConfigDataLoader.Instance.GetConfigDataPreviewLevelInfo(p2) == null)
			{
				return;
			}
			foreach (int item in p4)
			{
				m_compBattleBase._0024YKd(item);
			}
			if (!_0024Xob._0024uFE(p2))
			{
				_0024Xob._0024TFE(p2);
			}
			m_compBattleBase._0024Eld(BattleType.BattleType_PreviewLevel, p5, p6);
			_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.PreviewLevelBattleVictory, p2, p1));
			m_compBattleBase._0024rKd();
		}
	}
}
