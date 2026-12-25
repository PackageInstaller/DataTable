using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.UI;

public class BuildingMaxLevelReminderUITask(string p1) : UITask(p1)
{
	private static readonly string s_buildingTypeKey = "type";

	private HomeBuildingType m_buildingType;

	private BuildingMaxLevelReminderUIController m_controller;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MaxLevelBuildingUILayer",
			m_layerResPath = ConstDefine.m_singleBuildingUpdateUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MaxLevelBuildingUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BuildingMaxLevelReminderUIController"),
			m_ctrlName = "BuildingMaxLevelReminderUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, HomeBuildingType p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(BuildingMaxLevelReminderUITask).Name);
		uIIntentReturnable.SetParam(s_buildingTypeKey, p2);
		if (UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) == null)
		{
			Debug.LogError("BuildignMaxLevelReminderUITask StartUITask failed");
		}
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		GetParam(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		GetParam(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_controller = m_uiCtrlArray[0] as BuildingMaxLevelReminderUIController;
		m_controller.SetButtonClickListener("m_closeButton", OnCloseButtonClicked);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_controller.CreateUIProcess("Show"));
		}
		HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024bce<HomeBuilding>(m_buildingType);
		ConfigDataHomeBuildingInfo configDataHomeBuildingInfo = ConfigDataLoader.Instance.GetConfigDataHomeBuildingInfo(homeBuilding.Id);
		ConfigDataHomeBuildingLevelInfo levelConfInfo = configDataHomeBuildingInfo.GetLevelConfInfo(homeBuilding.GetLevel());
		m_controller.UpdateView(configDataHomeBuildingInfo, levelConfInfo);
	}

	private void GetParam(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_buildingType = p1.GetStructParam<HomeBuildingType>(s_buildingTypeKey);
		}
	}

	private void OnCloseButtonClicked(UIControllerBase p1)
	{
		PlayUIProcess(m_controller.CreateUIProcess("Close"), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
			ReturnPrevUITask();
		});
	}
}
