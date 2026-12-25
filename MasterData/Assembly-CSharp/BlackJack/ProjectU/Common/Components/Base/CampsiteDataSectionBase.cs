using System.Collections.Generic;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CampsiteDataSectionBase : DataSection
{
	public int m_playerLevel = 1;

	public int m_lastPlayerLevelRank;

	public int m_playerExp;

	public Dictionary<int, sbyte> m_operateInCampId2Index = new Dictionary<int, sbyte>();

	public BitArray m_operateInCamp = new BitArray();

	public Dictionary<int, List<byte>> m_charInCampId2ShowGroupIds = new Dictionary<int, List<byte>>();

	public Dictionary<int, int> m_stageId2PlayedTimes = new Dictionary<int, int>();

	public List<int> m_rewardReceivedCampGroup = new List<int>();

	public int m_selectedCampId;

	public List<int> m_unlockCampIds = new List<int>();

	public int m_currentMusicId;

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_Campsite;
	}

	public void _0024Yvc(int p1, sbyte p2 = -1)
	{
		if (p2 > -1)
		{
			m_operateInCampId2Index.set_Item(p1, p2);
		}
		m_operateInCamp.SetABit(p1);
		_0024wHd();
	}

	public void _0024zvc(int p1)
	{
		if (m_operateInCampId2Index.ContainsKey(p1))
		{
			m_operateInCampId2Index.Remove(p1);
		}
		m_operateInCamp.CleanABit(p1);
		_0024wHd();
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		m_rewardReceivedCampGroup.Clear();
		m_operateInCamp.Bits.Clear();
		m_stageId2PlayedTimes.Clear();
		m_operateInCampId2Index.Clear();
		m_charInCampId2ShowGroupIds.Clear();
	}
}
