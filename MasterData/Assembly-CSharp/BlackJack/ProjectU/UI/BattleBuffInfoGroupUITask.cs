using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleBuffInfoGroupUITask : UITaskBase
{
	private List<Buf> m_buffList;

	private bool m_isDown;

	private BattleBuffInfoGroupUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BuffInfoPrefab",
			m_layerResPath = ConstDefine.m_buffInfoUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BuffInfoPrefab",
			m_attachPath = "./",
			m_ctrlName = "BattleBuffInfoGroupUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleBuffInfoGroupUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void ShowBuffList(List<Buf> p1, bool p2 = true)
	{
		if (p1 != null)
		{
			UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BattleBuffInfoGroupUITask).Name);
			uIIntentCustom.SetParam("BuffList", p1);
			uIIntentCustom.SetParam("isDown", p2);
			UIManager.Instance.StartUITask(uIIntentCustom, p2: true);
		}
	}

	public BattleBuffInfoGroupUITask(string p1)
		: base(p1)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BattleBuffInfoGroupUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.eventOnReturnBtnClick += OnReturnBtnClick;
			}
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		UIUtility.SetLayerProperty(MainLayer, 100);
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.eventOnReturnBtnClick -= OnReturnBtnClick;
			m_mainCtrl = null;
		}
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_buffList = uIIntentCustom.GetClassParam<List<Buf>>("BuffList");
			m_isDown = uIIntentCustom.GetStructParam<bool>("isDown");
		}
	}

	private void OnReturnBtnClick()
	{
		Stop();
	}

	protected override void UpdateView()
	{
		m_mainCtrl.ShowBuffList(m_buffList, m_isDown);
	}
}
