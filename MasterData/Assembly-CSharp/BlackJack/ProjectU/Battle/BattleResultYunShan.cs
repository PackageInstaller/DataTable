using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public class BattleResultYunShan : BattleResultLocal
{
	protected int m_eventId;

	protected override int sectionId => m_eventId;

	protected override void OnInit()
	{
		m_eventId = GameStaticVar.gamePlayer._0024IJd(1);
	}

	protected override bool IsLevelCompleted()
	{
		ConfigDataYunShanEventInfo configDataYunShanEventInfo = ConfigDataLoader.Instance.GetConfigDataYunShanEventInfo(m_eventId);
		if (configDataYunShanEventInfo == null)
		{
			return true;
		}
		ConfigDataYunShanAreaInfo areaInfo = configDataYunShanEventInfo.GetAreaInfo();
		if (areaInfo == null)
		{
			return true;
		}
		return GameStaticVar.gamePlayer._0024DFD(areaInfo.EntryId, m_eventId);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return new YunShanEventBattleFinishNetTask(m_eventId, m_record);
	}

	protected override bool SendStartBattleNetTask()
	{
		YunShanEventStartBattleNetTask yunShanEventStartBattleNetTask = new YunShanEventStartBattleNetTask(m_eventId);
		yunShanEventStartBattleNetTask.EventOnStop += OnNetTaskEnd;
		yunShanEventStartBattleNetTask.Start();
		return true;
	}

	protected void OnNetTaskEnd(Task _1)
	{
		YunShanEventStartBattleNetTask yunShanEventStartBattleNetTask = _1 as YunShanEventStartBattleNetTask;
		HandleRestartBattleNetTask(yunShanEventStartBattleNetTask.IsNetworkError, yunShanEventStartBattleNetTask.Result);
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("eventId", m_eventId);
	}
}
