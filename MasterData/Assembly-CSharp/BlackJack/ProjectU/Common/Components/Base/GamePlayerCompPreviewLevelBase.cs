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

	private IPreviewLevelDataContainerBase _0024Zlb;

	protected GamePlayerCompPreviewLevelBase(IGamePlayerCompOwner _1)
		: base(_1)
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
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		_0024Zlb = _0024kPB()._0024emd();
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public bool _0024UWD(int _1, int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataPreviewLevelInfo(_1) == null)
		{
			_1 = 3101;
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024hvD(_1);
		if (iLBOperationalActivityBase == null)
		{
			_1 = 3604;
			return false;
		}
		if (!iLBOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
		{
			_1 = 3604;
			return false;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = iLBOperationalActivityBase._0024ECe();
		if (configDataOperationalActivityInfo == null || configDataOperationalActivityInfo.OperationalActivityParms.Count == 0)
		{
			_1 = 3101;
			return false;
		}
		ConfigDataPreviewLevelGroupInfo configDataPreviewLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataPreviewLevelGroupInfo(configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2);
		if (configDataPreviewLevelGroupInfo == null || !configDataPreviewLevelGroupInfo.LevelIdList.Contains(_1))
		{
			_1 = 13450;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024vWD(int _1)
	{
		return _0024Zlb._0024vXe(_1);
	}

	protected void _0024wBc(int _1, int _1)
	{
		ConfigDataPreviewLevelInfo configDataPreviewLevelInfo = ConfigDataLoader.Instance.GetConfigDataPreviewLevelInfo(_1);
		m_compBattleBase._0024Hfd(BattleType.BattleType_PreviewLevel, _1, _1, configDataPreviewLevelInfo.BattleSceneId);
		m_operateLog.OutputFightOperateLog(_1, BattleType.BattleType_PreviewLevel, BattleControlType.BattleControlType_Mone, BattleResult.Start);
	}

	protected void _0024WBc(int _1, int _1, bool _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		if (!_1)
		{
			m_compBattleBase._0024nfd();
		}
		else
		{
			if (ConfigDataLoader.Instance.GetConfigDataPreviewLevelInfo(_1) == null)
			{
				return;
			}
			foreach (int item in _1)
			{
				m_compBattleBase._0024Ufd(item);
			}
			if (!_0024Zlb._0024vXe(_1))
			{
				_0024Zlb._0024UXe(_1);
			}
			m_compBattleBase._0024aFd(BattleType.BattleType_PreviewLevel, _1, _1);
			_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.PreviewLevelBattleVictory, _1, _1));
			m_compBattleBase._0024nfd();
		}
	}
}
