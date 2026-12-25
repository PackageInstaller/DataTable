using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using UnityEngine;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.UI;

public class TianLuNaCaiGameUITask : UITask
{
	private static readonly int s_bombId = 4;

	private static readonly int s_levelThresholdPerLevelUp = 10;

	private static readonly int s_levelThresholdPerRound = 20;

	private static readonly double s_cheatThreshold = 2.0;

	private TianLuNaCaiGameContext m_gameContext;

	private IGamePlayer m_gamePlayer = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer;

	private GameState m_gameState;

	private List<BagItem> m_rewardList;

	private TianLuNaCaiGameUIController m_controller;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TianLuNaCaiGameUILayer",
			m_layerResPath = ConstDefine.m_tianLuNaCaiGameUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TianLuNaCaiGameUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TianLuNaCaiGameUIController"),
			m_ctrlName = "TianLuNaCaiGameUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private void Tick()
	{
		if (m_gameContext != null)
		{
			m_gameContext.m_gameCostUnitySeconds += Time.deltaTime;
		}
		switch (m_gameState)
		{
		case GameState.Running:
			CatchInputToCollect();
			m_controller.Tick(m_gameContext.m_frameCount);
			TickCountDown();
			break;
		case GameState.TimeOut:
			EndGame();
			break;
		default:
			Debug.LogError("TianLuNaCaiGameLogic : m_gameState is None.");
			break;
		case GameState.Pause:
		case GameState.ReadyToStart:
		case GameState.GameEnd:
			break;
		}
	}

	public void LoadInitData()
	{
		m_gameContext = TianLuNaCaiGameContext.InitGameContext();
		ILBSpringFestivalMakeMoneyOperationalActivityBase iLBSpringFestivalMakeMoneyOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney) as ILBSpringFestivalMakeMoneyOperationalActivityBase;
		m_gameContext.m_playerEnterGameLevel = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024dKe();
		m_gameContext.m_curPlayerLevel.Value = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024dKe();
		m_gameContext.m_curPlayerExp.Value = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024DKe();
		ResetScore();
		UpdatePlayerAttack();
		m_controller.SetPlayerLevelText(m_gameContext.m_playerEnterGameLevel);
		m_gameContext.m_randomNumGenerator = new RandomFix64();
		m_gameContext.m_randomNumGenerator.SetSeed(new Fix64(m_gameContext.m_playerEnterGameLevel));
		TianLuNaCaiGameContext.m_rule = TianLuNaCaiConfigDataLoaderAdapter.GetGenerateEnemyRuleByPlayerLevel(m_gameContext.m_playerEnterGameLevel);
	}

	private void StartGame()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_TianLuNaCai");
		m_corutineHelper.StartCorutine(StartGameCoroutine);
	}

	private void EndGame()
	{
		m_gameState = GameState.GameEnd;
		m_controller.ClearEnemy();
		m_gameContext.m_gameEndTimeStamp = GameStaticVar.gamePlayer._0024PUd();
		double totalSeconds = (m_gameContext.m_gameEndTimeStamp - m_gameContext.m_gameStartTimeStamp).TotalSeconds;
		Debug.LogErrorFormat("real time passed: {0}, unity time passed : {1}", totalSeconds, m_gameContext.m_gameCostUnitySeconds);
		if (m_gameContext.m_curPlayerLevel.Value - m_gameContext.m_playerEnterGameLevel >= s_levelThresholdPerRound)
		{
			Debug.LogError("You have cheated in this mini game with level.");
			ForceCloseGame();
		}
		if (totalSeconds >= (double)m_gameContext.m_gameCostUnitySeconds + s_cheatThreshold || totalSeconds <= (double)m_gameContext.m_gameCostUnitySeconds - s_cheatThreshold)
		{
			Debug.LogError("You have cheated in this mini game with game speed.");
			ForceCloseGame();
		}
		else
		{
			OnGameComplete();
		}
	}

	private void CatchInputToCollect()
	{
		bool flag = Input.touchCount > 0;
		bool mouseButtonDown = Input.GetMouseButtonDown(0);
		Vector2 p;
		if (flag)
		{
			Touch touch = Input.GetTouch(0);
			if (touch.phase != TouchPhase.Began)
			{
				return;
			}
			p = touch.position;
		}
		else
		{
			if (!mouseButtonDown)
			{
				return;
			}
			p = Input.mousePosition;
		}
		m_controller.TryCollectMoneyByTouchPos(p, m_gameContext.m_curPlayerAttack.Value);
	}

	private void TickCountDown()
	{
		m_gameContext.m_frameCount++;
		int num = (int)m_gameContext.m_countDownSeconds.Value;
		m_gameContext.m_countDownSeconds.Value -= Time.deltaTime;
		if (m_gameContext.m_countDownSeconds.Value <= 0f)
		{
			m_gameState = GameState.TimeOut;
			return;
		}
		int num2 = (int)m_gameContext.m_countDownSeconds.Value;
		if (num - num2 == 1)
		{
			m_gameContext.m_costTimeSeconds.Value++;
			TickPerSecond(num2, m_gameContext.m_costTimeSeconds.Value);
		}
	}

	private void TickPerSecond(int p1, int p2)
	{
		TickGenerateDropItem();
		m_controller.RefreshCDTimeUI(p1);
	}

	private void TickGenerateDropItem()
	{
		int value = m_gameContext.m_costTimeSeconds.Value;
		int p;
		if (value <= 5)
		{
			p = TianLuNaCaiGameContext.m_rule.StageOneTotalHP;
		}
		else
		{
			p = ((value > 20) ? TianLuNaCaiGameContext.m_rule.StageThreeTotalHp : TianLuNaCaiGameContext.m_rule.StageTwoTotalHp);
		}
		m_corutineHelper.StartCorutine(GenerateCoinCoroutine(p));
	}

	private void UpdatePlayerAttack()
	{
		m_gameContext.m_curPlayerAttack.Value = TianLuNaCaiConfigDataLoaderAdapter.GetLevelInfoById(m_gameContext.m_curPlayerLevel.Value).Attack;
	}

	private void ResetScore()
	{
		m_gameContext.m_curScore.Value = 0;
		m_controller.SetPlayerScore(0);
		PlayUIProcess(m_controller.CreateScoreIncreasedProcess());
	}

	private void AddScore(int p1, int p2)
	{
		RecordStatistics(m_gameContext.m_dropStatistics, p1, p2);
		m_gameContext.m_curScore.Value = Mathf.Max(0, m_gameContext.m_curScore.Value + p2);
		m_controller.SetPlayerScore(m_gameContext.m_curScore.Value);
		PlayCollectedSoundAndUIEffect(p1);
	}

	private void PlayCollectedSoundAndUIEffect(int p1)
	{
		if (p1 != s_bombId)
		{
			m_controller.PlayGetCoinUIAnimation();
		}
		AudioPlayUtility.PlaySoundIndependently(ConfigDataLoader.Instance.GetConfigDataTianLuNaCaiDropInfo(p1).SoundEffect);
		PlayUIProcess(m_controller.CreateScoreIncreasedProcess());
	}

	private void RecordStatistics(Dictionary<int, int> p1, int p2, int p3)
	{
		if (p2 == s_bombId && m_gameContext.m_curScore.Value >= 0 && m_gameContext.m_curScore.Value < -p3)
		{
			m_gameContext.m_lossScore.Value += -p3 - m_gameContext.m_curScore.Value;
		}
		if (p1.ContainsKey(p2))
		{
			p1.get_Item(p2)++;
		}
		else
		{
			p1.set_Item(p2, 1);
		}
	}

	private IEnumerator StartGameCoroutine()
	{
		yield return PlayUIProcessCoroutine(m_controller.CreateBattleProcess());
		m_gameState = GameState.Running;
		m_gameContext.m_gameStartTimeStamp = GameStaticVar.gamePlayer._0024PUd();
		m_gameContext.m_gameCostUnitySeconds = 0f;
		m_gameContext.m_dropStatistics.Clear();
		m_gameContext.m_lossScore.Value = 0;
		m_gameContext.m_curScore.Value = 0;
		m_controller.RefreshCDTimeUI((int)m_gameContext.m_countDownSeconds.Value);
	}

	private IEnumerator GenerateCoinCoroutine(int p1)
	{
		int curHpSum = 0;
		while (true)
		{
			ConfigDataTianLuNaCaiDropInfo randomDropItemInfo = GetRandomDropItemInfo();
			int randomStartPosIndex = GetRandomStartPosIndex();
			curHpSum += randomDropItemInfo.Hp;
			if (curHpSum <= p1)
			{
				Debug.LogError($"enemyId : {randomDropItemInfo.ID}, curHp: {curHpSum}");
				m_controller.SpawnDropItem(randomStartPosIndex, randomDropItemInfo);
				yield return TianLuNaCaiGameContext.m_intervalForSpawnCoin;
				continue;
			}
			break;
		}
	}

	private void EndGameResultViewCoroutine()
	{
		int p = (GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney) as ILBSpringFestivalMakeMoneyOperationalActivityBase)._0024EKe();
		Debug.Log("tianlunacai game best score: " + p);
		m_controller.UpdateGameResultUI(m_gameContext.m_curScore, p, m_gameContext.m_playerEnterGameLevel, m_gameContext.m_curPlayerLevel);
		PlayUIProcess(m_controller.CreateGameOverProcess());
	}

	private ConfigDataTianLuNaCaiDropInfo GetRandomDropItemInfo()
	{
		return TianLuNaCaiConfigDataLoaderAdapter.GetDropInfoDataById(m_gameContext.m_randomNumGenerator.GetRandomNumber(TianLuNaCaiGameContext.m_dropType) + 1);
	}

	private int GetRandomStartPosIndex()
	{
		return m_gameContext.m_randomNumGenerator.GetRandomNumber(TianLuNaCaiGameContext.m_dropStartPos);
	}

	public void OnDropItemCollected(int p1)
	{
		ConfigDataTianLuNaCaiDropInfo dropInfoDataById = TianLuNaCaiConfigDataLoaderAdapter.GetDropInfoDataById(p1);
		AddScore(p1, dropInfoDataById.Score);
		GainExp(dropInfoDataById.CollectedValue);
	}

	private void GainExp(int p1)
	{
		if (m_gameContext.m_curPlayerLevel.Value < TianLuNaCaiGameContext.m_maxLevel)
		{
			int value = m_gameContext.m_curPlayerLevel.Value;
			m_gamePlayer._0024lBe(m_gameContext.m_curPlayerLevel.Value, m_gameContext.m_curPlayerExp.Value, p1, out var p2, out var p3);
			m_gameContext.m_curPlayerExp.Value = p3;
			if (p2 > m_gameContext.m_curPlayerLevel.Value)
			{
				m_gameContext.m_curPlayerLevel.Value = p2;
				UpdatePlayerLevelAndAttack(value, m_gameContext.m_curPlayerLevel.Value);
			}
		}
	}

	private void UpdatePlayerLevelAndAttack(int p1, int p2)
	{
		UpdatePlayerAttack();
		m_controller.RefreshPlayerLevel(p2);
		if (p2 - p1 >= s_levelThresholdPerLevelUp)
		{
			Debug.LogError("You have cheated at number of level!");
			ForceCloseGame();
		}
	}

	private void PrintCoinStatisticInfo(Dictionary<int, int> p1)
	{
		foreach (KeyValuePair<int, int> item in p1)
		{
			Debug.Log("TianLuNaCaiGameLogic:: coinId: " + item.Key + " count: " + item.Value);
		}
	}

	public TianLuNaCaiGameUITask(string p1)
		: base(typeof(TianLuNaCaiGameUITask).Name)
	{
	}

	public static TianLuNaCaiGameUITask StartUITask(UIIntentReturnable p1)
	{
		if (!(UIManager.Instance.StartUITask(p1, p2: true) is TianLuNaCaiGameUITask result))
		{
			Debug.LogError("Start MiniGameShiLiPoGameUITask Error!");
			return null;
		}
		return result;
	}

	protected override void OnTick()
	{
		Tick();
		base.OnTick();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_gameState = GameState.ReadyToStart;
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		m_gameState = GameState.ReadyToStart;
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return m_gameState == GameState.ReadyToStart;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		list.AddRange(new string[4] { "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/nacai_ABS/tongbi/tongbi_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/nacai_ABS/yinyuanbao/yinyuanbao_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/nacai_ABS/jinyuanbao/jinyuanbao_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/nacai_ABS/zhadan/zhadan_Graphic_Prefab.prefab" });
		return list;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_controller = m_uiCtrlArray[0] as TianLuNaCaiGameUIController;
		RegisterListener();
	}

	protected override void UpdateView()
	{
		if (m_gameState == GameState.ReadyToStart)
		{
			LoadInitData();
			PlayPrepareCDTime();
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		UnRegisterListener();
	}

	public void OnGameComplete()
	{
		Debug.Log("drop statistics to send");
		PrintCoinStatisticInfo(m_gameContext.m_dropStatistics);
		ValidateScoreCalculations();
		TianLuNaCaiGameCompleteNetTask tianLuNaCaiGameCompleteNetTask = new TianLuNaCaiGameCompleteNetTask(m_gameContext.m_dropStatistics, m_gameContext.m_lossScore.Value, DateTime.Now.ToFileTime());
		tianLuNaCaiGameCompleteNetTask.EventOnStop += (Task p1) =>
		{
			if (p1 is TianLuNaCaiGameCompleteNetTask { IsNetworkError: false } tianLuNaCaiGameCompleteNetTask2)
			{
				Debug.Log("protocol has been received");
				PrintCoinStatisticInfo(tianLuNaCaiGameCompleteNetTask2.m_dropCollectedStatistics);
				if (tianLuNaCaiGameCompleteNetTask2.Result == 0)
				{
					m_rewardList = tianLuNaCaiGameCompleteNetTask2.m_rewards;
					EndGameResultViewCoroutine();
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(tianLuNaCaiGameCompleteNetTask2.Result);
					CloseGameUI();
					Debug.LogError($"天禄纳财小游戏错误码：{tianLuNaCaiGameCompleteNetTask2.Result.ToString()}");
				}
			}
			else
			{
				Debug.LogError("TianLuNaCaiGame OnGameComplete is null or error !");
			}
		};
		tianLuNaCaiGameCompleteNetTask.Start();
	}

	public void OnNetDisconnect()
	{
		m_gameState = GameState.Pause;
		CloseGameUI();
	}

	private void RegisterListener()
	{
		m_controller.SetButtonClickListener("m_resultConfirmButton", OnConfirmResultBtnClick);
		m_controller.SetButtonClickListener("m_closeGameButton", OnCloseGameButtonClosed);
		m_controller.EventOnDropItemCollected += OnDropItemCollected;
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += OnNetDisconnect;
	}

	private void UnRegisterListener()
	{
		m_controller.EventOnDropItemCollected -= OnDropItemCollected;
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= OnNetDisconnect;
	}

	private void OnConfirmResultBtnClick(UIControllerBase p1)
	{
		ShowRewardUITask.StartUITask(m_rewardList);
		CloseGameUI();
	}

	private void OnCloseGameButtonClosed(UIControllerBase p1)
	{
		m_gameState = GameState.Pause;
		MessageBox.Show(StringTableId.StringTableId_SpringFestivalTip10, () =>
		{
			CloseGameUI();
		}, () =>
		{
			m_gameState = GameState.Running;
		});
	}

	private void ForceCloseGame()
	{
		TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_FalseData));
		CloseGameUI();
	}

	private void CloseGameUI()
	{
		m_gameState = GameState.Pause;
		m_controller.ClearEnemy();
		Pause();
		ReturnPrevUITask();
		Stop();
	}

	private void PlayPrepareCDTime()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_None");
		PlayUIProcess(m_controller.CreateRoundProcess(), p2: true, (UIProcess p1, bool p2) =>
		{
			StartGame();
		});
	}

	private void ValidateScoreCalculations()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> dropStatistic in m_gameContext.m_dropStatistics)
		{
			num += ConfigDataLoader.Instance.GetConfigDataTianLuNaCaiDropInfo(dropStatistic.Key).Score * dropStatistic.Value;
		}
		num += m_gameContext.m_lossScore.Value;
		Debug.Log($"final score : {m_gameContext.m_curScore.Value}, calculated validation score : {num} offset Score : {m_gameContext.m_lossScore.Value}");
	}
}
