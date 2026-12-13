using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CampDiaryLevelUpUITask(string _1) : UITask(typeof(CampDiaryLevelUpUITask).Name)
{
	private List<BagItem> m_bagItems = new List<BagItem>();

	private CampDiaryLevelUpUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CampDiaryLevelUpUILayer",
			m_layerResPath = ConstDefine.m_diaryLevelUpUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CampDiaryLevelUpUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CampDiaryLevelUpUIController"),
			m_ctrlName = "CampDiaryLevelUpUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CampDiaryLevelUpUITask StartUITask(List<BagItem> _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CampDiaryLevelUpUITask).Name);
		uIIntentCustom.SetParam("BagItem", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is CampDiaryLevelUpUITask result))
		{
			Debug.LogError("start CampDiaryLevelUpUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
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
		InitFromIntent(_1);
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
		return true;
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
			m_mainCtrl = m_uiCtrlArray[0] as CampDiaryLevelUpUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnClose += LevelUp_OnCloseCb;
			}
		}
	}

	private void LevelUp_OnCloseCb()
	{
		if (m_bagItems.Count > 0)
		{
			ShowRewardUITask.StartUITask(m_bagItems);
		}
		Stop();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		m_mainCtrl.ShowView();
	}

	protected override void PostUpdateView()
	{
	}

	private void InitFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_bagItems = uIIntentCustom.GetClassParam<List<BagItem>>("BagItem");
		}
	}
}
