using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CookingResultUITask(string _1) : UITask(_1)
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

	public static void StartUITask(int _1, int _1, int _1, int _1, List<HomeCookingSeasoningType> _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CookingResultUITask).Name);
		uIIntentCustom.SetParam(s_dishIdKey, _1);
		uIIntentCustom.SetParam(s_knackCountKey, _1);
		uIIntentCustom.SetParam(s_enterGameKnackCountKey, _1);
		uIIntentCustom.SetParam(s_energyValueBeforeGame, _1);
		uIIntentCustom.SetParam(s_chosenSeasoning, _1);
		if (UIManager.Instance.StartUITask(uIIntentCustom) == null)
		{
			Debug.Log("CookingResultUITask Start Failed");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		GetIntentParams(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		GetIntentParams(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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
		m_cookingInterface = GameStaticVar.gamePlayer._0024HVD<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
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
		PlayUIProcess(m_controller.CreatePararellUIProcess("Show", m_controller.GetCenterStateName(m_status)), _1: false, delegate
		{
			OnEffectEnd();
		});
	}

	private void GetIntentParams(UIIntentCustom _1)
	{
		m_dishId = _1.GetStructParam<int>(s_dishIdKey);
		m_knackCount = _1.GetStructParam<int>(s_knackCountKey);
		m_enterGameKnackCount = _1.GetStructParam<int>(s_enterGameKnackCountKey);
		m_energyValueBeforeGame = _1.GetStructParam<int>(s_energyValueBeforeGame);
		m_chosenSeasoning = _1.GetClassParam<List<HomeCookingSeasoningType>>(s_chosenSeasoning);
	}

	private void RegisterListener()
	{
		m_controller.SetButtonClickListener("m_clickToContinueButton", OnBGButtonClicked);
	}

	private void UnRegisterListener()
	{
	}

	private void OnBGButtonClicked(UIControllerBase _1)
	{
		Debug.Log(m_status);
		if (m_isFirstClick)
		{
			m_isFirstClick = false;
			m_controller.m_state.SetToUIStateExtra("Show", true);
		}
		else
		{
			m_isFirstClick = true;
			ReturnToParentPage();
		}
	}

	private void ChangeToUnlockAutoCook()
	{
		if (m_cookingInterface.CanAutoCookFood(m_dishId) && !PlayerPrefs.HasKey($"{GameStaticVar.gamePlayer._0024PeD()}_{m_dishId}_autoCook"))
		{
			PlayerPrefs.SetInt($"{GameStaticVar.gamePlayer._0024PeD()}_{m_dishId}_autoCook", 1);
			m_status = E_CookingResultPageStatus.UnlockAutoCook;
		}
	}

	private void ChangeToUnlockSpecialFood()
	{
		if (IsSecretDish() && !PlayerPrefs.HasKey($"{GameStaticVar.gamePlayer._0024PeD()}_{m_dishId}_specialFood"))
		{
			PlayerPrefs.SetInt($"{GameStaticVar.gamePlayer._0024PeD()}_{m_dishId}_specialFood", 1);
			m_status = E_CookingResultPageStatus.UnlockSpecialFood;
		}
	}

	private void ReturnToParentPage()
	{
		PlayUIProcess(m_controller.CreateUIProcess("Close"), _1: true, delegate
		{
			Pause();
			Singleton<EventManager>.Instance._0024RNb(EventID.HomeCooking_UpdateAchievementRedPoint);
			Singleton<EventManager>.Instance._0024RNb(EventID.HomeCooking_ResultPopupCloses);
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
