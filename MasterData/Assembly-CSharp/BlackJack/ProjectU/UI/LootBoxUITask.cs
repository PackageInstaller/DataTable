using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class LootBoxUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "LootBoxUILayer",
			m_layerResPath = ConstDefine.m_lootBoxResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "LootBoxUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LootBoxUIController"),
			m_ctrlName = "LootBoxUIController"
		}
	};

	private Action m_actionOnFinished;

	private LootBoxUIController m_ctrl;

	private List<ItemInfo> m_showItems;

	private List<BagItem> m_bagItemBases;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void Show(List<ItemInfo> _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(LootBoxUITask).Name);
		uIIntentCustom.SetParam("ItemShowInfo", _1);
		uIIntentCustom.SetParam("ActionOnFinished", _1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	public static void Show(List<BagItem> _1, Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(LootBoxUITask).Name);
		uIIntentCustom.SetParam("BagItemBase", _1);
		uIIntentCustom.SetParam("ActionOnFinished", _1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	public LootBoxUITask(string _1)
		: base(_1)
	{
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		UIUtility.SetLayerProperty(MainLayer, 150);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = m_uiCtrlArray[0] as LootBoxUIController;
		if (m_ctrl != null)
		{
			LootBoxUIController ctrl = m_ctrl;
			ctrl.actionOnReturnBtnClicked = (Action)Delegate.Combine(ctrl.actionOnReturnBtnClicked, new Action(OnReturnBtnClicked));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_ctrl != null)
		{
			LootBoxUIController ctrl = m_ctrl;
			ctrl.actionOnReturnBtnClicked = (Action)Delegate.Remove(ctrl.actionOnReturnBtnClicked, new Action(OnReturnBtnClicked));
		}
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
		m_showItems = _1.GetClassParam<List<ItemInfo>>("ItemShowInfo");
		m_bagItemBases = _1.GetClassParam<List<BagItem>>("BagItemBase");
		m_actionOnFinished = _1.GetClassParam<Action>("ActionOnFinished");
	}

	private void OnReturnBtnClicked()
	{
		Stop();
		if (m_actionOnFinished != null)
		{
			m_actionOnFinished();
			m_actionOnFinished = null;
		}
	}

	protected override void UpdateView()
	{
		if (m_showItems != null)
		{
			m_ctrl.UpdateView(m_showItems);
		}
		else if (m_bagItemBases != null)
		{
			m_ctrl.UpdateView(m_bagItemBases);
		}
	}
}
