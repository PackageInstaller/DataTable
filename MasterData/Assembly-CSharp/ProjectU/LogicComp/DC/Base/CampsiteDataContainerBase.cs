using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace ProjectU.LogicComp.DC.Base;

public class CampsiteDataContainerBase : ICampsiteDataContainerBase
{
	protected CampsiteDataSectionBase m_dsBase;

	public void Init(CampsiteDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	public int GetPlayerLevel()
	{
		return m_dsBase.m_playerLevel;
	}

	public void SetPlayerLevel(int p1)
	{
		if (p1 != m_dsBase.m_playerLevel)
		{
			m_dsBase.m_playerLevel = p1;
			m_dsBase._0024wHd();
		}
	}

	public int GetLastPlayerLevelRank()
	{
		return m_dsBase.m_lastPlayerLevelRank;
	}

	public void SetLastPlayerLevelRank(int p1)
	{
		m_dsBase.m_lastPlayerLevelRank = p1;
		m_dsBase._0024wHd();
	}

	public int GetPlayerExp()
	{
		return m_dsBase.m_playerExp;
	}

	public void SetPlayerExp(int p1)
	{
		if (m_dsBase.m_playerExp != p1)
		{
			m_dsBase.m_playerExp = p1;
			m_dsBase._0024wHd();
		}
	}

	public void CompleteCampsiteOperation(int p1, int p2, sbyte p3)
	{
		bool flag = false;
		m_dsBase._0024Yvc(p2, p3);
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(p2);
		if (!m_dsBase.m_charInCampId2ShowGroupIds.ContainsKey(p1))
		{
			m_dsBase.m_charInCampId2ShowGroupIds.set_Item(p1, new List<byte>());
		}
		if (configDataOperationInCamp.ShowTypeGroupInfo != null)
		{
			byte item = (byte)configDataOperationInCamp.ShowTypeGroupInfo.ID;
			if (!m_dsBase.m_charInCampId2ShowGroupIds.get_Item(p1).Contains(item))
			{
				m_dsBase.m_charInCampId2ShowGroupIds.get_Item(p1).Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			m_dsBase._0024wHd();
		}
	}

	public IEnumerable<byte> GetShowTypeGroupIds(int p1)
	{
		if (m_dsBase.m_charInCampId2ShowGroupIds.ContainsKey(p1))
		{
			return m_dsBase.m_charInCampId2ShowGroupIds.get_Item(p1);
		}
		return EnumerableEmptyRefs.EmptyBytes;
	}

	public List<int> GetRewardReceivedCampGroup()
	{
		return m_dsBase.m_rewardReceivedCampGroup;
	}

	public void AddRewardReceivedCampGroup(int p1)
	{
		if (!m_dsBase.m_rewardReceivedCampGroup.Contains(p1))
		{
			m_dsBase.m_rewardReceivedCampGroup.Add(p1);
			m_dsBase._0024wHd();
		}
	}

	public void ClearRewardReceivedCampGroup()
	{
		m_dsBase.m_rewardReceivedCampGroup.Clear();
		m_dsBase._0024wHd();
	}

	public int GetSelectedCampId()
	{
		return m_dsBase.m_selectedCampId;
	}

	public void SetSelectedCampId(int p1)
	{
		if (m_dsBase.m_selectedCampId != p1)
		{
			m_dsBase.m_selectedCampId = p1;
			m_dsBase._0024wHd();
		}
	}

	public void PlayStage(int p1)
	{
		if (!m_dsBase.m_stageId2PlayedTimes.ContainsKey(p1))
		{
			m_dsBase.m_stageId2PlayedTimes.set_Item(p1, 1);
		}
		else
		{
			Dictionary<int, int> stageId2PlayedTimes = m_dsBase.m_stageId2PlayedTimes;
			int value = stageId2PlayedTimes.get_Item(p1) + 1;
			stageId2PlayedTimes.set_Item(p1, value);
		}
		m_dsBase._0024wHd();
	}

	public int GetStagePlayedTimes(int p1)
	{
		if (m_dsBase.m_stageId2PlayedTimes.ContainsKey(p1))
		{
			return m_dsBase.m_stageId2PlayedTimes.get_Item(p1);
		}
		return 0;
	}

	public bool IsOperateInCampCompleted(int p1)
	{
		return m_dsBase.m_operateInCamp.IsBitSet(p1);
	}

	public void RemoveCompletedOperation(int p1, int p2)
	{
		if (m_dsBase.m_charInCampId2ShowGroupIds.ContainsKey(p1))
		{
			m_dsBase.m_charInCampId2ShowGroupIds.Remove(p1);
		}
		m_dsBase._0024zvc(p2);
		m_dsBase._0024wHd();
	}

	public void ClearCampsiteDialogIds()
	{
		m_dsBase.m_operateInCampId2Index.Clear();
		m_dsBase.m_operateInCamp.Clear();
		m_dsBase._0024wHd();
	}

	public void AddUnlockCampId(int p1)
	{
		m_dsBase.m_unlockCampIds.Add(p1);
		m_dsBase._0024wHd();
	}

	public List<int> GetUnlockCampIds()
	{
		return m_dsBase.m_unlockCampIds;
	}

	public int GetCurrentMusicId()
	{
		return m_dsBase.m_currentMusicId;
	}

	public void SetCurrentMusicId(int p1)
	{
		m_dsBase.m_currentMusicId = p1;
		m_dsBase._0024wHd();
	}
}
