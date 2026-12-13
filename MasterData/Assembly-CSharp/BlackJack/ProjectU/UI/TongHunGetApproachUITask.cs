using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class TongHunGetApproachUITask(string _1) : UITask(typeof(TongHunGetApproachUITask).Name)
{
	private TongHunGetApproachUIController m_mainCtrl;

	private UIIntent m_parentIntent;

	private ConfigDataSoulSuitInfo m_suitCnfInfo;

	private List<SoulItemInfo> m_totalItems;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TongHunGetApproachUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/TongHunGetApproachUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TongHunGetApproachUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TongHunGetApproachUIController"),
			m_ctrlName = "TongHunGetApproachUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static TongHunGetApproachUITask StartUITask(ConfigDataSoulSuitInfo _1, UIIntent _1, List<SoulItemInfo> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(TongHunGetApproachUITask).Name);
		uIIntentReturnable.SetParam("suitInfo", _1);
		uIIntentReturnable.SetParam("totalItems", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is TongHunGetApproachUITask result))
		{
			Debug.LogError("start TongHunGetApproachUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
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
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as TongHunGetApproachUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnBackCb);
			TongHunGetApproachUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnGetApproachClick = (Action<int>)Delegate.Combine(mainCtrl.EventOnGetApproachClick, new Action<int>(OnGetApproachClick));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			TongHunGetApproachUIController mainCtrl = m_mainCtrl;
			mainCtrl.EventOnGetApproachClick = (Action<int>)Delegate.Remove(mainCtrl.EventOnGetApproachClick, new Action<int>(OnGetApproachClick));
		}
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			if (m_currIntent is UIIntentReturnable uIIntentReturnable)
			{
				m_parentIntent = uIIntentReturnable.PrevTaskIntent;
				m_suitCnfInfo = uIIntentReturnable.GetClassParam<ConfigDataSoulSuitInfo>("suitInfo");
				m_totalItems = uIIntentReturnable.GetClassParam<List<SoulItemInfo>>("totalItems");
			}
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: true));
		}
		m_mainCtrl.UpdateView(m_suitCnfInfo, m_totalItems);
	}

	protected override void OnReconnectInitEnd()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
	}

	private void OnBackCb(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void OnGetApproachClick(int _1)
	{
		Pause();
		ItemGetApproachUITask.StartUITask(ItemType.ItemType_Soul, _1, m_currIntent, -1, () =>
		{
			UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(ItemGetApproachUITask).Name);
			if (uITaskBase != null && uITaskBase.CurrentIntent is UIIntentReturnable uIIntentReturnable)
			{
				uIIntentReturnable.PrevTaskIntent = m_parentIntent;
			}
		});
		if (UIManager.Instance.FindUITaskWithName(typeof(ItemGetApproachUITask).Name) is ItemGetApproachUITask itemGetApproachUITask)
		{
			itemGetApproachUITask.ReturnToPrevAfterClose = true;
		}
	}
}
