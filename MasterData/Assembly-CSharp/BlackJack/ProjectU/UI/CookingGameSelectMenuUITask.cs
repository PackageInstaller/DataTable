using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CookingGameSelectMenuUITask(string p1) : UITask(p1)
{
	private CookingMiniGameSelectMenuUIController m_controller;

	private CookingHomeBuilding m_cookingInterface;

	private readonly LayerDesc[] m_descArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HomeCookingMenuUILayer",
			m_layerResPath = ConstDefine.m_homeCookingMenuUIPrefab
		}
	};

	private readonly UIControllerDesc[] m_ctrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeCookingMenuUILayer",
			m_attachPath = "./",
			m_ctrlName = "CookingMiniGameSelectMenuUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CookingMiniGameSelectMenuUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_descArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDescArray;

	public static void StartUITask(UIIntent p1)
	{
		UIIntent p2 = new UIIntentReturnable(p1, typeof(CookingGameSelectMenuUITask).Name);
		if (UIManager.Instance.StartUITask(p2, p2: true) == null)
		{
			Debug.Log("CookingGameSelectMenuUITask failed");
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_controller = m_uiCtrlArray[0] as CookingMiniGameSelectMenuUIController;
		m_controller.SetButtonClickListener("m_closeButton", OnCloseButtonClicked);
		m_controller.SetButtonClickListener("m_startCookingButton", OnStartCookingButtonClicked);
		m_controller.SetButtonClickListener("m_autoCookingButton", OnAutoCookingButtonClicked);
		m_controller.SetButtonClickListener("m_achievementButton", OnAchievementButtonClicked);
		m_controller.SetButtonClickListener("m_storageButton", OnStorageButtonClicked);
		m_controller.EventOnAutoCookStart += OnAutoCookStart;
		m_controller.EventOnItemIconClicked += OnMaterialItemIconClicked;
		Singleton<EventManager>.Instance._0024wob(EventID.HomeCooking_UpdateAchievementRedPoint, OnAchievementStatusChanged);
	}

	private void OnAchievementStatusChanged()
	{
		m_controller.UpdateAchievementRedPoint();
	}

	private void OnAchievementButtonClicked(UIControllerBase p1)
	{
		CookingGameAchievementUITask.StartUITask(m_currIntent);
	}

	private void OnStorageButtonClicked(UIControllerBase p1)
	{
		HomeBagUITask.StartUITask(m_currIntent);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		m_controller.EventOnAutoCookStart -= OnAutoCookStart;
		Singleton<EventManager>.Instance._0024Yob(EventID.HomeCooking_UpdateAchievementRedPoint, OnAchievementStatusChanged);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_controller.CreateMainUIProcess("Show"));
		}
		CookingHomeBuilding cookingHomeBuilding = (m_cookingInterface = GameStaticVar.gamePlayer._0024bce<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook));
		List<ConfigDataFoodInfo> p = MiniGameUtility.ConvertFoodIdToCfgList(MiniGameUtility.SortIdList(cookingHomeBuilding.GetAllUnlockFoodIds()));
		MiniGameUtility.UpdateCookingMenuRedPoint();
		m_controller.UpdateView(p, cookingHomeBuilding);
		ConditionInfo p2 = new ConditionInfo
		{
			CondType = ConditionType.ConditionType_BuildingLevel,
			P1 = 4,
			P2 = 1
		};
		bool p3 = GameStaticVar.gamePlayer._0024BQD(p2, out var _);
		m_controller.UpdateStorageButton(p3);
	}

	private void OnAutoCookingButtonClicked(UIControllerBase p1)
	{
		CookingMiniGameSelectMenuUIController cookingMiniGameSelectMenuUIController = p1 as CookingMiniGameSelectMenuUIController;
		if (!cookingMiniGameSelectMenuUIController.IsAnyFoodCookable())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_StringTable_HomeCookingNoFoodRecipeUnlocked);
			return;
		}
		if (!cookingMiniGameSelectMenuUIController.IsCurSelectedItemCanAutoCook())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_StringTable_HomeCookingFoodAutoCookLocked);
			return;
		}
		if (!HomeUpgradeUtility.IsNeedMaterialSufficient(cookingMiniGameSelectMenuUIController.GetCurSelectedFoodCfg().Materials, out var p2))
		{
			ItemGetApproachUITask.StartUITask(p2.ItemType, p2.ItemId, m_currIntent, p2.Count);
			return;
		}
		PlayUIProcess(m_controller.CreateAutoCookUIProcess("Show"));
		m_controller.UpdateAutoCookPanel();
	}

	private void OnStartCookingButtonClicked(UIControllerBase p1)
	{
		CookingMiniGameSelectMenuUIController cookingCtrl = p1 as CookingMiniGameSelectMenuUIController;
		if (!cookingCtrl.IsAnyFoodCookable())
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_StringTable_HomeCookingNoFoodRecipeUnlocked);
			return;
		}
		if (!HomeUpgradeUtility.IsNeedMaterialSufficient(cookingCtrl.GetCurSelectedFoodCfg().Materials, out var p2))
		{
			ItemGetApproachUITask.StartUITask(p2.ItemType, p2.ItemId, m_currIntent, p2.Count);
			return;
		}
		ConfigDataFoodInfo curSelectedFoodCfg = cookingCtrl.GetCurSelectedFoodCfg();
		bool flag = IsCookingProductOverflowItemLimit(curSelectedFoodCfg.ID, 1, p3: false);
		bool flag2 = m_cookingInterface.CanCookDeliciousFood();
		if (flag && !flag2)
		{
			MessageBox.Show(StringTableId.StringTableId_SoildDishCountMaxWarning, () =>
			{
				MessageBox.Show(StringTableId.StringTableId_HomeTip11, () =>
				{
					EnterGame(cookingCtrl);
				}, null);
			}, null);
		}
		else if (flag)
		{
			MessageBox.Show(StringTableId.StringTableId_SoildDishCountMaxWarning, () =>
			{
				EnterGame(cookingCtrl);
			}, null);
		}
		else if (!flag2)
		{
			MessageBox.Show(StringTableId.StringTableId_HomeTip11, () =>
			{
				EnterGame(cookingCtrl);
			}, null);
		}
		else
		{
			EnterGame(cookingCtrl);
		}
	}

	private void OnCloseButtonClicked(UIControllerBase p1)
	{
		PlayUIProcess(m_controller.CreateMainUIProcess("Close"), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnAutoCookStart(int p1, int p2)
	{
		if (!HomeUpgradeUtility.IsNeedMaterialSufficient(ConfigDataLoader.Instance.GetConfigDataFoodInfo(p1).Materials, out var p3))
		{
			ItemGetApproachUITask.StartUITask(p3.ItemType, p3.ItemId, m_currIntent, p3.Count);
		}
		else if (IsCookingProductOverflowItemLimit(p1, p2, p3: true))
		{
			MessageBox.Show(StringTableId.StringTableId_SoildDishCountMaxWarning, () =>
			{
				ConstructAutoCookNetTask(p1, p2).Start();
			}, null);
		}
		else
		{
			ConstructAutoCookNetTask(p1, p2).Start();
		}
	}

	private void OnMaterialItemIconClicked(UIControllerBase p1)
	{
		CommonItemIconUIController commonItemIconUIController = p1 as CommonItemIconUIController;
		CookingIngredientDetailUITask.StartUITask(m_currIntent, commonItemIconUIController.ConfItem.ID);
	}

	private AutoCompleteCookingNetTask ConstructAutoCookNetTask(int p1, int p2)
	{
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(p1);
		ConfigDataItemInfo energyCfg = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataFoodInfo.SolidFoodId);
		int energyValueBeforeAutoCook = GameStaticVar.gamePlayer._0024tud(energyCfg.ItemType, energyCfg.ID);
		AutoCompleteCookingNetTask autoCompleteCookingNetTask = new AutoCompleteCookingNetTask(p1, p2);
		autoCompleteCookingNetTask.EventOnStop += (Task task) =>
		{
			AutoCompleteCookingNetTask autoCompleteCookingNetTask2 = task as AutoCompleteCookingNetTask;
			if (autoCompleteCookingNetTask2.Result == 0)
			{
				int num = GameStaticVar.gamePlayer._0024tud(energyCfg.ItemType, energyCfg.ID);
				BagItem item = new BagItem(energyCfg.ItemType, energyCfg.ID, num - energyValueBeforeAutoCook);
				autoCompleteCookingNetTask2.m_items.Add(item);
				ShowRewardUITask.StartUITask(autoCompleteCookingNetTask2.m_items);
				StartUpdatePipeLine();
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(autoCompleteCookingNetTask2.Result);
			}
		};
		return autoCompleteCookingNetTask;
	}

	private void EnterGame(CookingMiniGameSelectMenuUIController p1)
	{
		PlayUIProcess(m_controller.CreateMainUIProcess("Close"), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
		CookingMiniGameUITask.StartUITask(m_currIntent, p1.GetCurSelectedFoodId());
	}

	private bool IsCookingProductOverflowItemLimit(int p1, int p2, bool p3)
	{
		ConfigDataFoodInfo configDataFoodInfo = ConfigDataLoader.Instance.GetConfigDataFoodInfo(p1);
		if (p3)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataFoodInfo.SolidFoodId);
			int autoCookEnergyCount = MiniGameUtility.GetAutoCookEnergyCount(p1, p2);
			return GameStaticVar.gamePlayer._0024HID(configDataItemInfo.ItemType, configDataItemInfo.ID, autoCookEnergyCount);
		}
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataFoodInfo.SolidFoodId);
		int num = GameStaticVar.gamePlayer._0024IID(configDataItemInfo2.ItemType, configDataItemInfo2.ID);
		return GameStaticVar.gamePlayer._0024tud(configDataItemInfo2.ItemType, configDataItemInfo2.ID) >= num;
	}
}
