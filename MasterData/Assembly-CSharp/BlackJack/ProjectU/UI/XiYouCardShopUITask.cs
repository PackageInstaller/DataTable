using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class XiYouCardShopUITask(string p1) : UITask(typeof(XiYouCardShopUITask).Name)
{
	private XiYouCardShopUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XiYouCardShop",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouRoguelikeShopUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouCardShop",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouCardShopUIController"),
			m_ctrlName = "XiYouCardShopUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent p1, Action p2 = null)
	{
		UIIntentReturnable p3 = new UIIntentReturnable(p1, typeof(XiYouCardShopUITask).Name);
		UIManager.Instance.StartUITask(p3, p2: true, p3: false, p2);
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		GameStaticVar.playerContext.EventXiyouCardPackAddNtf += OnEventXiyouCardPackAddNtf;
	}

	protected override void UnregisterPlayerContextEvents()
	{
		GameStaticVar.playerContext.EventXiyouCardPackAddNtf -= OnEventXiyouCardPackAddNtf;
		base.UnregisterPlayerContextEvents();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as XiYouCardShopUIController;
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnClickClose);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.ClearOnOpen();
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateView(m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume);
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnResume(p1, p2);
	}

	private void InitFromIntent(UIIntent p1)
	{
		_ = p1 is UIIntentCustom;
	}

	private void OnClickClose(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			ReturnPrevUITask();
		});
	}

	private void OnEventXiyouCardPackAddNtf(int p1, int p2)
	{
		m_mainCtrl.UpdateView();
	}
}
