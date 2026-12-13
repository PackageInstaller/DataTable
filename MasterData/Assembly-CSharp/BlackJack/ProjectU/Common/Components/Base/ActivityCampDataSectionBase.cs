using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ActivityCampDataSectionBase : DataSection
{
	public Dictionary<int, int> m_timelineId2PlayTimes = new Dictionary<int, int>();

	public Dictionary<int, ActivityOperationInCampInfo> m_operationInCampInfos = new Dictionary<int, ActivityOperationInCampInfo>();

	public Dictionary<int, List<ActivityDialogueShowTypeEnum>> m_charInCamp2ShowTypes = new Dictionary<int, List<ActivityDialogueShowTypeEnum>>();

	public Dictionary<int, ActivityCampUnitInfo> m_campInfos = new Dictionary<int, ActivityCampUnitInfo>();

	public List<int> m_rewardReceivedCollection = new List<int>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_ActivityCamp;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_campInfos.Clear();
		m_timelineId2PlayTimes.Clear();
		m_charInCamp2ShowTypes.Clear();
		m_operationInCampInfos.Clear();
		m_rewardReceivedCollection.Clear();
	}

	protected void _0024xuc()
	{
		foreach (KeyValuePair<int, ActivityOperationInCampInfo> operationInCampInfo in m_operationInCampInfos)
		{
			int charInCampId = operationInCampInfo.Value.CharInCampId;
			if (!m_charInCamp2ShowTypes.ContainsKey(charInCampId))
			{
				m_charInCamp2ShowTypes.set_Item(charInCampId, new List<ActivityDialogueShowTypeEnum>());
			}
			ConfigDataActivityOperationInCamp configDataActivityOperationInCamp = ConfigDataLoader.Instance.GetConfigDataActivityOperationInCamp(operationInCampInfo.Key);
			if (configDataActivityOperationInCamp == null)
			{
				DebugUtility._0024rdb("ActivityCampDataSectionBase::InitCharInCamp2ShowTypes ActivityOperationInCamp not found, id={0}", operationInCampInfo.Key);
			}
			else
			{
				m_charInCamp2ShowTypes.get_Item(charInCampId).Add(configDataActivityOperationInCamp.ShowType);
			}
		}
	}
}
