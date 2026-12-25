using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Battle;

public class BattleReplayContext
{
	public BattleType battleType;

	public BattleRecord battleRecord;

	public int battleSceneId;

	public bool isAutoBattle;

	public bool needRestart;

	public bool skipPostCutScene;

	public bool skipPreCutScene;

	public bool skipDialog;

	public ArenaBattleReport arenaReport;

	public int arenaBattleId;

	public bool isReplayReport;

	public bool isAutoReplay;

	public Action<BattleReplayContext> actionOnBattleEndCustom;

	public bool isArena;

	public PeakArenaBattleReport peakArenaReport;

	public BattleReportSharedCommonInfo commonReport;

	public SouShenPVPBattleReport souShenPVPReport;

	public PVPLobbyBattleReport pvpLobbyReport;

	public int reportSource;

	public int customParam;

	public Dictionary<string, object> customParamDict;

	public void CopyFrom(BattleReplayContext p1)
	{
		battleType = p1.battleType;
		battleRecord = p1.battleRecord._0024gid();
		battleSceneId = p1.battleSceneId;
		isAutoBattle = p1.isAutoBattle;
		needRestart = p1.needRestart;
		arenaReport = p1.arenaReport;
		skipDialog = p1.skipDialog;
		skipPreCutScene = p1.skipPreCutScene;
		skipPostCutScene = p1.skipPostCutScene;
		arenaBattleId = p1.arenaBattleId;
		isReplayReport = p1.isReplayReport;
		isAutoReplay = p1.isAutoReplay;
		actionOnBattleEndCustom = p1.actionOnBattleEndCustom;
		isArena = p1.isArena;
		peakArenaReport = p1.peakArenaReport;
		souShenPVPReport = p1.souShenPVPReport;
		commonReport = p1.commonReport;
		reportSource = p1.reportSource;
		pvpLobbyReport = p1.pvpLobbyReport;
		customParam = p1.customParam;
		customParamDict = p1.customParamDict;
	}

	public void Clear()
	{
		battleType = BattleType.BattleType_None;
		battleRecord = null;
		battleSceneId = 0;
		isAutoBattle = false;
		needRestart = false;
		arenaReport = null;
		skipDialog = false;
		skipPreCutScene = false;
		skipPostCutScene = false;
		arenaBattleId = 0;
		isReplayReport = false;
		isAutoReplay = false;
		actionOnBattleEndCustom = null;
		isArena = false;
		peakArenaReport = null;
		souShenPVPReport = null;
		commonReport = null;
		reportSource = 0;
		customParam = 0;
		customParamDict = null;
		pvpLobbyReport = null;
	}
}
