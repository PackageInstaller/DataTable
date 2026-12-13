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

public class UnRealSeaMiniGameUITask : UITask
{
	private class GameContext
	{
		public int m_bestGameKillNum;

		public EncryptFloat m_cdTimeSeconds;

		public EncryptInt m_costTimeSeconds;

		public EncryptInt m_currentGameKillNum;

		public int m_EnemySpeedBonus;

		public readonly List<int> m_enemyStartIndexList = new List<int> { 1, 2, 3, 4 };

		public ConfigDataXianJianGenerateEnemy m_generateEnemyRule;

		public List<ConfigDataXianJianGenerateBuff> m_generateBuffRules;

		public EncryptInt m_playerAttackBonus;

		public EncryptInt m_playerBaseAttack;

		public EncryptInt m_playerCurrentExp;

		public EncryptInt m_playerCurrentLevel;

		public int m_playerEnterGameLevel;

		public Dictionary<int, int> m_enemyKillDic;

		public List<int> m_randomEnemyInfoIndexList;

		public List<int> m_currentCostSecondsCanGenerateEnemyList = new List<int>();

		public RandomFix64 m_randomFix64;

		public WaitForSeconds m_waitForSecondsBuffTime = new WaitForSeconds(5f);

		public WaitForSeconds m_waitForSecondsSpawnEnemy = new WaitForSeconds(0.5f);

		public float m_buffALeftSeconds;

		public float m_buffBLeftSeconds;

		public float m_buffDLeftSeconds;

		public float m_buffFLeftSeconds;

		public readonly int m_maxPlayerLevel = 99;

		public int m_totalCDTimeSeconds;

		public readonly float m_buffTotalSeconds = 5f;

		public XianJianKilledEffectType m_level2BuffType;

		public int m_costFrame;

		public long m_gameStartRealSeconds;

		public float m_gameCostUnitySecnods;

		public int m_configLevelGroup;

		public int m_generateEnemyGroup;

		public int m_generateBuffGroup;

		public int m_currentCrystalHp;

		public int m_totalCrystalHp;

		public int m_attackRadiusBase;

		public int m_attackRadiusBonus;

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

	public enum GameState
	{
		None,
		Running,
		TimeOut,
		Pause,
		Failure,
		ReadyToStart,
		GameEnd
	}

	private GameContext m_gameContext;

	private GameState m_gameState;

	private new ProjectUPlayerContext m_playerContext;

	private UnRealSeaMiniGameGroundUIController m_mainController;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "UnRealSeaMiniGameGroundUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HuanHaiMiChengNewPrefab_ABS/HHMCGameUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnRealSeaMiniGameGroundUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.UnRealSeaMiniGameGroundUIController"),
			m_ctrlName = "UnRealSeaMiniGameGroundUIController"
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
			CheckCrystalHp();
			break;
		case GameState.TimeOut:
			EndGame();
			break;
		case GameState.Failure:
			GameFailure();
			break;
		}
		CheckSpeedChange();
		base.OnTick();
	}

	public void HandleEnemyChangeRoute()
	{
		foreach (UnRealSeaMiniGameEnemyUIController aliveEnemy in m_mainController.m_aliveEnemyList)
		{
			int num = m_gameContext.m_costTimeSeconds.Value - aliveEnemy.m_spawnCostSecondTime;
			int num2 = 0;
			if (aliveEnemy.m_enemyConfig != null && aliveEnemy.m_enemyConfig.FirstChangeRouteSecond > 0)
			{
				num2 = aliveEnemy.m_enemyConfig.FirstChangeRouteSecond;
				if (num >= num2 && num % num2 == 0)
				{
					Vector2 enemyTargetPosByIndex = m_mainController.GetEnemyTargetPosByIndex(aliveEnemy.m_currentRouteIndex);
					int newRandomRouteIndex = GetNewRandomRouteIndex(aliveEnemy.m_currentRouteIndex);
					Vector2 enemyTargetPosByIndex2 = m_mainController.GetEnemyTargetPosByIndex(newRandomRouteIndex);
					float x = Math.Abs(enemyTargetPosByIndex.y - enemyTargetPosByIndex2.y) + aliveEnemy.transform.position.x;
					Vector2 vector = new Vector2(x, enemyTargetPosByIndex2.y);
					aliveEnemy.ChangeRoute(vector, enemyTargetPosByIndex2, newRandomRouteIndex);
				}
			}
		}
	}

	public int GetNewRandomRouteIndex(int _1)
	{
		switch (_1)
		{
		case 1:
			return 2;
		case 2:
		case 3:
			return m_gameContext.m_randomFix64.Next(_1 - 1, _1 + 1);
		case 4:
			return 3;
		default:
			Debug.LogError($"GetNewRandomRouteIndex error");
			return -1;
		}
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
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_FalseData));
				ForceCloseGame();
			}
			else
			{
				m_gameContext.m_gameCostUnitySecnods = 0f;
				m_gameContext.m_gameStartRealSeconds = DateTime.Now.ToFileTime();
			}
		}
	}

	private void OnEnemyKilled(int _1)
	{
		ConfigDataXianJianGameEnemyInfo configDataXianJianGameEnemyInfo = ConfigDataLoader.Instance.GetConfigDataXianJianGameEnemyInfo(_1);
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
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_E:
			GetBuff_E(xianJianKilledEffectValue);
			break;
		case XianJianKilledEffectType.XianJianKilledEffectType_Buff_F:
			GetBuff_F(configDataXianJianGameEnemyInfo.XianJianKilledEffectValueExtra);
			break;
		}
		AddKill(_1, m_gameContext.m_currentGameKillNum.Value + 1);
	}

	private void GetExp(int _1)
	{
		if (m_gameContext.m_playerCurrentLevel.Value != m_gameContext.m_maxPlayerLevel)
		{
			ConfigDataXianJianGameLevelInfo.CalShilipoGameLevel(m_gameContext.m_configLevelGroup, m_gameContext.m_playerCurrentLevel.Value, m_gameContext.m_playerCurrentExp.Value, _1, out var _2, out var _3);
			m_gameContext.m_playerCurrentExp.Value = _3;
			if (_2 > m_gameContext.m_playerCurrentLevel.Value)
			{
				m_gameContext.m_playerCurrentLevel.Value = _2;
				PlayerLevelUp();
			}
		}
	}

	private void GetBuff_A(int _1)
	{
		m_gameContext.m_playerAttackBonus.Value = _1;
		m_gameContext.m_buffALeftSeconds = m_gameContext.m_buffTotalSeconds;
		m_mainController.ShowBuffUI(XianJianKilledEffectType.XianJianKilledEffectType_Buff_A, _1);
	}

	private void GetBuff_B(int _1)
	{
		m_gameContext.m_EnemySpeedBonus = _1;
		m_gameContext.m_buffBLeftSeconds = m_gameContext.m_buffTotalSeconds;
		m_mainController.ShowBuffBEnemySpine();
		m_mainController.ShowBuffUI(XianJianKilledEffectType.XianJianKilledEffectType_Buff_B, _1);
	}

	private void GetBuff_C(int _1)
	{
		m_mainController.AttackAllEnemy(_1);
		m_mainController.ShowBuffCEnemySpine();
		m_mainController.m_redEffectObj.SetActiveSafely(_1: true);
		PlayUIProcess(m_mainController.CreateRedScreenUIProcess());
		m_mainController.ShowBuffUI(XianJianKilledEffectType.XianJianKilledEffectType_Buff_C, _1);
	}

	private void GetBuff_D(int _1)
	{
		m_gameContext.m_cdTimeSeconds.Value += _1;
		m_mainController.ShowBuffUI(XianJianKilledEffectType.XianJianKilledEffectType_Buff_D, _1);
		m_gameContext.m_buffDLeftSeconds += m_gameContext.m_buffTotalSeconds;
		m_mainController.m_addTimeEffectGroup.SetActiveSafely(_1: true);
		m_mainController.m_buffAddTimeText.SetActiveSafely(_1: true);
	}

	private void GetBuff_E(int _1)
	{
		m_mainController.ShowBuffUI(XianJianKilledEffectType.XianJianKilledEffectType_Buff_E, _1);
		CrystalBeHealed(_1);
	}

	private void GetBuff_F(List<int> _1)
	{
		m_mainController.ShowBuffUI(XianJianKilledEffectType.XianJianKilledEffectType_Buff_F, 0);
		int num = _1.get_Item(0);
		int attackRadiusBonus = _1.get_Item(1);
		m_gameContext.m_buffFLeftSeconds = num;
		m_gameContext.m_attackRadiusBonus = attackRadiusBonus;
	}

	private void ResetKill()
	{
		m_gameContext.m_currentGameKillNum.Value = 0;
		m_mainController.SetPlayerKillNum(m_gameContext.m_currentGameKillNum.Value);
		PlayUIProcess(m_mainController.CreateKillNumIncreaseUIProcess());
	}

	private void AddKill(int _1, int _1)
	{
		if (m_gameContext.m_enemyKillDic.ContainsKey(_1))
		{
			m_gameContext.m_enemyKillDic.get_Item(_1)++;
		}
		else
		{
			m_gameContext.m_enemyKillDic.Add(_1, 1);
		}
		m_gameContext.m_currentGameKillNum.Value = _1;
		m_mainController.SetPlayerKillNum(m_gameContext.m_currentGameKillNum.Value);
		PlayUIProcess(m_mainController.CreateKillNumIncreaseUIProcess());
	}

	private void OnEnemyArrive(int _1)
	{
		ConfigDataXianJianGameEnemyInfo configDataXianJianGameEnemyInfo = ConfigDataLoader.Instance.GetConfigDataXianJianGameEnemyInfo(_1);
		if (configDataXianJianGameEnemyInfo != null)
		{
			switch (configDataXianJianGameEnemyInfo.XianJianArriveEffectType)
			{
			case XianJianArriveEffectType.XianJianArriveEffectType_NormalDead:
				OnArriveNormalDead(configDataXianJianGameEnemyInfo);
				break;
			case XianJianArriveEffectType.XianJianArriveEffectType_AttackCrystal:
				OnArriveAttackCrystal(configDataXianJianGameEnemyInfo);
				break;
			}
		}
	}

	private void OnArriveNormalDead(ConfigDataXianJianGameEnemyInfo _1)
	{
	}

	private void OnArriveAttackCrystal(ConfigDataXianJianGameEnemyInfo _1)
	{
		int num = _1.XianJianArriveEffectValue.get_Item(0);
		CrystalBeAttacked(num);
	}

	private void TickGenerateEnemy(int _1)
	{
		int num;
		if (_1 <= 5)
		{
			num = m_gameContext.m_generateEnemyRule.StageOneTotalHP;
		}
		else
		{
			num = ((_1 > 20) ? m_gameContext.m_generateEnemyRule.StageThreeTotalHP : m_gameContext.m_generateEnemyRule.StageTwoTotalHP);
		}
		m_corutineHelper.StartCorutine(SpawnEnemyCoroutine(num, _1));
	}

	private IEnumerator SpawnEnemyCoroutine(int _1, int _1)
	{
		int enemyCurrentHp = 0;
		while (enemyCurrentHp < _1)
		{
			ConfigDataXianJianGameEnemyInfo randomEnemyInfo = GetRandomEnemyInfo(_1);
			int randomStartIndex = GetRandomStartIndex();
			enemyCurrentHp += randomEnemyInfo.Hp;
			m_mainController.EnemySpawn(randomStartIndex, randomEnemyInfo, m_gameContext.m_buffBLeftSeconds > 0f, m_gameContext.m_costTimeSeconds.Value);
			yield return m_gameContext.m_waitForSecondsSpawnEnemy;
		}
	}

	private void TickGenerateBuff(int _1)
	{
		foreach (ConfigDataXianJianGenerateBuff generateBuffRule in m_gameContext.m_generateBuffRules)
		{
			if (generateBuffRule.Second == _1)
			{
				ConfigDataXianJianGameEnemyInfo randomBuffEnemyInfo = GetRandomBuffEnemyInfo(generateBuffRule);
				int randomStartIndex = GetRandomStartIndex();
				m_mainController.BuffSpawn(randomStartIndex, randomBuffEnemyInfo, m_gameContext.m_costTimeSeconds.Value);
				break;
			}
		}
	}

	private ConfigDataXianJianGameEnemyInfo GetRandomEnemyInfo(int _1)
	{
		m_gameContext.m_currentCostSecondsCanGenerateEnemyList.Clear();
		foreach (int randomEnemyInfoIndex in m_gameContext.m_randomEnemyInfoIndexList)
		{
			if (CanGenerateEnemy(randomEnemyInfoIndex, _1))
			{
				m_gameContext.m_currentCostSecondsCanGenerateEnemyList.Add(randomEnemyInfoIndex);
			}
		}
		int randomNumber = m_gameContext.m_randomFix64.GetRandomNumber(m_gameContext.m_currentCostSecondsCanGenerateEnemyList);
		return ConfigDataLoader.Instance.GetConfigDataXianJianGameEnemyInfo(randomNumber);
	}

	private bool CanGenerateEnemy(int _1, int _1)
	{
		foreach (XianJianGenerateEnemy item in m_gameContext.m_generateEnemyRule.SpawnRule)
		{
			if (item.EnemyID == _1)
			{
				return _1 >= item.Second;
			}
		}
		return false;
	}

	private int GetRandomStartIndex()
	{
		return m_gameContext.m_randomFix64.GetRandomNumber(m_gameContext.m_enemyStartIndexList);
	}

	private ConfigDataXianJianGameEnemyInfo GetRandomBuffEnemyInfo(ConfigDataXianJianGenerateBuff _1)
	{
		int num = 0;
		foreach (XianJianGenerateBuff buffGenerate in _1.BuffGenerateList)
		{
			num += buffGenerate.Weight;
		}
		int num2 = m_gameContext.m_randomFix64.Next(1, num + 1);
		foreach (XianJianGenerateBuff buffGenerate2 in _1.BuffGenerateList)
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
				TipWindowUITask.ShowTipWindow(ConfigDataUtils._0024KGb(StringTableId.StringTableId_FalseData));
				ForceCloseGame();
			}
		}
	}

	private int GetPlayerFinalAttack()
	{
		return m_gameContext.m_playerBaseAttack.Value * (100 + m_gameContext.m_playerAttackBonus.Value) / 100;
	}

	private int GetPlayerFinalAttackRadius()
	{
		return m_gameContext.m_attackRadiusBase + m_gameContext.m_attackRadiusBonus;
	}

	private void CrystalBeAttacked(int _1)
	{
		m_gameContext.m_currentCrystalHp = Mathf.Clamp(m_gameContext.m_currentCrystalHp - _1, 0, m_gameContext.m_totalCrystalHp);
		m_mainController.m_buildingHpText.text = m_gameContext.m_currentCrystalHp.ToString();
		m_mainController.m_attackedValueText.text = $"-{_1.ToString()}";
		m_mainController.m_bloodImage.fillAmount = (float)m_gameContext.m_currentCrystalHp * 1f / (float)m_gameContext.m_totalCrystalHp;
		m_mainController.m_buildingBloodUIState.SetToUIStateExtra("LoseBlood");
	}

	private void CrystalBeHealed(int _1)
	{
		m_gameContext.m_currentCrystalHp = Mathf.Clamp(m_gameContext.m_currentCrystalHp + _1, 0, m_gameContext.m_totalCrystalHp);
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

	private void CheckCrystalHp()
	{
		if (m_gameContext.m_currentCrystalHp <= 0)
		{
			Debug.Log("CheckCrystalHp m_currentCrystalHp<=0");
			m_gameState = GameState.Failure;
		}
	}

	private void TickPerSeconds(int _1, int _1)
	{
		HandleEnemyChangeRoute();
		TickGenerateEnemy(_1);
		TickGenerateBuff(_1);
		m_mainController.RefreshCDTimeUI(_1);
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
				m_mainController.m_buffAddTimeText.SetActiveSafely(_1: false);
				m_mainController.m_addTimeEffectGroup.SetActiveSafely(_1: false);
			}
		}
		if (m_gameContext.m_buffFLeftSeconds > 0f)
		{
			m_gameContext.m_buffFLeftSeconds -= Time.deltaTime;
			if (m_gameContext.m_buffFLeftSeconds <= 0f)
			{
				m_gameContext.m_attackRadiusBonus = 0;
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
		m_mainController.RefreshCDTimeUI(m_gameContext.m_totalCDTimeSeconds);
		yield return PlayUIProcessCoroutine(m_mainController.CreateBattleUIProcess());
		m_gameState = GameState.Running;
		m_gameContext.m_cdTimeSeconds.Value = m_gameContext.m_totalCDTimeSeconds;
		m_gameContext.m_gameStartRealSeconds = DateTime.Now.ToFileTime();
		m_gameContext.m_gameCostUnitySecnods = 0f;
		m_mainController.OnGameStart(m_gameContext.m_currentCrystalHp);
	}

	private void LoadGameData()
	{
		m_gameContext = GameContext.CreateGameContext();
		m_gameContext.m_playerCurrentLevel.Value = m_playerContext.GamePlayer._0024IvD();
		m_gameContext.m_playerEnterGameLevel = m_playerContext.GamePlayer._0024IvD();
		m_gameContext.m_playerCurrentExp.Value = m_playerContext.GamePlayer._0024jvD();
		m_gameContext.m_attackRadiusBase = ConfigDataLoader.Instance.GetConfigDataConfigableConst(324).Value;
		m_gameContext.m_attackRadiusBonus = 0;
		m_gameContext.m_currentActivityId = m_playerContext.GamePlayer._0024KvD();
		ConfigDataXianJianGameInfo configDataXianJianGameInfo = ConfigDataLoader.Instance.GetConfigDataXianJianGameInfo(m_gameContext.m_currentActivityId);
		m_gameContext.m_totalCDTimeSeconds = configDataXianJianGameInfo.TotalGameSeconds;
		m_gameContext.m_totalCrystalHp = configDataXianJianGameInfo.CrystalTotalHP;
		m_gameContext.m_currentCrystalHp = configDataXianJianGameInfo.CrystalTotalHP;
		m_gameContext.m_configLevelGroup = configDataXianJianGameInfo.LevelGroup;
		m_gameContext.m_generateEnemyGroup = configDataXianJianGameInfo.GenerateEnemyGroup;
		m_gameContext.m_generateBuffGroup = configDataXianJianGameInfo.GenerateBuffGroup;
		m_gameContext.m_generateEnemyRule = GetGenerateEnemyRule(m_gameContext.m_generateEnemyGroup, m_gameContext.m_playerCurrentLevel.Value);
		m_gameContext.m_randomEnemyInfoIndexList = configDataXianJianGameInfo.EnemyList.ToList();
		m_gameContext.m_generateBuffRules = MiniGameShiLiPoHelper.GetGenerateBuffRulesByActivity(m_gameContext.m_generateBuffGroup);
		UpdatePlayerBaseAttack();
		ResetKill();
		m_mainController.SetPlayerLevelTxt(m_gameContext.m_playerCurrentLevel.Value);
		m_gameContext.m_randomFix64 = new RandomFix64();
		m_gameContext.m_randomFix64.SetSeed(new Fix64(m_gameContext.m_playerCurrentLevel.Value));
		m_gameContext.m_enemyKillDic = new Dictionary<int, int>();
	}

	private ConfigDataXianJianGenerateEnemy GetGenerateEnemyRule(int _1, int _1)
	{
		Dictionary<int, ConfigDataXianJianGenerateEnemy> allConfigDataXianJianGenerateEnemy = ConfigDataLoader.Instance.GetAllConfigDataXianJianGenerateEnemy();
		List<ConfigDataXianJianGenerateEnemy> list = new List<ConfigDataXianJianGenerateEnemy>();
		foreach (ConfigDataXianJianGenerateEnemy value in allConfigDataXianJianGenerateEnemy.Values)
		{
			if (value.Group == _1)
			{
				list.Add(value);
			}
		}
		list.Sort((ConfigDataXianJianGenerateEnemy configDataXianJianGenerateEnemy, ConfigDataXianJianGenerateEnemy configDataXianJianGenerateEnemy2) => Mathf.Clamp(configDataXianJianGenerateEnemy.Level - configDataXianJianGenerateEnemy2.Level, -1, 1));
		for (int num = 0; num < list.Count; num++)
		{
			if (list.get_Item(num).Level >= _1)
			{
				return list.get_Item(num);
			}
		}
		return null;
	}

	private void EndGame()
	{
		m_gameState = GameState.GameEnd;
		m_mainController.ClearEnemy();
		OnGameComplete();
	}

	private void GameFailure()
	{
		m_gameState = GameState.GameEnd;
		EndGame();
	}

	private IEnumerator EndGameResultViewCoroutine()
	{
		int num = m_playerContext.GamePlayer._0024kvD();
		m_mainController.SetGameResultUI(m_gameContext.m_currentGameKillNum.Value, num, m_gameContext.m_currentCrystalHp, m_gameContext.m_totalCrystalHp, m_gameContext.m_playerEnterGameLevel, m_gameContext.m_playerCurrentLevel.Value);
		yield return PlayUIProcessCoroutine(m_mainController.CreateGameOverUIProcess());
		Debug.Log($"本地等级：{m_gameContext.m_playerCurrentLevel.Value.ToString()} 本地经验：{m_gameContext.m_playerCurrentExp.Value.ToString()} 本地击杀数：{m_gameContext.m_currentGameKillNum.Value.ToString()}");
		Debug.Log($"服务器等级：{m_playerContext.GamePlayer._0024IvD().ToString()} 服务器经验：{m_playerContext.GamePlayer._0024jvD().ToString()} 服务器最高击杀数：{m_playerContext.GamePlayer._0024kvD().ToString()}");
	}

	public UnRealSeaMiniGameUITask(string _1)
		: base(typeof(UnRealSeaMiniGameUITask).Name)
	{
	}

	public static UnRealSeaMiniGameUITask StartUITask(UIIntentReturnable _1, Action _1 = null)
	{
		if (!(UIManager.Instance.StartUITask(_1, _1: true, _1: false, _1) is UnRealSeaMiniGameUITask result))
		{
			Debug.LogError("Start UnRealSeaMiniGameUITask Error!");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_gameState = GameState.ReadyToStart;
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.ShiLiPo, _1: false);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		m_gameState = GameState.ReadyToStart;
		m_playerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.ShiLiPo, _1: false);
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.ShiLiPo, _1: true);
		base.OnPause();
	}

	protected override void OnStop()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.ShiLiPo, _1: true);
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
			m_mainController = m_uiCtrlArray[0] as UnRealSeaMiniGameGroundUIController;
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
		m_mainController.EventOnEnemyArrive += OnEnemyArrive;
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += EventOnDisconnect;
		Singleton<EventManager>.Instance._0024MNb(EventID.Reconnect_OnPlayerInfoInitEnd, EventOnReconnect);
	}

	private void UnRegisterListener()
	{
		m_mainController.EventOnEnemyKilled -= OnEnemyKilled;
		m_mainController.EventOnEnemyArrive -= OnEnemyArrive;
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= EventOnDisconnect;
		Singleton<EventManager>.Instance._0024pNb(EventID.Reconnect_OnPlayerInfoInitEnd, EventOnReconnect);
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
		miniGameShiLiPoGameCompleteNetTask.EventOnStop += (Task task) =>
		{
			if (task is MiniGameShiLiPoGameCompleteNetTask { IsNetworkError: false } miniGameShiLiPoGameCompleteNetTask2)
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

	private void OnCloseGameBtnClick(UIControllerBase _1)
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

	private void OnConfirmGameResultBtnClick(UIControllerBase _1)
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
		PlayUIProcess(m_mainController.CreateRoundUIProcess(), _1: true, delegate
		{
			StartGame();
		});
	}

	private void CatchInputToAttack()
	{
		Vector2 vector;
		if (Input.touchCount > 0)
		{
			if (Input.GetTouch(0).phase != TouchPhase.Began)
			{
				return;
			}
			vector = Input.GetTouch(0).position;
		}
		else
		{
			if (!Input.GetMouseButtonDown(0))
			{
				return;
			}
			vector = Input.mousePosition;
		}
		m_mainController.TryAttackEnemyByTouchPos(vector, GetPlayerFinalAttack(), GetPlayerFinalAttackRadius());
	}
}
