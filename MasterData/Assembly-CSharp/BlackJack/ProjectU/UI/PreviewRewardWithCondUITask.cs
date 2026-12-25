using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class PreviewRewardWithCondUITask(string p1) : UITask(typeof(PreviewRewardWithCondUITask).Name)
{
	private PreviewRewardWithCondUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PreviewRewardWithCondLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SingleStoryRiftPrefab_ABS/SingleStoryPreviewRewardUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PreviewRewardWithCondLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PreviewRewardWithCondUIController"),
			m_ctrlName = "PreviewRewardWithCondUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PreviewRewardWithCondUITask StartUITask(List<(BagItemWithGotState, string)> p1, bool p2 = false)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("PreviewRewardWithCondUITask");
		uIIntentCustom.SetParam("RewardsWithConditions", p1);
		uIIntentCustom.SetParam("expiredState", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom) is PreviewRewardWithCondUITask result))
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
		List<(BagItemWithGotState, string)> classParam = uIIntentCustom.GetClassParam<List<(BagItemWithGotState, string)>>("RewardsWithConditions");
		if (classParam != null)
		{
			foreach (var item in classParam)
			{
				string itemIcon = UIUtility.GetItemIcon(item.Item1.m_itemId, item.Item1.m_type);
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
		m_mainCtrl = m_uiCtrlArray[0] as PreviewRewardWithCondUIController;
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
			List<(BagItemWithGotState, string)> p = uIIntentCustom.GetClassParam<List<(BagItemWithGotState, string)>>("RewardsWithConditions") ?? new List<(BagItemWithGotState, string)>();
			bool structParam = uIIntentCustom.GetStructParam<bool>("expiredState");
			m_mainCtrl.UpdateView(p, structParam);
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				PlayUIProcess(m_mainCtrl.CreateUIProcess());
			}
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnQuitCb(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
		});
	}
}
