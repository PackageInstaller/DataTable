using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CookingResultUITask(string p1) : UITask(p1)
{
	private static readonly string s_dishIdKey = "DishId";

	private static readonly string s_knackCountKey = "KnackCountAfterGame";

	private static readonly string s_enterGameKnackCountKey = "KnackCountEnterGame";

	private static readonly string s_energyValueBeforeGame = "EnergyValueBeforeGame";

	private static readonly string s_chosenSeasoning = "ChosenSeasoning";

	private int m_dishId;

	private int m_knackCount;

	private int m_enterGameKnackCount;

	private int m_energyValueBeforeGame;

	private E_CookingResultPageStatus m_status;

	private List<HomeCookingSeasoningType> m_chosenSeasoning;

	private CookingHomeBuilding m_cookingInterface;

	private ConfigDataFoodInfo m_dishCfg;

	private CookingResultUIController m_controller;

	private bool m_isFirstClick = true;

	protected override LayerDesc[] LayerDescArray => new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerResPath = ConstDefine.m_homeCookingResultUIPrefab,
			m_layerName = "CookingResultUILayer"
		}
	};

	protected override UIControllerDesc[] UICtrlDescArray => new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CookingResultUILayer",
			m_attachPath = "./",
			m_ctrlName = "CookingResultUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CookingResultUIController")
		}
	};

	public static void StartUITask(int p1, int p2, int p3, int p4, List<HomeCookingSeasoningType> p5)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CookingResultUITask).Name);
		uIIntentCustom.SetParam(s_dishIdKey, p1);
		uIIntentCustom.SetParam(s_knackCountKey, p2);
		uIIntentCustom.SetParam(s_enterGameKnackCountKey, p3);
		uIIntentCustom.SetParam(s_energyValueBeforeGame, p4);
		uIIntentCustom.SetParam(s_chosenSeasoning, p5);
		if (UIManager.Instance.StartUITask(uIIntentCustom) == null)
		{
			Debug.Log("CookingResultUITask Start Failed");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		GetIntentParams(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		GetIntentParams(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		UnRegisterListener();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_controller = m_uiCtrlArray[0] as CookingResultUIController;
		RegisterListener();
	}

	protected override void UpdateView()
	{
		m_cookingInterface = GameStaticVar.gamePlayer._0024bce<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		m_dishCfg = ConfigDataLoader.Instance.GetConfigDataFoodInfo(m_dishId);
		m_status = E_CookingResultPageStatus.Normal;
		bool flag = IsSecretDish();
		bool flag2 = m_cookingInterface.CanAutoCookFood(m_dishId);
		if (flag2 && !flag)
		{
			ChangeToUnlockAutoCook();
		}
		else if ((!flag2 & flag) || (flag2 & flag))
		{
			ChangeToUnlockSpecialFood();
		}
		Debug.Log(m_status);
		m_controller.UpdateView(m_cookingInterface, m_dishCfg, m_knackCount, m_energyValueBeforeGame, flag, m_status);
	}

	protected override void PostUpdateView()
	{
		PlayUIProcess(m_controller.CreatePararellUIProcess("Show", m_controller.GetCenterStateName(m_status)), p2: false, (UIProcess p1, bool p2) =>
		{
			OnEffectEnd();
		});
	}

	private void GetIntentParams(UIIntentCustom p1)
	{
		m_dishId = p1.GetStructParam<int>(s_dishIdKey);
		m_knackCount = p1.GetStructParam<int>(s_knackCountKey);
		m_enterGameKnackCount = p1.GetStructParam<int>(s_enterGameKnackCountKey);
		m_energyValueBeforeGame = p1.GetStructParam<int>(s_energyValueBeforeGame);
		m_chosenSeasoning = p1.GetClassParam<List<HomeCookingSeasoningType>>(s_chosenSeasoning);
	}

	private void RegisterListener()
	{
		m_controller.SetButtonClickListener("m_clickToContinueButton", OnBGButtonClicked);
	}

	private void UnRegisterListener()
	{
	}

	private void OnBGButtonClicked(UIControllerBase p1)
	{
		Debug.Log(m_status);
		if (m_isFirstClick)
		{
			m_isFirstClick = false;
			m_controller.m_state.SetToUIStateExtra("Show", p2: true);
		}
		else
		{
			m_isFirstClick = true;
			ReturnToParentPage();
		}
	}

	private void ChangeToUnlockAutoCook()
	{
		if (m_cookingInterface.CanAutoCookFood(m_dishId) && !PlayerPrefs.HasKey($"{GameStaticVar.gamePlayer._0024qkD()}_{m_dishId}_autoCook"))
		{
			PlayerPrefs.SetInt($"{GameStaticVar.gamePlayer._0024qkD()}_{m_dishId}_autoCook", 1);
			m_status = E_CookingResultPageStatus.UnlockAutoCook;
		}
	}

	private void ChangeToUnlockSpecialFood()
	{
		if (IsSecretDish() && !PlayerPrefs.HasKey($"{GameStaticVar.gamePlayer._0024qkD()}_{m_dishId}_specialFood"))
		{
			PlayerPrefs.SetInt($"{GameStaticVar.gamePlayer._0024qkD()}_{m_dishId}_specialFood", 1);
			m_status = E_CookingResultPageStatus.UnlockSpecialFood;
		}
	}

	private void ReturnToParentPage()
	{
		PlayUIProcess(m_controller.CreateUIProcess("Close"), p2: true, (UIProcess p1, bool p2) =>
		{
			Pause();
			Singleton<EventManager>.Instance._0024bOb(EventID.HomeCooking_UpdateAchievementRedPoint);
			Singleton<EventManager>.Instance._0024bOb(EventID.HomeCooking_ResultPopupCloses);
		});
	}

	private bool IsSecretDish()
	{
		return m_cookingInterface.GetResultFoodIdByMaterialFoodIdAndSeasonings(m_dishId, m_chosenSeasoning) != m_dishId;
	}

	private void OnEffectEnd()
	{
		m_isFirstClick = false;
	}
}
