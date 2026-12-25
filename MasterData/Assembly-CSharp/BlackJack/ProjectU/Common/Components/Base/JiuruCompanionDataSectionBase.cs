using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class JiuruCompanionDataSectionBase : DataSection
{
	public int m_lastDifficultyLevel = int.MaxValue;

	public HashSet<int> m_finishedGrades = new HashSet<int>();

	public Dictionary<int, JiuruCompanionEnterInfo> m_usedEnterInfos = new Dictionary<int, JiuruCompanionEnterInfo>();

	public HashSet<int> m_rewardedDifficulties = new HashSet<int>();

	public Dictionary<int, JiuruCompanionEnterInfo> m_passedEnterInfos = new Dictionary<int, JiuruCompanionEnterInfo>();

	public override void ClearInitedData()
	{
		m_finishedGrades.Clear();
		m_usedEnterInfos.Clear();
		m_rewardedDifficulties.Clear();
		m_passedEnterInfos.Clear();
	}

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_JiuruCompanion;
	}

	public void _0024Uwc()
	{
		m_lastDifficultyLevel = int.MaxValue;
		m_finishedGrades.Clear();
		m_usedEnterInfos.Clear();
		_0024wHd();
	}

	public void _0024vwc()
	{
		m_lastDifficultyLevel = int.MaxValue;
		m_finishedGrades.Clear();
		m_usedEnterInfos.Clear();
		m_rewardedDifficulties.Clear();
		m_passedEnterInfos.Clear();
		_0024wHd();
	}
}
