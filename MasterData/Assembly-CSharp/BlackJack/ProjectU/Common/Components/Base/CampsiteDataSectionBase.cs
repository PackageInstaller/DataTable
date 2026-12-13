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

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_Campsite;
	}

	public void _0024Iqc(int _1, sbyte _1 = -1)
	{
		if (_1 > -1)
		{
			m_operateInCampId2Index.set_Item(_1, _1);
		}
		m_operateInCamp.SetABit(_1);
		_0024scd();
	}

	public void _0024jqc(int _1)
	{
		if (m_operateInCampId2Index.ContainsKey(_1))
		{
			m_operateInCampId2Index.Remove(_1);
		}
		m_operateInCamp.CleanABit(_1);
		_0024scd();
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
