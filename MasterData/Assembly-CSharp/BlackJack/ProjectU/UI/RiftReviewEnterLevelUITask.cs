using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class RiftReviewEnterLevelUITask(string p1) : UITask(typeof(RiftReviewEnterLevelUITask).Name)
{
	private RiftReviewEnterLevelUIController m_mainCtrl;

	private ConfigDataRiftReviewSectionInfo m_confSection;

	private ConfigDataRiftReviewLevelInfo m_confLvConf;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "RiftReviewEnterLevelUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TheShadowPrefab_ABS/TheShadowMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RiftReviewEnterLevelUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RiftReviewEnterLevelUIController"),
			m_ctrlName = "RiftReviewEnterLevelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static RiftReviewEnterLevelUITask StartUITask(UIIntent p1, ConfigDataRiftReviewSectionInfo p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(RiftReviewEnterLevelUITask).Name);
		uIIntentReturnable.SetParam("ConfigDataRiftReviewSectionInfo", p2);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as RiftReviewEnterLevelUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", null);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as RiftReviewEnterLevelUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnEnterSection);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}

	private void OnEnterSection(UIControllerBase p1)
	{
		int p2 = 0;
		if (!GameStaticVar.gamePlayer._0024pde(m_confSection.ID, out p2))
		{
			WorldMapUtil.HanleEnterLevelError(p2);
		}
		else
		{
			new RifReviewSectionStartNetTask(m_confSection.ID).Start();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_confSection = uIIntentCustom.GetClassParam<ConfigDataRiftReviewSectionInfo>("ConfigDataRiftReviewSectionInfo");
			m_confLvConf = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(m_confSection.RiftLevelId);
		}
	}
}
