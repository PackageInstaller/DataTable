using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MessageTipBoxUITask(string _1) : UITask(typeof(MessageTipBoxUITask).Name)
{
	private string m_title;

	private string m_content;

	private DateTime m_endTime;

	private Action m_actionOnClose;

	private MessageTipBoxUIController m_messageTipBoxUICtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MessageTipBoxUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TopArenaPrefab_ABS/PointsUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MessageTipBoxUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MessageTipBoxUIController"),
			m_ctrlName = "MessageTipBoxUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static MessageTipBoxUITask StartUITask(string _1, string _1, DateTime _1, Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(MessageTipBoxUITask).Name);
		uIIntentCustom.SetParam("Title", _1);
		uIIntentCustom.SetParam("Content", _1);
		uIIntentCustom.SetParam("EndTime", _1);
		uIIntentCustom.SetParam("ActionOnClose", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as MessageTipBoxUITask;
	}

	private void ExtractParam(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_title = _1.GetClassParam<string>("Title");
			m_content = _1.GetClassParam<string>("Content");
			m_endTime = _1.GetStructParam<DateTime>("EndTime");
			m_actionOnClose = _1.GetClassParam<Action>("ActionOnClose");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractParam(_1 as UIIntentCustom);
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
		ExtractParam(_1 as UIIntentCustom);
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
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_messageTipBoxUICtrl = m_uiCtrlArray[0] as MessageTipBoxUIController;
		if (m_messageTipBoxUICtrl != null)
		{
			m_messageTipBoxUICtrl.ActionOnClose = OnCloseBtnClick;
		}
	}

	protected override void UpdateView()
	{
		m_messageTipBoxUICtrl.ShowUI(m_title, m_content, m_endTime);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnCloseBtnClick()
	{
		if (m_actionOnClose != null)
		{
			m_actionOnClose();
		}
		Stop();
	}
}
