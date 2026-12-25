using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultOldRegion : BattleResultLocal
{
	protected int m_sectionId;

	protected override int sectionId => m_sectionId;

	protected override bool IsLevelCompleted()
	{
		return GameStaticVar.gamePlayer._0024Pbe(m_sectionId);
	}

	protected override void OnInit()
	{
		m_sectionId = GameStaticVar.gamePlayer._0024KKd(0);
		m_battleEndStepParamMap.Add("OldRegionId", m_sectionId);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new OldRegionBattleFinishNetTask(m_sectionId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		OldRegionSingleEnterNetTask oldRegionSingleEnterNetTask = new OldRegionSingleEnterNetTask(m_sectionId);
		oldRegionSingleEnterNetTask.EventOnStop += OnNetTaskEnd;
		oldRegionSingleEnterNetTask.Start();
		return true;
	}

	protected override void OnStartResult()
	{
		ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(m_sectionId);
		if (configDataOldRegionLevelInfo != null && configDataOldRegionLevelInfo.m_belongCopyInfo != null)
		{
			m_collection.needShowOldRegionResult = configDataOldRegionLevelInfo.m_belongCopyInfo.CopyType == OldRegionCopyType.OldRegionCopyType_Single;
		}
		base.OnStartResult();
	}

	protected override void CollectBattleEndStepParam()
	{
	}

	protected virtual void OnNetTaskEnd(Task p1)
	{
		OldRegionSingleEnterNetTask oldRegionSingleEnterNetTask = p1 as OldRegionSingleEnterNetTask;
		HandleRestartBattleNetTask(oldRegionSingleEnterNetTask.IsNetworkError, oldRegionSingleEnterNetTask.Result);
	}
}
