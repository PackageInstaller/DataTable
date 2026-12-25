using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class BattleResultYunShanReview : BattleResultLocal
{
	protected int m_eventId;

	protected override int sectionId => m_eventId;

	protected override void OnInit()
	{
		m_eventId = GameStaticVar.gamePlayer._0024KKd(1);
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
		return GameStaticVar.gamePlayer._0024FGD(areaInfo.EntryId, m_eventId);
	}

	protected override NetWorkTransactionTask CreateFinishNetTask()
	{
		return null;
	}

	protected override bool SendStartBattleNetTask()
	{
		return false;
	}

	protected override void CollectBattleEndStepParam()
	{
		m_battleEndStepParamMap.Add("eventId", m_eventId);
	}
}
