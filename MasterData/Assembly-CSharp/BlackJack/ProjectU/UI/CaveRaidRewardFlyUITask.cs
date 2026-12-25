using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CaveRaidRewardFlyUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CaveRaidRewardFlyUILayer",
			m_layerResPath = ConstDefine.m_caveRaidRewardFlyResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidRewardFlyUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidRewardFlyUIController"),
			m_ctrlName = "CaveRaidRewardFlyUIController"
		}
	};

	private CaveRaidRewardFlyUIController m_mainCtrl;

	private List<BagItem> m_itemList;

	private Action m_actionOnAllEnd;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CaveRaidRewardFlyUITask StartTask(List<BagItem> p1, Action p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CaveRaidRewardFlyUITask).Name);
		uIIntentCustom.SetParam("itemList", p1);
		uIIntentCustom.SetParam("actionOnAllEnd", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is CaveRaidRewardFlyUITask result))
		{
			Debug.LogError("start CaveRaidRewardFlyUITask error! ");
			return null;
		}
		return result;
	}

	public CaveRaidRewardFlyUITask(string p1)
		: base(p1)
	{
		RegisterListener();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_itemList = p1.GetClassParam<List<BagItem>>("itemList");
		m_actionOnAllEnd = p1.GetClassParam<Action>("actionOnAllEnd");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CaveRaidRewardFlyUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnEnd = OnMainEnd;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnEnd = null;
		}
		UnregisterListener();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	private void RegisterListener()
	{
	}

	private void UnregisterListener()
	{
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView(m_itemList);
	}

	private void OnMainEnd()
	{
		if (m_actionOnAllEnd != null)
		{
			m_actionOnAllEnd();
		}
		Stop();
	}
}
