using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Protocol;

namespace ProjectU.LogicComp.DS.Client;

public class CampsiteDataSection : CampsiteDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object _1)
	{
		ClearInitedData();
		CampDataSectionNtf campDataSectionNtf = _1 as CampDataSectionNtf;
		_0024kcb((ushort)campDataSectionNtf.Version);
		m_playerExp = campDataSectionNtf.PlayerExp;
		m_playerLevel = campDataSectionNtf.PlayerLevel;
		m_rewardReceivedCampGroup.AddRange(campDataSectionNtf.RewardReceivedCampGroup);
		m_operateInCamp.Bits.AddRange(campDataSectionNtf.OperateInCampBits);
		m_selectedCampId = campDataSectionNtf.SelectedCampId;
		m_unlockCampIds.AddRange(campDataSectionNtf.UnlockCampIds);
		m_currentMusicId = campDataSectionNtf.CurrentMusicId;
		foreach (ProDictionary stageId2PlayedTime in campDataSectionNtf.StageId2PlayedTimes)
		{
			m_stageId2PlayedTimes.set_Item(stageId2PlayedTime.Key, stageId2PlayedTime.Value);
		}
		foreach (ProDictionary item in campDataSectionNtf.OperateInCampId2Index)
		{
			m_operateInCampId2Index.set_Item(item.Key, (sbyte)item.Value);
		}
		for (int i = 0; i < campDataSectionNtf.CharInCampGroup.Count; i++)
		{
			for (byte b = 0; b < 8; b++)
			{
				if (((1 << (int)b) & campDataSectionNtf.CharInCampGroup.get_Item(i)) != 0)
				{
					if (!m_charInCampId2ShowGroupIds.ContainsKey(i))
					{
						m_charInCampId2ShowGroupIds.set_Item(i, new List<byte>());
					}
					m_charInCampId2ShowGroupIds.get_Item(i).Add(b);
				}
			}
		}
	}
}
