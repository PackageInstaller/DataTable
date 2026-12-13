using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class TurnTableGetRewardUITask(string _1) : UITask(_1)
{
	protected const string m_keyInstance = "UIState";

	protected const string m_keyItemList = "ItemList";

	protected const string m_keyCloseCallBack = "OnClose";

	protected string m_uistate;

	protected List<BagItem> m_itemList;

	protected Action m_onclose;

	protected TurnTableGetRewardUIController m_uiDetailCtrl;

	private readonly LayerDesc[] m_layerDescs = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "TurnTableGetRewardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/AcitivtyPrefab_ABS/WishRewardUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_ctrlDess = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "TurnTableGetRewardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.TurnTableGetRewardUIController"),
			m_ctrlName = "TurnTableGetRewardUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescs;

	protected override UIControllerDesc[] UICtrlDescArray => m_ctrlDess;

	public static void StartTask(string _1, List<BagItem> _1, Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(TurnTableGetRewardUITask).Name);
		uIIntentCustom.SetParam("UIState", _1);
		uIIntentCustom.SetParam("ItemList", _1);
		uIIntentCustom.SetParam("OnClose", _1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		GetPipeLineCtx();
		InitPipeline(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeline(_1);
		return base.OnResume(_1, _1);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_uiDetailCtrl = m_uiCtrlArray[0] as TurnTableGetRewardUIController;
		m_uiDetailCtrl.SetButtonClickListener("m_bgBtn", ClosePanel);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_uiDetailCtrl.SetToShowState(m_uistate);
		}
	}

	private void InitPipeline(UIIntent _1)
	{
		if (_1 != null && _1 is UIIntentCustom uIIntentCustom)
		{
			m_uistate = uIIntentCustom.GetClassParam<string>("UIState");
			m_itemList = uIIntentCustom.GetClassParam<List<BagItem>>("ItemList");
			m_onclose = uIIntentCustom.GetClassParam<Action>("OnClose");
		}
	}

	private void ClosePanel(UIControllerBase _1)
	{
		Stop();
		ShowRewardUITask.StartUITask(m_itemList, _1: false, m_onclose);
	}
}
