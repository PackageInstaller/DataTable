using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class AppointAddTicketUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "AppointAddTicketUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodDelegatePrefab_ABS/AddFrequencyUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "AppointAddTicketUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.AppointAddTicketUIController"),
			m_ctrlName = "AppointAddTicketUIController"
		}
	};

	private AppointAddTicketUIController m_mainCtrl;

	private List<AddTicketContext> m_contexts;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static AppointAddTicketUITask StartTask(List<AddTicketContext> _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(AppointAddTicketUITask).Name);
		uIIntentCustom.SetParam("context", _1);
		AppointAddTicketUITask obj = UIManager.Instance.StartUITask(uIIntentCustom, true) as AppointAddTicketUITask;
		if (obj == null)
		{
			Debug.LogError("start AppointAddTicketUITask error! ");
		}
		return obj;
	}

	public AppointAddTicketUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_contexts = _1.GetClassParam<List<AddTicketContext>>("context");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as AppointAddTicketUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = OnCloseBtnClicked;
			m_mainCtrl.m_leftCtrl.actionOnAddBtnClicked = OnAddBtnClicked;
			m_mainCtrl.m_rightCtrl.actionOnAddBtnClicked = OnAddBtnClicked;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnCloseBtnClicked = null;
			m_mainCtrl.m_leftCtrl.actionOnAddBtnClicked = null;
			m_mainCtrl.m_rightCtrl.actionOnAddBtnClicked = null;
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 90);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.PlayShow();
		}
		m_mainCtrl.UpdateView(m_contexts);
	}

	private void OnAddBtnClicked(AddTicketContext _1)
	{
		ItemUseNetTask netTask = new ItemUseNetTask(_1.itemId, ItemType.ItemType_Item, _1.needItemCount);
		netTask.EventOnStop += delegate
		{
			if (!netTask.IsNetworkError && netTask.Result == 0)
			{
				Singleton<EventManager>.Instance._0024RNb(EventID.Appoint_SetUseDailyRewardTimes);
				m_mainCtrl.PlayClose(Pause);
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(netTask.Result);
			}
		};
		netTask.Start();
	}

	private void OnCloseBtnClicked()
	{
		m_mainCtrl.PlayClose(Pause);
	}
}
