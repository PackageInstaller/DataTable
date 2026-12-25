using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class CaveRaidBuyUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CaveRaidBuyUILayer",
			m_layerResPath = ConstDefine.m_caveRaidBuyResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CaveRaidBuyUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CaveRaidBuyUIController"),
			m_ctrlName = "CaveRaidBuyUIController"
		}
	};

	private CaveRaidBuyUIController m_mainCtrl;

	private ItemInfoWithWeight m_config;

	private int m_index;

	private Action m_actionOnSuccess;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CaveRaidBuyUITask StartTask(ItemInfoWithWeight p1, int p2, Action p3)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CaveRaidBuyUITask).Name);
		uIIntentCustom.SetParam("index", p2);
		uIIntentCustom.SetParam("config", p1);
		uIIntentCustom.SetParam("actionOnSuccess", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is CaveRaidBuyUITask result))
		{
			Debug.LogError("start CaveRaidBuyUITask error! ");
			return null;
		}
		return result;
	}

	public CaveRaidBuyUITask(string p1)
		: base(p1)
	{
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
		m_index = p1.GetStructParam<int>("index");
		m_config = p1.GetClassParam<ItemInfoWithWeight>("config");
		m_actionOnSuccess = p1.GetClassParam<Action>("actionOnSuccess");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as CaveRaidBuyUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnConfirmBtnClicked = OnConfirmBtnClicked;
			m_mainCtrl.actionOnCloseBtnClicked = OnCloseBtnClicked;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.actionOnConfirmBtnClicked = null;
			m_mainCtrl.actionOnCloseBtnClicked = null;
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView(m_config, m_index);
	}

	private void OnConfirmBtnClicked()
	{
		new MountainShopBuyNetTask(m_index).Start(() =>
		{
			m_mainCtrl.PlayClose(() =>
			{
				Pause();
				NotifySuccess();
			});
		});
	}

	private void OnCloseBtnClicked()
	{
		m_mainCtrl.PlayClose(Pause);
	}

	private void NotifySuccess()
	{
		if (m_actionOnSuccess != null)
		{
			m_actionOnSuccess();
		}
	}
}
