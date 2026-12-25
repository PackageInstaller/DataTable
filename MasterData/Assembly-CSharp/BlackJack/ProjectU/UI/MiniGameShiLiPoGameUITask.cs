using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using FixMath.NET;
using UnityEngine;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.UI;

public class MiniGameShiLiPoGameUITask : UITask
{
	private class GameContext
	{
		public int m_bestGameKillNum;

		public EncryptFloat m_cdTimeSeconds;

		public EncryptInt m_costTimeSeconds;

		public EncryptInt m_currentGameKillNum;

		public int m_EnemySpeedBonus;

		public readonly List<int> m_enemyStartIndexList = new List<int> { 1, 2, 3, 4, 5, 6 };

		public ConfigDataXianJianGenerateEnemy m_generateEnemyRule;

		public List<ConfigDataXianJianGenerateBuff> m_generateBuffRules;

		public EncryptInt m_playerAttackBonus;

		public EncryptInt m_playerBaseAttack;

		public EncryptInt m_playerCurrentExp;

		public EncryptInt m_playerCurrentLevel;

		public int m_playerEnterGameLevel;

		public Dictionary<int, int> m_enemyKillDic;

		public List<int> m_randomEnemyInfoIndexList;

		public RandomFix64 m_randomFix64;

		public WaitForSeconds m_waitForSecondsBuffTime = new WaitForSeconds(5f);

		public WaitForSeconds m_waitForSecondsSpawnEnemy = new WaitForSeconds(0.5f);

		public float m_buffALeftSeconds;

		public float m_buffBLeftSeconds;

		public float m_buffDLeftSeconds;

		public readonly int m_maxPlayerLevel = 99;

		public readonly float m_totalCDTimeSeconds = 30f;

		public readonly float m_buffTotalSeconds = 5f;

		public XianJianKilledEffectType m_level2BuffType;

		public int m_costFrame;

		public long m_gameStartRealSeconds;

		public float m_gameCostUnitySecnods;

		public int m_configLevelGroup;

		public int m_generateEnemyGroup;

		public int m_generateBuffGroup;

		public int m_currentActivityId;

		public static GameContext CreateGameContext()
		{
			return new GameContext
			{
				m_costTimeSeconds = 
				{
					Value = 0
				},
				m_playerAttackBonus = 
				{
					Value = 0
				}
			};
		}
	}

	private GameContext m_gameContext;

	private GameState m_gameState;

	private new ProjectUPlayerContext m_playerContext;

	private MiniGameShiLiPoGameGroundUIController m_mainController;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ShiLiPoGameUILayer",
			m_layerResPath = ConstDefine.m_xianJianShiLiPoGameUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ShiLiPoGameUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MiniGameShiLiPoGameGroundUIController"),
			m_ctrlName = "MiniGameShiLiPoGameGroundUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	protected override void OnTick()
	{
		switch (m_gameState)
		{
		case GameState.Running:
			CatchInputToAttack();
			m_mainController.Tick(m_gameContext.m_EnemySpeedBonus, m_gameContext.m_costFrame);
			TickCDTime();
			break;
		case GameState.TimeOut:
			EndGame();
			break;
		}
		CheckSpeedChange();
		base.OnTick();
	}

	private void CheckSpeedChange()
	{
		if (m_gameContext == null)
		{
			return;
		}
		m_gameContext.m_gameCostUnitySecnods += Time.deltaTime;
		if (m_gameState == GameState.Running && !(m_gameContext.m_gameCostUnitySecnods < 5f))
		{
			float num = DateTime.Now.ToFileTime() - m_gameContext.m_gameStartRealSeconds;
			float num2 = m_gameContext.m_gameCostUnitySecnods * 10000000f;
			if ((double)(Math.Abs(num - num2) / num) > 0.3)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_FalseData));
				ForceCloseGame();
			}
			else
			{
				m_gameContext.m_gameCostUnitySecnods = 0f;
				m_gameContext.m_gameStartRealSeconds = DateTime.Now.ToFileTime();
			}
		}
	}

	private void OnEnemyKilled(int p1)
	{
		ConfigDataXianJianGameEnemyInfo configDataXianJianGameEnemyInfo = ConfigDataLoader.Instance.GetConfigDataXianJianGameEnemyInfo(p1);
		XianJianKilledEffectType xianJianKilledEffectType = configDataXianJianGameEnemyInfo.XianJianKilledEffectType;
		int xianJianKilledEffectValue = configDataXianJianGameEnemyInfo.XianJianKilledEffectValue;
		switch (xianJianKilledEffectType)
		{
		case XianJianKilledEffectType.XianJianKilledEffectType_Exp:
			GetExp(xianJianKilledEffectValue);
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_A:
			GetBuff_A(xianJianKilledEffectValue);
			m_mainController.PlayBuffEffectIdle();
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_B:
			GetBuff_B(xianJianKilledEffectValue);
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_C:
			GetBuff_C(xianJianKilledEffectValue);
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_D:
			GetBuff_D(xianJianKilledEffectValue);
			break;
		}
		AddKill(p1, m_gameContext.m_currentGameKillNum.Value + 1);
	}

	private void GetExp(int p1)
	{
		if (m_gameContext.m_playerCurrentLevel.Value != m_gameContext.m_maxPlayerLevel)
		{
			ConfigDataXianJianGameLevelInfo.CalShilipoGameLevel(m_gameContext.m_configLevelGroup, m_gameContext.m_playerCurrentLevel.Value, m_gameContext.m_playerCurrentExp.Value, p1, out var p2, out var p3);
			m_gameContext.m_playerCurrentExp.Value = p3;
			if (p2 > m_gameContext.m_playerCurrentLevel.Value)
			{
				m_gameContext.m_playerCurrentLevel.Value = p2;
				PlayerLevelUp();
			}
		}
	}

	private void GetBuff_A(int p1)
	{
		m_gameContext.m_playerAttackBonus.Value = p1;
		m_gameContext.m_buffALeftSeconds = m_gameContext.m_buffTotalSeconds;
		m_mainController.ShowBuffUI(XianJianKilledEffectType.XianJianKilledEffectType_Buff_A, p1);
	}

	private void GetBuff_B(int p1)
	{
		m_gameContext.m_EnemySpeedBonus = p1;
		m_gameContext.m_buffBLeftSeconds = m_gameContext.m_buffTotalSeconds;
		m_mainController.ShowBuffBEnemySpine();
		m_mainController.ShowBuffUI(XianJianKilledEffectType.XianJianKilledEffectType_Buff_B, p1);
	}

	private void GetBuff_C(int p1)
	{
		m_mainController.AttackAllEnemy(p1);
		m_mainController.ShowBuffCEnemySpine();
		m_mainController.m_redEffectObj.SetActiveSafely(p2: true);
		PlayUIProcess(m_mainController.CreateRedScreenUIProcess());
		m_mainController.ShowBuffUI(XianJianKilledEffectType.XianJianKilledEffectType_Buff_C, p1);
	}

	private void GetBuff_D(int p1)
	{
		m_gameContext.m_cdTimeSeconds.Value += p1;
		m_mainController.ShowBuffUI(XianJianKilledEffectType.XianJianKilledEffectType_Buff_D, p1);
		m_gameContext.m_buffDLeftSeconds += m_gameContext.m_buffTotalSeconds;
		m_mainController.m_addTimeEffectGroup.SetActiveSafely(p2: true);
		m_mainController.m_buffAddTimeText.SetActiveSafely(p2: true);
	}

	private void ResetKill()
	{
		m_gameContext.m_currentGameKillNum.Value = 0;
		m_mainController.SetPlayerKillNum(m_gameContext.m_currentGameKillNum.Value);
		PlayUIProcess(m_mainController.CreateKillNumIncreaseUIProcess());
	}

	private void AddKill(int p1, int p2)
	{
		if (m_gameContext.m_enemyKillDic.ContainsKey(p1))
		{
			m_gameContext.m_enemyKillDic.get_Item(p1)++;
		}
		else
		{
			m_gameContext.m_enemyKillDic.Add(p1, 1);
		}
		m_gameContext.m_currentGameKillNum.Value = p2;
		m_mainController.SetPlayerKillNum(m_gameContext.m_currentGameKillNum.Value);
		PlayUIProcess(m_mainController.CreateKillNumIncreaseUIProcess());
	}

	private void TickGenerateEnemy(int p1)
	{
		int p2;
		if (p1 <= 5)
		{
			p2 = m_gameContext.m_generateEnemyRule.StageOneTotalHP;
		}
		else
		{
			p2 = ((p1 > 20) ? m_gameContext.m_generateEnemyRule.StageThreeTotalHP : m_gameContext.m_generateEnemyRule.StageTwoTotalHP);
		}
		m_corutineHelper.StartCorutine(SpawnEnemyCoroutine(p2));
	}

	private IEnumerator SpawnEnemyCoroutine(int p1)
	{
		int enemyCurrentHp = 0;
		while (enemyCurrentHp < p1)
		{
			ConfigDataXianJianGameEnemyInfo randomEnemyInfo = GetRandomEnemyInfo();
			int randomStartIndex = GetRandomStartIndex();
			enemyCurrentHp += randomEnemyInfo.Hp;
			m_mainController.EnemySpawn(randomStartIndex, randomEnemyInfo, m_gameContext.m_buffBLeftSeconds > 0f);
			yield return m_gameContext.m_waitForSecondsSpawnEnemy;
		}
	}

	private void TickGenerateBuff(int p1)
	{
		foreach (ConfigDataXianJianGenerateBuff generateBuffRule in m_gameContext.m_generateBuffRules)
		{
			if (generateBuffRule.ID != p1)
			{
				continue;
			}
			ConfigDataXianJianGameEnemyInfo randomBuffEnemyInfo = GetRandomBuffEnemyInfo(generateBuffRule);
			if (m_gameContext.m_level2BuffType != XianJianKilledEffectType.XianJianKilledEffectType_Unknow)
			{
				while (randomBuffEnemyInfo.XianJianKilledEffectType == m_gameContext.m_level2BuffType)
				{
					randomBuffEnemyInfo = GetRandomBuffEnemyInfo(generateBuffRule);
				}
			}
			if (p1 > 10)
			{
				m_gameContext.m_level2BuffType = randomBuffEnemyInfo.XianJianKilledEffectType;
			}
			int randomStartIndex = GetRandomStartIndex();
			m_mainController.BuffSpawn(randomStartIndex, randomBuffEnemyInfo);
			break;
		}
	}

	private ConfigDataXianJianGameEnemyInfo GetRandomEnemyInfo()
	{
		int randomNumber = m_gameContext.m_randomFix64.GetRandomNumber(m_gameContext.m_randomEnemyInfoIndexList);
		return ConfigDataLoader.Instance.GetConfigDataXianJianGameEnemyInfo(randomNumber);
	}

	private int GetRandomStartIndex()
	{
		return m_gameContext.m_randomFix64.GetRandomNumber(m_gameContext.m_enemyStartIndexList);
	}

	private ConfigDataXianJianGameEnemyInfo GetRandomBuffEnemyInfo(ConfigDataXianJianGenerateBuff p1)
	{
		int num = 0;
		foreach (XianJianGenerateBuff buffGenerate in p1.BuffGenerateList)
		{
			num += buffGenerate.Weight;
		}
		int num2 = m_gameContext.m_randomFix64.Next(1, num + 1);
		foreach (XianJianGenerateBuff buffGenerate2 in p1.BuffGenerateList)
		{
			if (buffGenerate2.Weight >= num2)
			{
				return ConfigDataLoader.Instance.GetConfigDataXianJianGameEnemyInfo(buffGenerate2.BuffID);
			}
			num2 -= buffGenerate2.Weight;
		}
		return null;
	}

	private void PlayerLevelUp()
	{
		if (m_gameContext.m_playerCurrentLevel.Value < m_gameContext.m_maxPlayerLevel)
		{
			UpdatePlayerBaseAttack();
			Debug.Log($"李逍遥升级为：{m_gameContext.m_playerCurrentLevel.ToString()}");
			m_mainController.PlayerLevelUpView(m_gameContext.m_playerCurrentLevel.Value);
			if (m_gameContext.m_playerCurrentLevel.Value - m_gameContext.m_playerEnterGameLevel > 20)
			{
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024thb(StringTableId.StringTableId_FalseData));
				ForceCloseGame();
			}
		}
	}

	private int GetPlayerFinalAttack()
	{
		return m_gameContext.m_playerBaseAttack.Value * (100 + m_gameContext.m_playerAttackBonus.Value) / 100;
	}

	private void TickCDTime()
	{
		m_gameContext.m_costFrame++;
		int num = (int)m_gameContext.m_cdTimeSeconds.Value;
		m_gameContext.m_cdTimeSeconds.Value -= Time.deltaTime;
		if (m_gameContext.m_cdTimeSeconds.Value <= 0f)
		{
			m_gameState = GameState.TimeOut;
			return;
		}
		int num2 = (int)m_gameContext.m_cdTimeSeconds.Value;
		if (num - num2 == 1)
		{
			m_gameContext.m_costTimeSeconds.Value++;
			TickPerSeconds(m_gameContext.m_costTimeSeconds.Value, num2);
		}
		TickBuff();
	}

	private void TickPerSeconds(int p1, int p2)
	{
		TickGenerateEnemy(p1);
		TickGenerateBuff(p1);
		m_mainController.RefreshCDTimeUI(p2);
	}

	private void TickBuff()
	{
		if (m_gameContext.m_buffALeftSeconds > 0f)
		{
			m_gameContext.m_buffALeftSeconds -= Time.deltaTime;
			if (m_gameContext.m_buffALeftSeconds <= 0f)
			{
				m_gameContext.m_playerAttackBonus.Value = 0;
			}
		}
		if (m_gameContext.m_buffBLeftSeconds > 0f)
		{
			m_gameContext.m_buffBLeftSeconds -= Time.deltaTime;
			if (m_gameContext.m_buffBLeftSeconds <= 0f)
			{
				m_gameContext.m_EnemySpeedBonus = 0;
				m_mainController.HideBuffBEnemySpine();
			}
		}
		if (m_gameContext.m_buffDLeftSeconds > 0f)
		{
			m_gameContext.m_buffDLeftSeconds -= Time.deltaTime;
			if (m_gameContext.m_buffDLeftSeconds <= 0f)
			{
				m_mainController.m_buffAddTimeText.SetActiveSafely(p2: false);
				m_mainController.m_addTimeEffectGroup.SetActiveSafely(p2: false);
			}
		}
	}

	private void StartGame()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_XianJianQiXiaZhuan_ShiLiPo");
		m_corutineHelper.StartCorutine(StartGameCoroutine);
	}

	private IEnumerator StartGameCoroutine()
	{
		yield return PlayUIProcessCoroutine(m_mainController.CreateBattleUIProcess());
		m_gameState = GameState.Running;
		m_gameContext.m_cdTimeSeconds.Value = m_gameContext.m_totalCDTimeSeconds;
		m_gameContext.m_gameStartRealSeconds = DateTime.Now.ToFileTime();
		m_gameContext.m_gameCostUnitySecnods = 0f;
		m_mainController.OnGameStart();
		m_mainController.RefreshCDTimeUI((int)m_gameContext.m_cdTimeSeconds.Value);
	}

	private void LoadGameData()
	{
		m_gameContext = GameContext.CreateGameContext();
		m_gameContext.m_playerCurrentLevel.Value = m_playerContext.GamePlayer._0024cBe();
		m_gameContext.m_playerEnterGameLevel = m_playerContext.GamePlayer._0024cBe();
		m_gameContext.m_playerCurrentExp.Value = m_playerContext.GamePlayer._0024CBe();
		m_gameContext.m_generateEnemyRule = new ConfigDataXianJianGenerateEnemy();
		m_gameContext.m_currentActivityId = m_playerContext.GamePlayer._0024eBe();
		ConfigDataXianJianGameInfo configDataXianJianGameInfo = ConfigDataLoader.Instance.GetConfigDataXianJianGameInfo(m_gameContext.m_currentActivityId);
		m_gameContext.m_configLevelGroup = configDataXianJianGameInfo.LevelGroup;
		m_gameContext.m_generateEnemyGroup = configDataXianJianGameInfo.GenerateEnemyGroup;
		m_gameContext.m_generateBuffGroup = configDataXianJianGameInfo.GenerateBuffGroup;
		m_gameContext.m_randomEnemyInfoIndexList = configDataXianJianGameInfo.EnemyList.ToList();
		Dictionary<int, ConfigDataXianJianGenerateEnemy> generateEnemyRule = MiniGameShiLiPoHelper.GetGenerateEnemyRule(m_gameContext.m_generateEnemyGroup);
		for (int i = m_gameContext.m_playerCurrentLevel.Value; i <= m_gameContext.m_maxPlayerLevel + 5; i++)
		{
			if (generateEnemyRule.ContainsKey(i))
			{
				m_gameContext.m_generateEnemyRule = generateEnemyRule.get_Item(i);
				break;
			}
		}
		m_gameContext.m_generateBuffRules = MiniGameShiLiPoHelper.GetGenerateBuffRulesByActivity(m_gameContext.m_generateBuffGroup);
		UpdatePlayerBaseAttack();
		ResetKill();
		m_mainController.SetPlayerLevelTxt(m_gameContext.m_playerCurrentLevel.Value);
		m_gameContext.m_randomFix64 = new RandomFix64();
		m_gameContext.m_randomFix64.SetSeed(new Fix64(m_gameContext.m_playerCurrentLevel.Value));
		m_gameContext.m_enemyKillDic = new Dictionary<int, int>();
	}

	private void EndGame()
	{
		m_gameState = GameState.GameEnd;
		m_mainController.ClearEnemy();
		OnGameComplete();
	}

	private IEnumerator EndGameResultViewCoroutine()
	{
		int p = m_playerContext.GamePlayer._0024DBe();
		m_mainController.SetGameResultUI(m_gameContext.m_currentGameKillNum.Value, p);
		yield return PlayUIProcessCoroutine(m_mainController.CreateGameOverUIProcess());
		Debug.Log($"本地等级：{m_gameContext.m_playerCurrentLevel.Value.ToString()} 本地经验：{m_gameContext.m_playerCurrentExp.Value.ToString()} 本地击杀数：{m_gameContext.m_currentGameKillNum.Value.ToString()}");
		Debug.Log($"服务器等级：{m_playerContext.GamePlayer._0024cBe().ToString()} 服务器经验：{m_playerContext.GamePlayer._0024CBe().ToString()} 服务器最高击杀数：{m_playerContext.GamePlayer._0024DBe().ToString()}");
	}

	public MiniGameShiLiPoGameUITask(string p1)
		: base(typeof(MiniGameShiLiPoGameUITask).Name)
	{
	}

	public static MiniGameShiLiPoGameUITask StartUITask(UIIntentReturnable p1, Action p2 = null)
	{
		if (!(UIManager.Instance.StartUITask(p1, p2: true, p3: false, p2) is MiniGameShiLiPoGameUITask result))
		{
			Debug.LogError("Start MiniGameShiLiPoGameUITask Error!");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_gameState = GameState.ReadyToStart;
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.ShiLiPo, p3: false);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		m_gameState = GameState.ReadyToStart;
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.ShiLiPo, p3: false);
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.ShiLiPo, p3: true);
		base.OnPause();
	}

	protected override void OnStop()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.ShiLiPo, p3: true);
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return m_gameState == GameState.ReadyToStart;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return new List<string> { "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/denglong2/denglong2_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/denglong1/denglong1_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/denglong4/denglong4_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/denglong3/denglong3_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/jiu/jiu_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/mifeng/mifeng_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/yong/yong_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/maoqiu/maoqiu_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/CriticalHit/CriticalHit_Graphic_Prefab.prefab", "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/shilipo_ABS/iceDebuff/iceDebuff_Graphic_Prefab.prefab" };
	}

	protected override void UpdateView()
	{
		if (m_gameState == GameState.ReadyToStart)
		{
			LoadGameData();
			PlayPrepareCDTime();
		}
	}

	private void AutomationInitUIControllers()
	{
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainController = m_uiCtrlArray[0] as MiniGameShiLiPoGameGroundUIController;
			if ((bool)m_mainController)
			{
				RegisterListener();
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		UnRegisterListener();
	}

	private void RegisterListener()
	{
		m_mainController.SetButtonClickListener("m_resultConfirmButton", OnConfirmGameResultBtnClick);
		m_mainController.SetButtonClickListener("m_closeGameButton", OnCloseGameBtnClick);
		m_mainController.EventOnEnemyKilled += OnEnemyKilled;
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += EventOnDisconnect;
		Singleton<EventManager>.Instance._0024wob(EventID.Reconnect_OnPlayerInfoInitEnd, EventOnReconnect);
	}

	private void UnRegisterListener()
	{
		m_mainController.EventOnEnemyKilled -= OnEnemyKilled;
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= EventOnDisconnect;
		Singleton<EventManager>.Instance._0024Yob(EventID.Reconnect_OnPlayerInfoInitEnd, EventOnReconnect);
	}

	private void OnGameComplete()
	{
		int num = 0;
		foreach (int value in m_gameContext.m_enemyKillDic.Values)
		{
			num += value;
		}
		Debug.LogWarning($"本地这局小游戏击杀数：{num.ToString()}");
		MiniGameShiLiPoGameCompleteNetTask miniGameShiLiPoGameCompleteNetTask = new MiniGameShiLiPoGameCompleteNetTask(m_gameContext.m_enemyKillDic, DateTime.Now.ToFileTime());
		miniGameShiLiPoGameCompleteNetTask.EventOnStop += (Task p1) =>
		{
			if (p1 is MiniGameShiLiPoGameCompleteNetTask { IsNetworkError: false } miniGameShiLiPoGameCompleteNetTask2)
			{
				if (miniGameShiLiPoGameCompleteNetTask2.Result == 0)
				{
					m_corutineHelper.StartCorutine(EndGameResultViewCoroutine);
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(miniGameShiLiPoGameCompleteNetTask2.Result);
					CloseGameUI();
					Debug.LogError($"小游戏错误码：{miniGameShiLiPoGameCompleteNetTask2.Result.ToString()}");
				}
			}
			else
			{
				Debug.LogError("XianJianShiLiPo OnGameComplete is null or error !");
			}
		};
		miniGameShiLiPoGameCompleteNetTask.Start();
	}

	private void EventOnDisconnect()
	{
		m_gameState = GameState.Pause;
		ForceCloseGame();
	}

	private void EventOnReconnect()
	{
	}

	private void OnCloseGameBtnClick(UIControllerBase p1)
	{
		m_gameState = GameState.Pause;
		MessageBox.Show(StringTableId.StringTableId_ConfirmQuitShilipoGame, () =>
		{
			CloseGameUI();
		}, () =>
		{
			m_gameState = GameState.Running;
		});
	}

	private void OnConfirmGameResultBtnClick(UIControllerBase p1)
	{
		CloseGameUI();
	}

	private void UpdatePlayerBaseAttack()
	{
		if (!ConfigDataXianJianGameLevelInfo.GroupLevel2ConfigDic.TryGetValue(ConfigDataXianJianGameLevelInfo.GetKeyOfGroupLevel2ConfigDic(m_gameContext.m_configLevelGroup, m_gameContext.m_playerCurrentLevel.Value), out var value))
		{
			Debug.LogError($"无法找到匹配的十里坡等级配置数据 levelGroup:{m_gameContext.m_configLevelGroup.ToString()} , level:{m_gameContext.m_playerCurrentLevel.Value.ToString()}");
		}
		else
		{
			m_gameContext.m_playerBaseAttack.Value = value.AttackDamage;
		}
	}

	private void Clear()
	{
	}

	private void CloseGameUI()
	{
		m_mainController.ClearEnemy();
		Pause();
		ReturnPrevUITask();
		Stop();
	}

	private void ForceCloseGame()
	{
		m_gameState = GameState.Pause;
		CloseGameUI();
	}

	private void PlayPrepareCDTime()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_None");
		PlayUIProcess(m_mainController.CreateRoundUIProcess(), p2: true, (UIProcess p1, bool p2) =>
		{
			StartGame();
		});
	}

	private void CatchInputToAttack()
	{
		Vector2 p;
		if (Input.touchCount > 0)
		{
			if (Input.GetTouch(0).phase != TouchPhase.Began)
			{
				return;
			}
			p = Input.GetTouch(0).position;
		}
		else
		{
			if (!Input.GetMouseButtonDown(0))
			{
				return;
			}
			p = Input.mousePosition;
		}
		m_mainController.TryAttackEnemyByTouchPos(p, GetPlayerFinalAttack());
	}
}
