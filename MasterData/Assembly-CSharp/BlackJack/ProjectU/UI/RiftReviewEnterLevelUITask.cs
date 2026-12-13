using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public class RiftReviewEnterLevelUITask(string _1) : UITask(typeof(RiftReviewEnterLevelUITask).Name)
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

	public static RiftReviewEnterLevelUITask StartUITask(UIIntent _1, ConfigDataRiftReviewSectionInfo _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(RiftReviewEnterLevelUITask).Name);
		uIIntentReturnable.SetParam("ConfigDataRiftReviewSectionInfo", _1);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as RiftReviewEnterLevelUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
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

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnEnterSection(UIControllerBase _1)
	{
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024VWD(m_confSection.ID, out _2))
		{
			WorldMapUtil.HanleEnterLevelError(_2);
		}
		else
		{
			new RifReviewSectionStartNetTask(m_confSection.ID).Start();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_confSection = uIIntentCustom.GetClassParam<ConfigDataRiftReviewSectionInfo>("ConfigDataRiftReviewSectionInfo");
			m_confLvConf = ConfigDataLoader.Instance.GetConfigDataRiftReviewLevelInfo(m_confSection.RiftLevelId);
		}
	}
}
