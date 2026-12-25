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
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.UI;

public class CookingMiniGameUITask : MiniGameCommonLogic
{
	private RandomFix64 m_randomFix64 = new RandomFix64();

	private System.Random m_random = new System.Random();

	private CookingGameContext m_cookingGameContext = new CookingGameContext();

	private LoopGenerator<HomeCookingSeasoningType> m_loopGenerator;

	private readonly LayerDesc[] m_descArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CookingMiniGameUILayer",
			m_layerResPath = ConstDefine.m_homeCookingGameUIPrefab,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_ctrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CookingMiniGameUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CookingMiniGameUIController"),
			m_ctrlName = "CookingMiniGameUIController"
		}
	};

	private static readonly string s_dishIdKey = "dishId";

	private int m_dishId;

	private int m_energyValueBeforeGameCommit;

	private CookingMiniGameUIController m_controller;

	private CookingHomeBuilding m_cookingInterface;

	protected override LayerDesc[] LayerDescArray => m_descArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDescArray;

	public override void LoadAllData()
	{
		m_cookingInterface = GameStaticVar.gamePlayer._0024bce<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		m_cookingGameContext.m_dishCfg = ConfigDataLoader.Instance.GetConfigDataFoodInfo(m_dishId);
		m_cookingGameContext.m_recipeIngredients = MiniGameUtility.GetIngredientInfosByDishId(m_cookingGameContext.m_dishCfg.Materials);
		m_cookingGameContext.m_jammingIngredients = MiniGameUtility.GetIngredientInfosByDishId(m_cookingGameContext.m_dishCfg.JammingIngredients);
		m_cookingGameContext.m_ingredientWeightPairCollection = MiniGameUtility.GetValueWeightCollection(m_cookingGameContext.m_dishCfg.Materials, m_cookingGameContext.m_dishCfg.JammingIngredients, ConfigDataLoader.Instance.GetConfigDataCookingGameJammingRate(m_cookingGameContext.m_recipeIngredients.Count).JammingRate);
		m_cookingGameContext.m_needSeasoningList = m_cookingGameContext.m_dishCfg.NeedSeasoningSequqnce;
		m_cookingGameContext.m_allUsableSeasoningTypes = m_cookingGameContext.m_dishCfg.AppearSeasonings.ToList();
		m_cookingGameContext.m_playerProficiencyEnterGame = m_cookingInterface.GetFoodKnackCount(m_dishId);
		m_cookingGameContext.m_canCookSpecialDish = m_cookingInterface.CanCookDeliciousFood();
		foreach (ConfigDataIngredientInfo recipeIngredient in m_cookingGameContext.m_recipeIngredients)
		{
			_ = recipeIngredient;
			m_cookingGameContext.m_ingredientChosenStatus.Add(item: false);
		}
		m_cookingGameContext.m_generateRule = ConfigDataLoader.Instance.GetConfigDataCookingIngredientGenerateRule(m_dishId);
		m_loopGenerator = new LoopGenerator<HomeCookingSeasoningType>(m_cookingGameContext.m_allUsableSeasoningTypes);
	}

	public override int GetPlayerAttackValue()
	{
		return 1;
	}

	public override void TickPerSecond(int p1, int p2)
	{
		TickGenerateIngredients(p2);
		m_controller.SetCountDownTime(p1);
	}

	public override void StartGame()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Theme_TianLuNaCai");
		m_commonCtx.m_countDownSeconds.Value = CookingGameContext.m_totalCountDownTimes;
		m_cookingGameContext.m_dishProgress.Value = 0;
		m_controller.SetCountDownTime((int)m_commonCtx.m_countDownSeconds.Value);
		m_controller.SetProgressCount(m_cookingGameContext.m_dishProgress.Value, m_cookingGameContext.m_dishCfg.TargetKnackCount);
		UIProcess p = (m_cookingGameContext.m_canCookSpecialDish ? m_controller.CreateBattleProcess() : m_controller.CreateBattleWithOutDownSpineProcess());
		PlayUIProcess(p, p2: true, (UIProcess uIProcess, bool flag) =>
		{
			m_state = GameState.Running;
			m_commonCtx.m_gameStartTimeStamp = GameStaticVar.gamePlayer._0024PUd();
			m_commonCtx.m_gameCostUnitySeconds = 0f;
		});
	}

	public override void EndGame()
	{
		m_state = GameState.GameEnd;
		m_controller.ClearIngredients();
		if (DetectCheating())
		{
			Debug.LogError("CookingMiniGameLogic :: you have cheated in time");
			ForceCloseGame();
		}
		else
		{
			OnGameComplete();
		}
	}

	public override void ChangeBgmAfterGameClosed()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		HomeBGMHelper.PlayHomeBGM();
	}

	private bool OnCollectIngredient(CookingGameIngredientUIController p1)
	{
		int ingredientId = p1.GetIngredientId();
		if (p1.GetIngredientType() == IngredientType.Food)
		{
			return HandleFoodIngredient(ingredientId);
		}
		if (p1.GetIngredientType() == IngredientType.Season)
		{
			return HandleSeasonIngredient(ingredientId);
		}
		return false;
	}

	private bool HandleSeasonIngredient(int p1)
	{
		int count = m_cookingGameContext.m_dishCfg.NeedSeasoningSequqnce.Count;
		if (m_cookingGameContext.m_chosenSeasoning.Count < count)
		{
			m_cookingGameContext.m_chosenSeasoning.Add((HomeCookingSeasoningType)p1);
		}
		int curSeasonIndex = m_controller.GetCurSeasonIndex();
		List<HomeCookingSeasoningType> needSeasoningList = m_cookingGameContext.m_needSeasoningList;
		if (curSeasonIndex < 0 || curSeasonIndex >= needSeasoningList.Count)
		{
			return false;
		}
		m_controller.SetSelectedSeasoning(p1, (int)m_cookingGameContext.m_needSeasoningList.get_Item(curSeasonIndex));
		return true;
	}

	private bool HandleFoodIngredient(int p1)
	{
		ConfigDataIngredientInfo configDataIngredientInfo = ConfigDataLoader.Instance.GetConfigDataIngredientInfo(p1);
		if (m_cookingGameContext.m_jammingIngredients.Contains(configDataIngredientInfo))
		{
			MiniGameUtility.ClearAllIngredientStatus(m_cookingGameContext.m_ingredientChosenStatus);
			m_controller.SetIngredientsBoardStatus(m_cookingGameContext.m_ingredientChosenStatus);
			return false;
		}
		if (m_cookingGameContext.m_recipeIngredients.Contains(configDataIngredientInfo))
		{
			int index = m_cookingGameContext.m_recipeIngredients.IndexOf(configDataIngredientInfo);
			m_cookingGameContext.m_ingredientChosenStatus.set_Item(index, true);
			m_controller.SetIngredientsBoardStatus(m_cookingGameContext.m_ingredientChosenStatus);
			if (MiniGameUtility.CheckAllIngredientsCollected(m_cookingGameContext.m_ingredientChosenStatus))
			{
				PostAllIngredientsCollected();
				m_controller.PlayMenuWiggle((bool flag) =>
				{
					m_controller.SetIngredientsBoardStatus(m_cookingGameContext.m_ingredientChosenStatus);
				});
				AudioPlayUtility.PlayUISound("UI_SanXiaWuYi_ChaoCai");
				m_controller.PlayWokAnime("up", null);
			}
			else
			{
				m_controller.PlayWokAnime("idle", null);
			}
			return true;
		}
		Debug.LogErrorFormat("ingredientId {0} passed in does not exist in both lists", p1);
		return false;
	}

	private void PostAllIngredientsCollected()
	{
		m_cookingGameContext.m_dishProgress.Value++;
		MiniGameUtility.ClearAllIngredientStatus(m_cookingGameContext.m_ingredientChosenStatus);
		m_controller.SetProgressCount(m_cookingGameContext.m_dishProgress.Value, m_cookingGameContext.m_dishCfg.TargetKnackCount);
		int knackCountText = Math.Min(m_cookingGameContext.m_dishCfg.MaxKnack, m_cookingGameContext.m_playerProficiencyEnterGame + m_cookingGameContext.m_dishProgress.Value);
		m_controller.SetKnackCountText(knackCountText);
	}

	private void TickGenerateIngredients(int p1)
	{
		int p2;
		if (p1 <= 5)
		{
			p2 = m_cookingGameContext.m_generateRule.StageOneTotalIngredientCount;
		}
		else
		{
			p2 = ((p1 > 20) ? m_cookingGameContext.m_generateRule.StageThreeTotalIngredientCount : m_cookingGameContext.m_generateRule.StageTwoTotalIngredientCount);
		}
		m_corutineHelper.StartCorutine(GenerateIngredientCoroutine(p2));
		if (m_cookingGameContext.m_canCookSpecialDish)
		{
			m_corutineHelper.StartCorutine(GenerateSeasoning());
		}
	}

	private IEnumerator GenerateIngredientCoroutine(int p1)
	{
		for (int i = 0; i < p1; i++)
		{
			int randomId = MiniGameUtility.GetRandomId(m_random, m_cookingGameContext.m_ingredientWeightPairCollection);
			int randomNumber = m_randomFix64.GetRandomNumber(new List<int> { 0, 1 });
			m_controller.SpawnIngredients(ConfigDataLoader.Instance.GetConfigDataIngredientInfo(randomId), randomNumber);
			yield return new WaitForSeconds(0.5f);
		}
	}

	private IEnumerator GenerateSeasoning()
	{
		HomeCookingSeasoningType nextElement = m_loopGenerator.GetNextElement();
		ConfigDataCookingSeasoningInfo configDataCookingSeasoningInfo = ConfigDataLoader.Instance.GetConfigDataCookingSeasoningInfo((int)nextElement);
		m_controller.SpawnSeasoning(configDataCookingSeasoningInfo);
		yield return new WaitForSeconds(1f);
	}

	public CookingMiniGameUITask(string p1)
		: base(p1)
	{
	}

	public static void StartUITask(UIIntent p1, int p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CookingMiniGameUITask).Name);
		uIIntentReturnable.SetParam(s_dishIdKey, p2);
		if (UIManager.Instance.StartUITask(uIIntentReturnable) == null)
		{
			Debug.LogError("CookingMiniGameUITask has failed");
		}
	}

	protected override void OnTick()
	{
		base.OnTick();
		Tick();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.MusicGame, p3: false);
		m_state = GameState.ReadyToStart;
		GetParams(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.MusicGame, p3: false);
		m_state = GameState.ReadyToStart;
		GetParams(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnPause()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.MusicGame, p3: true);
		base.OnPause();
	}

	protected override void OnStop()
	{
		Singleton<TimeScaleManager>.Instance.SetStaticTimeScaleEnable(ETimeScaleId.Global, ETimeScaleEnableId.MusicGame, p3: true);
		base.OnStop();
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return m_state == GameState.ReadyToStart;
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
		m_controller = m_uiCtrlArray[0] as CookingMiniGameUIController;
		ControllerCollectFunc = m_controller.CollectIngredient;
		ControllerTick = m_controller.Tick;
		ControllerClearIngredients = m_controller.ClearIngredients;
		RegisterListener();
	}

	protected override void UpdateView()
	{
		if (m_state == GameState.ReadyToStart)
		{
			LoadAllData();
			InitControllerComps();
			PlayAnimationEffectAndStartGame();
		}
	}

	protected override void ClearAllContextAndRes()
	{
		UnRegisterListener();
		base.ClearAllContextAndRes();
	}

	private void PlayAnimationEffectAndStartGame()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_None");
		if (!m_cookingGameContext.m_canCookSpecialDish)
		{
			m_controller.SetSeasoningObjectState(p1: false);
		}
		else
		{
			m_controller.SetSeasoningObjectState(p1: true);
		}
		PlayUIProcess(m_controller.CreateRoundProcess(), p2: true, (UIProcess p1, bool p2) =>
		{
			m_controller.SetKnackCountText(m_cookingGameContext.m_playerProficiencyEnterGame);
			m_controller.SetIngredientsBoard(m_cookingGameContext.m_recipeIngredients);
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_cookingGameContext.m_dishCfg.ID);
			m_controller.SetDishImage(configDataItemInfo.ItemIcon);
			StartGame();
		});
	}

	private void InitControllerComps()
	{
		m_controller.InitObjectPool(m_cookingGameContext.m_recipeIngredients, m_cookingGameContext.m_jammingIngredients, m_cookingGameContext.m_allUsableSeasoningTypes);
		m_controller.InitSeasonComponent(m_cookingGameContext.m_dishCfg.ID);
		m_controller.InitializeAllSeasonings(m_cookingInterface.GetCorrectSelectSeasonings(m_cookingGameContext.m_dishCfg.ID));
	}

	public void OnGameComplete()
	{
		CompleteCookingGameNetTask completeCookingGameNetTask = new CompleteCookingGameNetTask(m_dishId, m_cookingGameContext.m_dishProgress.Value, m_cookingGameContext.m_chosenSeasoning);
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(m_dishId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataFoodInfo.SolidFoodId);
		m_energyValueBeforeGameCommit = GameStaticVar.gamePlayer._0024tud(configDataItemInfo.ItemType, configDataItemInfo.ID);
		completeCookingGameNetTask.EventOnStop += (Task p1) =>
		{
			CompleteCookingGameNetTask completeCookingGameNetTask2 = p1 as CompleteCookingGameNetTask;
			if (completeCookingGameNetTask2.Result == 0)
			{
				PlayUIProcess(m_controller.CreateGameOverProcess(), p2: true, (UIProcess uIProcess, bool flag) =>
				{
					CookingResultUITask.StartUITask(m_dishId, m_cookingGameContext.m_dishProgress.Value, m_cookingGameContext.m_playerProficiencyEnterGame, m_energyValueBeforeGameCommit, m_cookingGameContext.m_chosenSeasoning);
				});
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(completeCookingGameNetTask2.Result);
				CloseGameUI();
			}
		};
		completeCookingGameNetTask.Start();
	}

	public void OnNetDisconnect()
	{
		m_state = GameState.Pause;
		CloseGameUI();
	}

	private void OnCloseGameButtonClosed(UIControllerBase p1)
	{
		m_state = GameState.Pause;
		MessageBox.Show(StringTableId.StringTableId_HomeTip14, () =>
		{
			CloseGameUI();
		}, () =>
		{
			m_state = GameState.Running;
		});
	}

	private void OnResultPanelClose()
	{
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
		HomeBGMHelper.PlayHomeBGM();
		Stop();
	}

	private void RegisterListener()
	{
		m_controller.SetButtonClickListener("m_closeButton", OnCloseGameButtonClosed);
		m_controller.EventOnIngredientCollected += OnCollectIngredient;
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected += OnNetDisconnect;
		Singleton<EventManager>.Instance._0024wob(EventID.HomeCooking_ResultPopupCloses, OnResultPanelClose);
	}

	private void UnRegisterListener()
	{
		m_controller.EventOnIngredientCollected -= OnCollectIngredient;
		GameManager.Instance.PlayerContext.EventOnGameServerDisconnected -= OnNetDisconnect;
		Singleton<EventManager>.Instance._0024Yob(EventID.HomeCooking_ResultPopupCloses, OnResultPanelClose);
	}

	private void GetParams(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
		m_dishId = uIIntentCustom.GetStructParam<int>(s_dishIdKey);
	}
}
