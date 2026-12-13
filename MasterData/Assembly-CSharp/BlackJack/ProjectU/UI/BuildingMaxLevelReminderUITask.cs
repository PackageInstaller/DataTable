using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.UI;

public class BuildingMaxLevelReminderUITask(string _1) : UITask(_1)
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

	public static void StartUITask(UIIntent _1, HomeBuildingType _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BuildingMaxLevelReminderUITask).Name);
		uIIntentReturnable.SetParam(s_buildingTypeKey, _1);
		if (UIManager.Instance.StartUITask(uIIntentReturnable, true) == null)
		{
			Debug.LogError("BuildignMaxLevelReminderUITask StartUITask failed");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		GetParam(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		GetParam(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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
		HomeBuilding homeBuilding = GameStaticVar.gamePlayer._0024zAe<HomeBuilding>(m_buildingType);
		ConfigDataHomeBuildingInfo configDataHomeBuildingInfo = ConfigDataLoader.Instance.GetConfigDataHomeBuildingInfo(homeBuilding.Id);
		ConfigDataHomeBuildingLevelInfo levelConfInfo = configDataHomeBuildingInfo.GetLevelConfInfo(homeBuilding.GetLevel());
		m_controller.UpdateView(configDataHomeBuildingInfo, levelConfInfo);
	}

	private void GetParam(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_buildingType = _1.GetStructParam<HomeBuildingType>(s_buildingTypeKey);
		}
	}

	private void OnCloseButtonClicked(UIControllerBase _1)
	{
		PlayUIProcess(m_controller.CreateUIProcess("Close"), _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}
}
