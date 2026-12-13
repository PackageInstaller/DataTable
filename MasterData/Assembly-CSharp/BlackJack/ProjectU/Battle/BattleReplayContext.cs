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

	public void CopyFrom(BattleReplayContext _1)
	{
		battleType = _1.battleType;
		battleRecord = _1.battleRecord._0024ehd();
		battleSceneId = _1.battleSceneId;
		isAutoBattle = _1.isAutoBattle;
		needRestart = _1.needRestart;
		arenaReport = _1.arenaReport;
		skipDialog = _1.skipDialog;
		skipPreCutScene = _1.skipPreCutScene;
		skipPostCutScene = _1.skipPostCutScene;
		arenaBattleId = _1.arenaBattleId;
		isReplayReport = _1.isReplayReport;
		isAutoReplay = _1.isAutoReplay;
		actionOnBattleEndCustom = _1.actionOnBattleEndCustom;
		isArena = _1.isArena;
		peakArenaReport = _1.peakArenaReport;
		souShenPVPReport = _1.souShenPVPReport;
		commonReport = _1.commonReport;
		reportSource = _1.reportSource;
		pvpLobbyReport = _1.pvpLobbyReport;
		customParam = _1.customParam;
		customParamDict = _1.customParamDict;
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
