using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class FunctionAchUITask(string _1) : UITask(typeof(FunctionAchUITask).Name)
{
	private FunctionAchTipUIController m_mainCtrl;

	private NotificationMessage m_notificationMessage;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "FunctionAchTipUI",
			m_layerResPath = ConstDefine.m_functionAchUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "FunctionAchTipUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.FunctionAchTipUIController"),
			m_ctrlName = "FunctionAchTipUIController"
		}
	};

	private Action m_actionOnEnd;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static FunctionAchUITask StartUITask(NotificationMessage _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(FunctionAchUITask).Name);
		uIIntentCustom.SetParam("NotificationMessage", _1);
		uIIntentCustom.SetParam("ActionOnEnd", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is FunctionAchUITask result))
		{
			Debug.LogError("start FunctionAchUITask error! ");
			return null;
		}
		return result;
	}

	public static bool IsActive()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(FunctionAchUITask).Name);
		if (uITaskBase == null)
		{
			return false;
		}
		return uITaskBase.State == TaskState.Running;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1 as UIIntentCustom);
		GetPipeLineCtx().m_blockGlobalUIInput = false;
		m_isInTaskPool = false;
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1 as UIIntentCustom);
		GetPipeLineCtx().m_blockGlobalUIInput = false;
		return base.OnResume(_1, _1);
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
		m_mainCtrl = m_uiCtrlArray[0] as FunctionAchTipUIController;
		if (m_mainCtrl != null)
		{
			UIUtility.SetLayerProperty(MainLayer, 151);
			m_mainCtrl.OnEndAction += OnShowEnd;
		}
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView(m_notificationMessage);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnShowEnd()
	{
		if (Singleton<FunctionAchTipManager>.Instance.GetMessagesList().Count == 0)
		{
			Pause();
			return;
		}
		m_notificationMessage = Singleton<FunctionAchTipManager>.Instance.GetMessagesList().get_Item(0);
		UpdateView();
		Singleton<FunctionAchTipManager>.Instance.RemoveIndexMessageList(0);
	}

	private void InitFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_notificationMessage = uIIntentCustom.GetClassParam<NotificationMessage>("NotificationMessage");
			m_actionOnEnd = uIIntentCustom.GetClassParam<Action>("ActionOnEnd");
		}
	}
}
