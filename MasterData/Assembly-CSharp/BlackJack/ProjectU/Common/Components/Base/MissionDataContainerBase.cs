using System;
using System.Collections.Generic;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class MissionDataContainerBase : IMissionDataContainerBase
{
	protected MissionDataSectionBase m_dsBase;

	public virtual void _0024iVe(MissionDataSectionBase _1)
	{
		m_dsBase = _1;
	}

	protected ProcessingMissionInfo _0024Hpc(int _1)
	{
		return m_dsBase.m_processingMissions.Find((ProcessingMissionInfo processingMissionInfo) => processingMissionInfo.m_id == _1);
	}

	public void _0024Mve(ProcessingMissionInfo _1)
	{
		m_dsBase.m_processingMissions.Add(_1);
		m_dsBase._0024scd();
	}

	public bool _0024nve(int _1)
	{
		ProcessingMissionInfo processingMissionInfo = _0024Hpc(_1);
		if (processingMissionInfo != null)
		{
			m_dsBase.m_processingMissions.Remove(processingMissionInfo);
			m_dsBase._0024scd();
			return true;
		}
		return false;
	}

	public IEnumerable<ProcessingMissionInfo> _0024Nve()
	{
		return m_dsBase.m_processingMissions;
	}

	public void _0024ove(int _1)
	{
		ProcessingMissionInfo processingMissionInfo = _0024Hpc(_1);
		if (processingMissionInfo != null)
		{
			processingMissionInfo.m_completedWaitConfirm = true;
			m_dsBase._0024scd();
		}
	}

	public void _0024Ove(int _1, int _1)
	{
		ProcessingMissionInfo processingMissionInfo = _0024Hpc(_1);
		if (processingMissionInfo != null && _1 != processingMissionInfo.m_progress)
		{
			processingMissionInfo.m_progress = _1;
			m_dsBase._0024scd();
		}
	}

	public void _0024pve(int _1)
	{
		if (m_dsBase.m_completedMissions.Add(_1))
		{
			m_dsBase._0024scd();
		}
	}

	public bool _0024Pve(int _1)
	{
		if (m_dsBase.m_completedMissions.Remove(_1))
		{
			m_dsBase._0024scd();
			return true;
		}
		return false;
	}

	public bool _0024qve(int _1)
	{
		return m_dsBase.m_completedMissions.Contains(_1);
	}

	public IEnumerable<int> _0024Qve()
	{
		return m_dsBase.m_completedMissions;
	}

	public Func<int> _0024rve()
	{
		return () => Interlocked.Increment(ref m_dsBase.m_instanceIdSeed);
	}

	public NoviceMissionInfo _0024ipc(int _1)
	{
		return m_dsBase.m_noviceInfo.Find((NoviceMissionInfo noviceMissionInfo) => noviceMissionInfo.m_groupId == _1);
	}

	public void _0024Rve(int _1, int _1)
	{
		NoviceMissionInfo noviceMissionInfo = _0024ipc(_1);
		if (noviceMissionInfo == null)
		{
			ConfigDataNoviceMissionRewardInfo configDataNoviceMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionRewardInfo(_1);
			if (configDataNoviceMissionRewardInfo == null)
			{
				return;
			}
			noviceMissionInfo = new NoviceMissionInfo
			{
				m_groupId = _1,
				m_noviceScore = 0
			};
			for (int i = 0; i < configDataNoviceMissionRewardInfo.NovicePoints.Count && i < configDataNoviceMissionRewardInfo.DropReward.Count; i++)
			{
				noviceMissionInfo.m_rewardStatus.Add(i, value: false);
			}
			m_dsBase.m_noviceInfo.Add(noviceMissionInfo);
		}
		noviceMissionInfo.m_noviceScore += _1;
		m_dsBase._0024scd();
	}

	public int _0024sve(int _1)
	{
		return _0024ipc(_1)?.m_noviceScore ?? 0;
	}

	public bool _0024Sve(int _1, int _1)
	{
		_0024ipc(_1).m_rewardStatus.TryGetValue(_1, out var value);
		return value;
	}

	public void _0024tve(int _1, int _1)
	{
		NoviceMissionInfo noviceMissionInfo = _0024ipc(_1);
		if (noviceMissionInfo.m_rewardStatus.TryGetValue(_1, out var _))
		{
			noviceMissionInfo.m_rewardStatus.set_Item(_1, true);
			m_dsBase._0024scd();
		}
	}

	public bool _0024Tve(int _1, int _1)
	{
		return _0024ipc(_1)?.m_extraRewards.Contains(_1) ?? false;
	}

	public void _0024uve(int _1, int _1)
	{
		NoviceMissionInfo noviceMissionInfo = _0024ipc(_1);
		if (noviceMissionInfo != null && noviceMissionInfo.m_extraRewards.Add(_1))
		{
			m_dsBase._0024scd();
		}
	}

	public void _0024Uve(int _1)
	{
		m_dsBase.m_achievementCompletedCount += _1;
		m_dsBase._0024scd();
	}

	public int _0024vve()
	{
		return m_dsBase.m_achievementCompletedCount;
	}

	public void _0024Vve(int _1)
	{
		if (m_dsBase.m_playerLevelForLvReward != _1)
		{
			m_dsBase.m_playerLevelForLvReward = _1;
			m_dsBase._0024scd();
		}
	}

	public int _0024wve()
	{
		return m_dsBase.m_playerLevelForLvReward;
	}

	public DateTime _0024Wve()
	{
		return m_dsBase.m_battlePassWeeklyMissionNextRefreshTime;
	}

	public void _0024xve(DateTime _1)
	{
		m_dsBase.m_battlePassWeeklyMissionNextRefreshTime = _1;
		m_dsBase._0024scd();
	}

	public DateTime _0024Xve()
	{
		return m_dsBase.m_weeklyMissionNextRefreshTime;
	}

	public void _0024yve(DateTime _1)
	{
		m_dsBase.m_weeklyMissionNextRefreshTime = _1;
		m_dsBase._0024scd();
	}

	public DateTime _0024Yve()
	{
		return m_dsBase.m_sbSectWeeklyMissionNextRefreshTime;
	}

	public void _0024zve(DateTime _1)
	{
		m_dsBase.m_sbSectWeeklyMissionNextRefreshTime = _1;
		m_dsBase._0024scd();
	}

	public NoviceLevelMissionStatus _0024Zve()
	{
		return m_dsBase.m_noviceLevelMission.Status;
	}

	public void _0024aVe(NoviceLevelMissionStatus _1)
	{
		m_dsBase.m_noviceLevelMission.Status = _1;
		m_dsBase._0024scd();
	}

	public DateTime _0024AVe()
	{
		return m_dsBase.m_noviceLevelMission.OpenTime;
	}

	public void _0024bVe(DateTime _1)
	{
		m_dsBase.m_noviceLevelMission.OpenTime = _1;
		m_dsBase._0024scd();
	}

	public int _0024BVe()
	{
		return m_dsBase.m_noviceLevelMission.Score;
	}

	public void _0024cVe(int _1)
	{
		m_dsBase.m_noviceLevelMission.Score += _1;
		m_dsBase._0024scd();
	}

	public bool _0024CVe()
	{
		return m_dsBase.m_noviceLevelMission.IsCharged;
	}

	public void _0024dVe()
	{
		m_dsBase.m_noviceLevelMission.IsCharged = true;
		m_dsBase._0024scd();
	}

	public bool _0024DVe(int _1, bool _1)
	{
		return (_1 ? m_dsBase.m_noviceLevelMission.FreeRewards : m_dsBase.m_noviceLevelMission.ChargeRewards).Contains(_1);
	}

	public void _0024eVe(int _1, bool _1)
	{
		(_1 ? m_dsBase.m_noviceLevelMission.FreeRewards : m_dsBase.m_noviceLevelMission.ChargeRewards).Add(_1);
		m_dsBase._0024scd();
	}

	public int _0024EVe()
	{
		return m_dsBase.m_dailyMissionScore;
	}

	public void _0024fVe(int _1)
	{
		m_dsBase.m_dailyMissionScore += _1;
		m_dsBase._0024scd();
	}

	public void _0024FVe(int _1)
	{
		m_dsBase.m_dailyMissionScore = _1;
		m_dsBase._0024scd();
	}

	public bool _0024gVe(int _1)
	{
		return m_dsBase.m_dailyMissionScoreRewards.Contains(_1);
	}

	public void _0024GVe(int _1)
	{
		if (m_dsBase.m_dailyMissionScoreRewards.Add(_1))
		{
			m_dsBase._0024scd();
		}
	}

	public void _0024hVe()
	{
		m_dsBase.m_dailyMissionScoreRewards.Clear();
		m_dsBase._0024scd();
	}

	public void _0024HVe(int _1, DateTime _1)
	{
		ProcessingMissionInfo processingMissionInfo = _0024Hpc(_1);
		if (processingMissionInfo != null)
		{
			processingMissionInfo.m_rewardLockTime = _1;
			m_dsBase._0024scd();
		}
	}
}
