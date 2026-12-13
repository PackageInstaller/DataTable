using System;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class AutoPlayRecordTask : Task
{
	private string m_path;

	private bool m_skipPerform;

	public AutoPlayRecordTask(string _1, bool _1)
	{
		m_path = _1;
		m_skipPerform = _1;
	}

	protected override bool OnStart(object _1, Action<bool> _1)
	{
		StartPlayRecord(m_path);
		return base.OnStart(_1, _1);
	}

	private void StartPlayRecord(string _1)
	{
		BattleLocal battleLocal = BattleLocalManager.Instance.LoadFromLocal(_1);
		if (battleLocal == null)
		{
			Stop();
			return;
		}
		BattleReplayContext battleReplayContext = new BattleReplayContext();
		battleReplayContext.skipDialog = true;
		battleReplayContext.skipPreCutScene = true;
		battleReplayContext.skipPostCutScene = true;
		battleReplayContext.battleRecord = battleLocal.m_battleRecord;
		battleReplayContext.battleSceneId = battleLocal.m_battleRecord.m_battleSceneId;
		battleReplayContext.battleType = battleLocal.m_battleType;
		battleReplayContext.isAutoReplay = true;
		battleReplayContext.isReplayReport = !m_skipPerform;
		battleReplayContext.actionOnBattleEndCustom = OnBattleEnd;
		InitPeakArenaReportForOnLinePvp(battleLocal, battleReplayContext);
		Singleton<BattleManager>.Instance.StartBattle(battleReplayContext, m_skipPerform);
	}

	private void InitPeakArenaReportForOnLinePvp(BattleLocal _1, BattleReplayContext _1)
	{
		if (_1.m_battleType == BattleType.BattleType_PeakArena || _1.m_battleType == BattleType.BattleType_FastMatchingArena)
		{
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo = _1.m_battleRecord.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo3) => playerTeamBattleFormationInfo3.m_battleCamp == BattleCamp.Attack);
			PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo2 = _1.m_battleRecord.m_playerFormationList.Find((PlayerTeamBattleFormationInfo playerTeamBattleFormationInfo3) => playerTeamBattleFormationInfo3.m_battleCamp == BattleCamp.Defend);
			PeakArenaBattleReportInfo reportInfo = new PeakArenaBattleReportInfo
			{
				AttackerInfo = new PeakArenaPlayerSimpleInfo
				{
					UserId = playerTeamBattleFormationInfo.m_playerInfo.UserId,
					HeadIcon = playerTeamBattleFormationInfo.m_playerInfo.HeadIcon,
					BattleShowIcon = playerTeamBattleFormationInfo.m_playerInfo.BattleShowIcon,
					Level = playerTeamBattleFormationInfo.m_playerInfo.Level,
					Name = playerTeamBattleFormationInfo.m_playerInfo.Name,
					EquipTitle = playerTeamBattleFormationInfo.m_playerInfo.EquipTitleId
				},
				DefenderInfo = new PeakArenaPlayerSimpleInfo
				{
					UserId = playerTeamBattleFormationInfo2.m_playerInfo.UserId,
					HeadIcon = playerTeamBattleFormationInfo2.m_playerInfo.HeadIcon,
					BattleShowIcon = playerTeamBattleFormationInfo2.m_playerInfo.BattleShowIcon,
					Level = playerTeamBattleFormationInfo2.m_playerInfo.Level,
					Name = playerTeamBattleFormationInfo2.m_playerInfo.Name,
					EquipTitle = playerTeamBattleFormationInfo2.m_playerInfo.EquipTitleId
				}
			};
			PeakArenaBattleReport peakArenaReport = new PeakArenaBattleReport
			{
				ReportInfo = reportInfo,
				BattleRecord = _1.battleRecord
			};
			_1.peakArenaReport = peakArenaReport;
		}
	}

	private void OnBattleEnd(BattleReplayContext _1)
	{
		Stop();
	}
}
