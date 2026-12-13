using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class UnrealSeaDataSectionBase : DataSection
{
	public HashSet<int> m_completedDialogSectionIds = new HashSet<int>();

	public HashSet<int> m_completedTreasureBoxSectionIds = new HashSet<int>();

	public HashSet<int> m_completedLevelIds = new HashSet<int>();

	public HashSet<int> m_receivedRewardIds = new HashSet<int>();

	public Dictionary<int, bool> m_completedNewsIds = new Dictionary<int, bool>();

	public HashSet<int> m_completedActionIds = new HashSet<int>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_UnrealSea;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_completedDialogSectionIds.Clear();
		m_completedTreasureBoxSectionIds.Clear();
		m_completedLevelIds.Clear();
		m_receivedRewardIds.Clear();
		m_completedNewsIds.Clear();
		m_completedActionIds.Clear();
	}
}
