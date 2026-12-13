using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CookingMiniGameEntryUITask(string _1) : UITask(_1)
{
	private readonly LayerDesc[] m_descArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "HomeCookingEntryUILayer",
			m_layerResPath = ConstDefine.m_homeCookingEntryUIPrefab
		}
	};

	private readonly UIControllerDesc[] m_ctrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HomeCookingEntryUILayer",
			m_attachPath = "./",
			m_ctrlName = "CookingMiniGameEntryUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CookingMiniGameEntryUIController")
		}
	};

	private CookingMiniGameEntryUIController m_controller;

	private HomeUpgradeBtnUIController m_upgradebtnCtrl;

	protected override LayerDesc[] LayerDescArray => m_descArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDescArray;

	public static void StartUITask(UIIntent _1, Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CookingMiniGameEntryUITask).Name);
		if (UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) == null)
		{
			Debug.LogError("CookingMiniGameEntryUITask is failed");
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_controller = m_uiCtrlArray[0] as CookingMiniGameEntryUIController;
		m_controller.SetButtonClickListener("m_backButton", OnCloseBtnClicked);
		m_controller.SetButtonClickListener("m_achievementsButton", OnAchievmentBtnClicked);
		m_controller.SetButtonClickListener("m_storageButton", OnGotoDepotBtnClicked);
		m_controller.SetButtonClickListener("m_startButton", OnGotoMenuBtnClicked);
		m_controller.SetButtonClickListener("m_explainButton", OnExplainButtonClicked);
		m_upgradebtnCtrl = HomeUpgradeBtnUIController.CreateItemIcon(m_controller.m_commonUpgradeDummy.transform, m_currIntent, HomeBuildingType.HomeBuildingType_Cook, null);
		Singleton<EventManager>.Instance._0024nNb<HomeBuildingType>(EventID.HomeBuilding_Upgrade, OnHomeBuildingUpgradeStateChanged);
		Singleton<EventManager>.Instance._0024MNb(EventID.HomeCooking_UpdateAchievementRedPoint, OnAchievementStatusChanged);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		Singleton<EventManager>.Instance._0024PNb<HomeBuildingType>(EventID.HomeBuilding_Upgrade, OnHomeBuildingUpgradeStateChanged);
		Singleton<EventManager>.Instance._0024pNb(EventID.HomeCooking_UpdateAchievementRedPoint, OnAchievementStatusChanged);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_controller.CreateUIProcess("Entrance"));
		}
		m_controller.UpdateAchievementRedPoint();
		m_upgradebtnCtrl.SetInfo(m_currIntent, HomeBuildingType.HomeBuildingType_Cook);
		ConditionInfo conditionInfo = new ConditionInfo
		{
			CondType = ConditionType.ConditionType_BuildingLevel,
			P1 = 4,
			P2 = 1
		};
		bool flag = GameStaticVar.gamePlayer._0024JkD(conditionInfo, out var _);
		m_controller.UpdateWareHouseButton(flag);
	}

	private void OnAchievmentBtnClicked(UIControllerBase _1)
	{
		CookingGameAchievementUITask.StartUITask(m_currIntent);
	}

	private void OnGotoMenuBtnClicked(UIControllerBase _1)
	{
		CookingGameSelectMenuUITask.StartUITask(m_currIntent);
	}

	private void OnGotoDepotBtnClicked(UIControllerBase _1)
	{
		HomeBagUITask.StartUITask(m_currIntent);
	}

	private void OnCloseBtnClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_controller.CreateUIProcess("Close"), _1: true, delegate
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnExplainButtonClicked(UIControllerBase _1)
	{
		FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_HomeCooking);
	}

	private void OnHomeBuildingUpgradeStateChanged(HomeBuildingType _1)
	{
		m_upgradebtnCtrl.UpdateStatus();
	}

	private void OnAchievementStatusChanged()
	{
		m_controller.UpdateAchievementRedPoint();
	}
}
