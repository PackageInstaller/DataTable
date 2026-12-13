using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class XianJianChallengeRewardUITask(string _1) : UITask(typeof(XianJianChallengeRewardUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "XianJianChallengeRewardU",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/XianJianQiXia_ABS/XianJianBossRewardPreviewUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XianJianChallengeRewardU",
			m_attachPath = "/",
			m_ctrlName = "XianJianChallengeRewardUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XianJianChallengeRewardUIController")
		}
	};

	private XianJianChallengeRewardUIController m_mainCtrl;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static XianJianChallengeRewardUITask StartUITask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XianJianChallengeRewardUITask).Name);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is XianJianChallengeRewardUITask result))
		{
			Debug.LogError("start XianJianChallengeRewardUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XianJianChallengeRewardUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackCb);
				m_mainCtrl.EventOnRewardCb += MainCtrlOnEventOnRewardCb;
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnRewardCb -= MainCtrlOnEventOnRewardCb;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView();
		XianJianChallengeUtils.SaveBossChanllengeScore2Local();
	}

	protected override void PostUpdateView()
	{
	}

	private void OnBackCb(UIControllerBase _1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void MainCtrlOnEventOnRewardCb(XJChallengeRewardItemUIController _1)
	{
	}

	private void InitIntent(UIIntentCustom _1)
	{
	}
}
