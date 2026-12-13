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

	public static CaveRaidBuyUITask StartTask(ItemInfoWithWeight _1, int _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CaveRaidBuyUITask).Name);
		uIIntentCustom.SetParam("index", _1);
		uIIntentCustom.SetParam("config", _1);
		uIIntentCustom.SetParam("actionOnSuccess", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is CaveRaidBuyUITask result))
		{
			Debug.LogError("start CaveRaidBuyUITask error! ");
			return null;
		}
		return result;
	}

	public CaveRaidBuyUITask(string _1)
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
		m_index = _1.GetStructParam<int>("index");
		m_config = _1.GetClassParam<ItemInfoWithWeight>("config");
		m_actionOnSuccess = _1.GetClassParam<Action>("actionOnSuccess");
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
