#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BattlePVELiteModePanelController : BattleBasePanelController
{
	private MonoBattlePVELiteModePanelController monoData;

	private HudState _hudState = HudState.GameResultHideUI | HudState.PlotHideUI | HudState.TimelineHideUI;

	private int currentKillCount;

	private int battleMaxCount;

	private int currentRound;

	private int battleMaxRound;

	private long currentLevelMissionId;

	private float currentBattleStartTime;

	private float totalUseTime;

	private uint timerId;

	private MonsterKillingRaceModeComponent monsterKillingRaceModeComponent;

	private bool isInit;

	private MonsterKillStageEnum currentStage;

	private BattlePvpTeamHeadItem _teamHeadItem;

	protected override void OnOpen()
	{
		base.OnOpen();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
		monoData.imgProgressBgS.fillAmount = 0f;
		UIUtils.SetActive(monoData.goAllTime, flag: false);
		UIUtils.SetActive(monoData.txtAdd.gameObject, flag: false);
		UIUtils.SetActive(monoData.txtNum.gameObject, flag: false);
		Signals.Get<PVEMonsterKillRaceEnterBattleSignal>().AddListener(OnEnterBattle);
		Signals.Get<PVEMonsterKillRaceEnterRestSignal>().AddListener(OnEnterRest);
		_teamHeadItem.InitPlayerData();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		int gameMapId = (int)DSConnectionBlackBoard.GameMapId;
		LevelPVEMonsterKill levelPVEMonsterKill = PbConfigManager.GetTables().TbLevelPVEMonsterKill.Get(gameMapId);
		if (levelPVEMonsterKill == null)
		{
			return;
		}
		monsterKillingRaceModeComponent = world.GetSingletonComponent<MonsterKillingRaceModeComponent>(createNew: false);
		currentRound = monsterKillingRaceModeComponent.CurrentRound;
		currentStage = monsterKillingRaceModeComponent.CurrentStage;
		monoData.listProgressItem.IdleAll();
		for (int i = 0; i < levelPVEMonsterKill.MissionId.Count; i++)
		{
			monoData.listProgressItem.AddListItem().GetComponent<BattlePVELiteProgressItem>().SetState(i - monsterKillingRaceModeComponent.CurrentRound + 1);
		}
		monoData.listProgressItem.GetComponent<StaticLayoutGroup>().RefreshLayout();
		currentBattleStartTime = monsterKillingRaceModeComponent.NextBattleStageTime;
		isInit = true;
		if (currentStage == MonsterKillStageEnum.Battle)
		{
			OnEnterBattle(monsterKillingRaceModeComponent.CurrentRound, monsterKillingRaceModeComponent.CurrentMissionId, monsterKillingRaceModeComponent.NextBattleStageTime, monsterKillingRaceModeComponent.CurrentFinishTime);
		}
		else if (currentStage == MonsterKillStageEnum.Rest)
		{
			if (!Mathf.Approximately(monsterKillingRaceModeComponent.CurrentFinishTime, -1f))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("BattleWarmUpTimePanelController", new BattleWarmUpTimeParameterData(monsterKillingRaceModeComponent.CurrentFinishTime, levelPVEMonsterKill.RestStageInterval));
			}
			List<float> battleTime = monsterKillingRaceModeComponent.BattleTime;
			OnEnterRest(battleTime.get_Item(battleTime.Count - 1), monsterKillingRaceModeComponent.CalcTotalUseBattleTime(), monsterKillingRaceModeComponent.CurrentFinishTime, 0f);
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		isInit = false;
		currentKillCount = 0;
		battleMaxCount = 0;
		currentRound = 0;
		battleMaxRound = 0;
		currentLevelMissionId = 0L;
		currentBattleStartTime = 0f;
		totalUseTime = 0f;
		if (timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerId);
			timerId = 0u;
		}
		Signals.Get<PVEMonsterKillRaceEnterBattleSignal>().RemoveListener(OnEnterBattle);
		Signals.Get<PVEMonsterKillRaceEnterRestSignal>().RemoveListener(OnEnterRest);
		_teamHeadItem.Release();
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
	}

	protected override void OnBattleUpdate()
	{
		if (!isInit)
		{
			return;
		}
		base.OnBattleUpdate();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		_teamHeadItem.UpdateTeam();
		if (currentStage != MonsterKillStageEnum.Battle)
		{
			return;
		}
		LevelMissionComponent singletonComponent = world.GetSingletonComponent<LevelMissionComponent>(createNew: false);
		if (singletonComponent != null)
		{
			LevelMissionData levelMissionDataByMissionId = singletonComponent.GetLevelMissionDataByMissionId(currentLevelMissionId);
			if (levelMissionDataByMissionId == null)
			{
				currentKillCount = 0;
			}
			else
			{
				currentKillCount = levelMissionDataByMissionId.GetAllCurNum();
			}
			monoData.imgProgressBgS.fillAmount = (float)currentKillCount / (float)battleMaxCount;
			monoData.txtNum.SetText($"{currentKillCount}/{battleMaxCount}");
		}
		monoData.txtTime.text = Util.SecondsToMMSS(world.CommandFrameTime - currentBattleStartTime);
	}

	private void OnEnterBattle(int currentRoundIndex, long levelMissionId, float battleStartTime, float finishTime)
	{
		currentRound = currentRoundIndex;
		List<GameObject> childList = monoData.listProgressItem.GetChildList();
		for (int i = 0; i < childList.Count; i++)
		{
			childList.get_Item(i).GetComponent<BattlePVELiteProgressItem>().SetState(i - currentRound + 1);
		}
		UIUtils.SetActive(monoData.goAllTime, flag: true);
		UIUtils.SetActive(monoData.txtNum.gameObject, flag: true);
		if (timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerId);
			RestDelayTime();
		}
		currentBattleStartTime = battleStartTime;
		currentLevelMissionId = levelMissionId;
		LevelMission levelMission = PbConfigManager.GetTables().TbLevelMission.Get(currentLevelMissionId);
		if (levelMission == null)
		{
			Log.Error($"[BattlePVELiteModePanelController] levelMissionId:{currentLevelMissionId} TbLevelMission is Null");
			return;
		}
		if (levelMission.SuccessCondition.Count == 0)
		{
			Log.Error($"[BattlePVELiteModePanelController] levelMissionId:{currentLevelMissionId} TbLevelMission SuccessCondition is Null");
			return;
		}
		long num = levelMission.SuccessCondition.get_Item(0).get_Item(0);
		LevelMissionConditionParams levelMissionConditionParams = PbConfigManager.GetTables().TbLevelMissionConditionParams.Get(num);
		if (levelMissionConditionParams == null)
		{
			Log.Error($"[BattlePVELiteModePanelController] levelMissionId:{currentLevelMissionId} successConditionId:{num} TbLevelMissionConditionParams is Null");
			return;
		}
		if (levelMissionConditionParams.InitParamB.Count == 0)
		{
			Log.Error($"[BattlePVELiteModePanelController] levelMissionId:{currentLevelMissionId} successConditionId:{num} TbLevelMissionConditionParams InitParamB is Null");
			return;
		}
		battleMaxCount = levelMissionConditionParams.InitParamB.get_Item(0);
		currentStage = MonsterKillStageEnum.Battle;
	}

	private void OnEnterRest(float currentUseTime, float totalTime, float finishTime, float _)
	{
		monoData.imgProgressBgS.fillAmount = 0f;
		currentStage = MonsterKillStageEnum.Rest;
		monoData.txtTime.SetText(Util.SecondsToMMSS(totalTime - currentUseTime));
		UIUtils.SetActive(monoData.goAllTime, flag: true);
		UIUtils.SetActive(monoData.txtAdd.gameObject, flag: true);
		UIUtils.SetActive(monoData.txtNum.gameObject, flag: false);
		monoData.txtAdd.SetText("+" + Util.SecondsToMMSS(currentUseTime));
		totalUseTime = totalTime;
		if (timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(timerId);
		}
		timerId = MonoSingleton<TimerManager>.Instance.AddTimer(RestDelayTime, 3f);
	}

	private void RestDelayTime()
	{
		UIUtils.SetActive(monoData.txtAdd.gameObject, flag: false);
		monoData.txtTime.SetText(Util.SecondsToMMSS(totalUseTime));
		timerId = 0u;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBattlePVELiteModePanelController>();
			_teamHeadItem = monoData.BattlePvpTeamHeadItem.GetComponent<BattlePvpTeamHeadItem>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
