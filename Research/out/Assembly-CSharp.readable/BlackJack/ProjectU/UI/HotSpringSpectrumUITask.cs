using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class HotSpringSpectrumUITask(string p1) : UITask(typeof(HotSpringSpectrumUITask).Name)
{
	private List<ShowRewardListInfo> m_confInfo;

	private string m_pageTitle;

	private HotSpringSpectrumUIController m_mainCtrl;

	public Action m_endAction;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HotSpringSpectrumUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SpringFestival2025Prefab_ABS/SpringFestival2025WenQuanPuUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HotSpringSpectrumUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HotSpringSpectrumUIController"),
			m_ctrlName = "HotSpringSpectrumUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HotSpringSpectrumUITask StartUITask(UIIntent p1, List<ShowRewardListInfo> p2, string p3, Action p4 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(HotSpringSpectrumUITask).Name);
		uIIntentReturnable.SetParam("ShowRewardListInfo", p2);
		uIIntentReturnable.SetParam("PageTitle", p3);
		HotSpringSpectrumUITask hotSpringSpectrumUITask = UIManager.Instance.StartUITask(uIIntentReturnable) as HotSpringSpectrumUITask;
		if (hotSpringSpectrumUITask != null)
		{
			hotSpringSpectrumUITask.m_endAction = p4;
		}
		return hotSpringSpectrumUITask;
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
			m_mainCtrl.SetButtonClickListener("m_coveredButton", null);
		}
		Singleton<EventManager>.Instance._0024Yob(EventID.SpringFestival_SpringValueUpdate, OnRefresh);
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as HotSpringSpectrumUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCoveredButtonClick);
			m_mainCtrl.EventOnItemClick = OnItemClick;
		}
		Singleton<EventManager>.Instance._0024wob(EventID.SpringFestival_SpringValueUpdate, OnRefresh);
	}

	protected void OnRefresh()
	{
		if (State == TaskState.Running)
		{
			StartUpdatePipeLine();
		}
	}

	private void OnItemClick(HotSpringSpectrumItemUICtrl p1)
	{
		ShowRewardListInfo info = p1.m_info;
		bool flag = FestivalSpUtils.CanReceiveReward(out var _);
		ILBSpringFestivalOperationalBase festivalInfo = FestivalUtility.GetFestivalInfo();
		if (!flag || festivalInfo._0024hKe() != info.m_level)
		{
			CommonUITask.Instance.ShowItemDescView(info.m_showItems.get_Item(0).m_type, info.m_showItems.get_Item(0).m_itemId, p1.gameObject);
		}
		else
		{
			UIUtility.FindUITaskWithType<FestivalSpUITask>()?.StartReceiveReward();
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
		m_mainCtrl.UpdatePanel(m_confInfo);
	}

	private void OnConfirmButtonClick(UIControllerBase p1)
	{
	}

	private void OnCoveredButtonClick(UIControllerBase p1)
	{
		m_mainCtrl.m_page = 0;
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (m_endAction != null)
			{
				m_endAction();
			}
			m_endAction = null;
		});
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_confInfo = uIIntentCustom.GetClassParam<List<ShowRewardListInfo>>("ShowRewardListInfo");
			m_pageTitle = uIIntentCustom.GetClassParam<string>("PageTitle");
		}
	}
}
