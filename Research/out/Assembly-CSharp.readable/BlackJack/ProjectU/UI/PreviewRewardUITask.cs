using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class PreviewRewardUITask(string p1) : UITask(typeof(PreviewRewardUITask).Name)
{
	private PreviewRewardUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PreviewRewardLayer",
			m_layerResPath = ConstDefine.m_previewRewardUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PreviewRewardLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PreviewRewardUIController"),
			m_ctrlName = "PreviewRewardUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PreviewRewardUITask StartUITask(UIIntent p1, List<BagItem> p2, bool p3 = false)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(PreviewRewardUITask).Name);
		uIIntentReturnable.SetParam("RewardItems", p2);
		uIIntentReturnable.SetParam("expiredState", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is PreviewRewardUITask result))
		{
			Debug.LogError("start PreviewRewardUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return false;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		if (!(m_currIntent is UIIntentCustom uIIntentCustom))
		{
			return m_assets;
		}
		List<BagItem> classParam = uIIntentCustom.GetClassParam<List<BagItem>>("RewardItems");
		if (classParam != null)
		{
			foreach (BagItem item in classParam)
			{
				string itemIcon = UIUtility.GetItemIcon(item.m_itemId, item.m_type);
				CollectSprite(m_assets, itemIcon);
			}
		}
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as PreviewRewardUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_bGButton", OnQuitCb);
		}
		UIUtility.SetLayerProperty(MainLayer, 50);
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			List<BagItem> classParam = uIIntentCustom.GetClassParam<List<BagItem>>("RewardItems");
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				PlayUIProcess(m_mainCtrl.CreateUIProcess());
			}
			bool structParam = uIIntentCustom.GetStructParam<bool>("expiredState");
			m_mainCtrl.UpdateView(classParam, structParam);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnQuitCb(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}
}
