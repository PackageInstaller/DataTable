using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class MountainDataSectionBase : DataSection
{
	public int m_mountainId;

	public int m_curNodeIndex;

	public int m_curNodeSelectIndex = -1;

	public int m_curDialogNodeSelectIndex = -1;

	public bool m_curBattleIsAngry;

	public int m_curBattleUseArtifact = -1;

	public List<int> m_curShopBoughtIndexes = new List<int>();

	public List<int> m_deathCharIds = new List<int>();

	public List<BagItem> m_gotRewards = new List<BagItem>();

	public Dictionary<int, int> m_charId2Buff = new Dictionary<int, int>();

	public int m_charDeathTimes;

	public int m_manualBattleTimes;

	public int m_killEnemyCount;

	public HashSet<int> m_gotArtifactIds = new HashSet<int>();

	public int m_shopBuyTimes;

	public DateTime m_nextRefreshTime;

	public Dictionary<int, int> m_mountainId2CompletedMaxNodeIndex = new Dictionary<int, int>();

	public int m_sweepLevel;

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_Mountaion;
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_curShopBoughtIndexes.Clear();
		m_deathCharIds.Clear();
		m_gotRewards.Clear();
		m_charId2Buff.Clear();
		m_gotArtifactIds.Clear();
		m_mountainId2CompletedMaxNodeIndex.Clear();
	}
}
