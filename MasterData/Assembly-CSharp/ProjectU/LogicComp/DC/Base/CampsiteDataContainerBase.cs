using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace ProjectU.LogicComp.DC.Base;

public class CampsiteDataContainerBase : ICampsiteDataContainerBase
{
	protected CampsiteDataSectionBase m_dsBase;

	public void Init(CampsiteDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	public int GetPlayerLevel()
	{
		return m_dsBase.m_playerLevel;
	}

	public void SetPlayerLevel(int _1)
	{
		if (_1 != m_dsBase.m_playerLevel)
		{
			m_dsBase.m_playerLevel = _1;
			m_dsBase._0024scd();
		}
	}

	public int GetLastPlayerLevelRank()
	{
		return m_dsBase.m_lastPlayerLevelRank;
	}

	public void SetLastPlayerLevelRank(int _1)
	{
		m_dsBase.m_lastPlayerLevelRank = _1;
		m_dsBase._0024scd();
	}

	public int GetPlayerExp()
	{
		return m_dsBase.m_playerExp;
	}

	public void SetPlayerExp(int _1)
	{
		if (m_dsBase.m_playerExp != _1)
		{
			m_dsBase.m_playerExp = _1;
			m_dsBase._0024scd();
		}
	}

	public void CompleteCampsiteOperation(int _1, int _1, sbyte _1)
	{
		bool flag = false;
		m_dsBase._0024Iqc(_1, _1);
		ConfigDataOperationInCamp configDataOperationInCamp = ConfigDataLoader.Instance.GetConfigDataOperationInCamp(_1);
		if (!m_dsBase.m_charInCampId2ShowGroupIds.ContainsKey(_1))
		{
			m_dsBase.m_charInCampId2ShowGroupIds.set_Item(_1, new List<byte>());
		}
		if (configDataOperationInCamp.ShowTypeGroupInfo != null)
		{
			byte item = (byte)configDataOperationInCamp.ShowTypeGroupInfo.ID;
			if (!m_dsBase.m_charInCampId2ShowGroupIds.get_Item(_1).Contains(item))
			{
				m_dsBase.m_charInCampId2ShowGroupIds.get_Item(_1).Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			m_dsBase._0024scd();
		}
	}

	public IEnumerable<byte> GetShowTypeGroupIds(int _1)
	{
		if (m_dsBase.m_charInCampId2ShowGroupIds.ContainsKey(_1))
		{
			return m_dsBase.m_charInCampId2ShowGroupIds.get_Item(_1);
		}
		return EnumerableEmptyRefs.EmptyBytes;
	}

	public List<int> GetRewardReceivedCampGroup()
	{
		return m_dsBase.m_rewardReceivedCampGroup;
	}

	public void AddRewardReceivedCampGroup(int _1)
	{
		if (!m_dsBase.m_rewardReceivedCampGroup.Contains(_1))
		{
			m_dsBase.m_rewardReceivedCampGroup.Add(_1);
			m_dsBase._0024scd();
		}
	}

	public void ClearRewardReceivedCampGroup()
	{
		m_dsBase.m_rewardReceivedCampGroup.Clear();
		m_dsBase._0024scd();
	}

	public int GetSelectedCampId()
	{
		return m_dsBase.m_selectedCampId;
	}

	public void SetSelectedCampId(int _1)
	{
		if (m_dsBase.m_selectedCampId != _1)
		{
			m_dsBase.m_selectedCampId = _1;
			m_dsBase._0024scd();
		}
	}

	public void PlayStage(int _1)
	{
		if (!m_dsBase.m_stageId2PlayedTimes.ContainsKey(_1))
		{
			m_dsBase.m_stageId2PlayedTimes.set_Item(_1, 1);
		}
		else
		{
			Dictionary<int, int> stageId2PlayedTimes = m_dsBase.m_stageId2PlayedTimes;
			int value = stageId2PlayedTimes.get_Item(_1) + 1;
			stageId2PlayedTimes.set_Item(_1, value);
		}
		m_dsBase._0024scd();
	}

	public int GetStagePlayedTimes(int _1)
	{
		if (m_dsBase.m_stageId2PlayedTimes.ContainsKey(_1))
		{
			return m_dsBase.m_stageId2PlayedTimes.get_Item(_1);
		}
		return 0;
	}

	public bool IsOperateInCampCompleted(int _1)
	{
		return m_dsBase.m_operateInCamp.IsBitSet(_1);
	}

	public void RemoveCompletedOperation(int _1, int _1)
	{
		if (m_dsBase.m_charInCampId2ShowGroupIds.ContainsKey(_1))
		{
			m_dsBase.m_charInCampId2ShowGroupIds.Remove(_1);
		}
		m_dsBase._0024jqc(_1);
		m_dsBase._0024scd();
	}

	public void ClearCampsiteDialogIds()
	{
		m_dsBase.m_operateInCampId2Index.Clear();
		m_dsBase.m_operateInCamp.Clear();
		m_dsBase._0024scd();
	}

	public void AddUnlockCampId(int _1)
	{
		m_dsBase.m_unlockCampIds.Add(_1);
		m_dsBase._0024scd();
	}

	public List<int> GetUnlockCampIds()
	{
		return m_dsBase.m_unlockCampIds;
	}

	public int GetCurrentMusicId()
	{
		return m_dsBase.m_currentMusicId;
	}

	public void SetCurrentMusicId(int _1)
	{
		m_dsBase.m_currentMusicId = _1;
		m_dsBase._0024scd();
	}
}
