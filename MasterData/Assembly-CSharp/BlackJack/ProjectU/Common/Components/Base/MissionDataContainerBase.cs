using System;
using System.Collections.Generic;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class MissionDataContainerBase : IMissionDataContainerBase
{
	protected MissionDataSectionBase m_dsBase;

	public virtual void _0024hDE(MissionDataSectionBase p1)
	{
		m_dsBase = p1;
	}

	protected ProcessingMissionInfo _0024wTc(int p1)
	{
		return m_dsBase.m_processingMissions.Find((ProcessingMissionInfo processingMissionInfo) => processingMissionInfo.m_id == p1);
	}

	public void _0024LdE(ProcessingMissionInfo p1)
	{
		m_dsBase.m_processingMissions.Add(p1);
		m_dsBase._0024wHd();
	}

	public bool _0024mdE(int p1)
	{
		ProcessingMissionInfo processingMissionInfo = _0024wTc(p1);
		if (processingMissionInfo != null)
		{
			m_dsBase.m_processingMissions.Remove(processingMissionInfo);
			m_dsBase._0024wHd();
			return true;
		}
		return false;
	}

	public IEnumerable<ProcessingMissionInfo> _0024MdE()
	{
		return m_dsBase.m_processingMissions;
	}

	public void _0024ndE(int p1)
	{
		ProcessingMissionInfo processingMissionInfo = _0024wTc(p1);
		if (processingMissionInfo != null)
		{
			processingMissionInfo.m_completedWaitConfirm = true;
			m_dsBase._0024wHd();
		}
	}

	public void _0024NdE(int p1, int p2)
	{
		ProcessingMissionInfo processingMissionInfo = _0024wTc(p1);
		if (processingMissionInfo != null && p2 != processingMissionInfo.m_progress)
		{
			processingMissionInfo.m_progress = p2;
			m_dsBase._0024wHd();
		}
	}

	public void _0024odE(int p1)
	{
		if (m_dsBase.m_completedMissions.Add(p1))
		{
			m_dsBase._0024wHd();
		}
	}

	public bool _0024OdE(int p1)
	{
		if (m_dsBase.m_completedMissions.Remove(p1))
		{
			m_dsBase._0024wHd();
			return true;
		}
		return false;
	}

	public bool _0024pdE(int p1)
	{
		return m_dsBase.m_completedMissions.Contains(p1);
	}

	public IEnumerable<int> _0024PdE()
	{
		return m_dsBase.m_completedMissions;
	}

	public Func<int> _0024qdE()
	{
		return () => Interlocked.Increment(ref m_dsBase.m_instanceIdSeed);
	}

	public NoviceMissionInfo _0024WTc(int p1)
	{
		return m_dsBase.m_noviceInfo.Find((NoviceMissionInfo noviceMissionInfo) => noviceMissionInfo.m_groupId == p1);
	}

	public void _0024QdE(int p1, int p2)
	{
		NoviceMissionInfo noviceMissionInfo = _0024WTc(p1);
		if (noviceMissionInfo == null)
		{
			ConfigDataNoviceMissionRewardInfo configDataNoviceMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceMissionRewardInfo(p1);
			if (configDataNoviceMissionRewardInfo == null)
			{
				return;
			}
			noviceMissionInfo = new NoviceMissionInfo
			{
				m_groupId = p1,
				m_noviceScore = 0
			};
			for (int i = 0; i < configDataNoviceMissionRewardInfo.NovicePoints.Count && i < configDataNoviceMissionRewardInfo.DropReward.Count; i++)
			{
				noviceMissionInfo.m_rewardStatus.Add(i, value: false);
			}
			m_dsBase.m_noviceInfo.Add(noviceMissionInfo);
		}
		noviceMissionInfo.m_noviceScore += p2;
		m_dsBase._0024wHd();
	}

	public int _0024rdE(int p1)
	{
		return _0024WTc(p1)?.m_noviceScore ?? 0;
	}

	public bool _0024RdE(int p1, int p2)
	{
		_0024WTc(p1).m_rewardStatus.TryGetValue(p2, out var value);
		return value;
	}

	public void _0024sdE(int p1, int p2)
	{
		NoviceMissionInfo noviceMissionInfo = _0024WTc(p1);
		if (noviceMissionInfo.m_rewardStatus.TryGetValue(p2, out var _))
		{
			noviceMissionInfo.m_rewardStatus.set_Item(p2, true);
			m_dsBase._0024wHd();
		}
	}

	public bool _0024SdE(int p1, int p2)
	{
		return _0024WTc(p1)?.m_extraRewards.Contains(p2) ?? false;
	}

	public void _0024tdE(int p1, int p2)
	{
		NoviceMissionInfo noviceMissionInfo = _0024WTc(p1);
		if (noviceMissionInfo != null && noviceMissionInfo.m_extraRewards.Add(p2))
		{
			m_dsBase._0024wHd();
		}
	}

	public void _0024TdE(int p1)
	{
		m_dsBase.m_achievementCompletedCount += p1;
		m_dsBase._0024wHd();
	}

	public int _0024udE()
	{
		return m_dsBase.m_achievementCompletedCount;
	}

	public void _0024UdE(int p1)
	{
		if (m_dsBase.m_playerLevelForLvReward != p1)
		{
			m_dsBase.m_playerLevelForLvReward = p1;
			m_dsBase._0024wHd();
		}
	}

	public int _0024vdE()
	{
		return m_dsBase.m_playerLevelForLvReward;
	}

	public DateTime _0024VdE()
	{
		return m_dsBase.m_battlePassWeeklyMissionNextRefreshTime;
	}

	public void _0024wdE(DateTime p1)
	{
		m_dsBase.m_battlePassWeeklyMissionNextRefreshTime = p1;
		m_dsBase._0024wHd();
	}

	public DateTime _0024WdE()
	{
		return m_dsBase.m_weeklyMissionNextRefreshTime;
	}

	public void _0024xdE(DateTime p1)
	{
		m_dsBase.m_weeklyMissionNextRefreshTime = p1;
		m_dsBase._0024wHd();
	}

	public DateTime _0024XdE()
	{
		return m_dsBase.m_sbSectWeeklyMissionNextRefreshTime;
	}

	public void _0024ydE(DateTime p1)
	{
		m_dsBase.m_sbSectWeeklyMissionNextRefreshTime = p1;
		m_dsBase._0024wHd();
	}

	public NoviceLevelMissionStatus _0024YdE()
	{
		return m_dsBase.m_noviceLevelMission.Status;
	}

	public void _0024zdE(NoviceLevelMissionStatus p1)
	{
		m_dsBase.m_noviceLevelMission.Status = p1;
		m_dsBase._0024wHd();
	}

	public DateTime _0024ZdE()
	{
		return m_dsBase.m_noviceLevelMission.OpenTime;
	}

	public void _0024aDE(DateTime p1)
	{
		m_dsBase.m_noviceLevelMission.OpenTime = p1;
		m_dsBase._0024wHd();
	}

	public int _0024ADE()
	{
		return m_dsBase.m_noviceLevelMission.Score;
	}

	public void _0024bDE(int p1)
	{
		m_dsBase.m_noviceLevelMission.Score += p1;
		m_dsBase._0024wHd();
	}

	public bool _0024BDE()
	{
		return m_dsBase.m_noviceLevelMission.IsCharged;
	}

	public void _0024cDE()
	{
		m_dsBase.m_noviceLevelMission.IsCharged = true;
		m_dsBase._0024wHd();
	}

	public bool _0024CDE(int p1, bool p2)
	{
		return (p2 ? m_dsBase.m_noviceLevelMission.FreeRewards : m_dsBase.m_noviceLevelMission.ChargeRewards).Contains(p1);
	}

	public void _0024dDE(int p1, bool p2)
	{
		(p2 ? m_dsBase.m_noviceLevelMission.FreeRewards : m_dsBase.m_noviceLevelMission.ChargeRewards).Add(p1);
		m_dsBase._0024wHd();
	}

	public int _0024DDE()
	{
		return m_dsBase.m_dailyMissionScore;
	}

	public void _0024eDE(int p1)
	{
		m_dsBase.m_dailyMissionScore += p1;
		m_dsBase._0024wHd();
	}

	public void _0024EDE(int p1)
	{
		m_dsBase.m_dailyMissionScore = p1;
		m_dsBase._0024wHd();
	}

	public bool _0024fDE(int p1)
	{
		return m_dsBase.m_dailyMissionScoreRewards.Contains(p1);
	}

	public void _0024FDE(int p1)
	{
		if (m_dsBase.m_dailyMissionScoreRewards.Add(p1))
		{
			m_dsBase._0024wHd();
		}
	}

	public void _0024gDE()
	{
		m_dsBase.m_dailyMissionScoreRewards.Clear();
		m_dsBase._0024wHd();
	}

	public void _0024GDE(int p1, DateTime p2)
	{
		ProcessingMissionInfo processingMissionInfo = _0024wTc(p1);
		if (processingMissionInfo != null)
		{
			processingMissionInfo.m_rewardLockTime = p2;
			m_dsBase._0024wHd();
		}
	}
}
