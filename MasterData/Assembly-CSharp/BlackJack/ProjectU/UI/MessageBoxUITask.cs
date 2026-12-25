using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class MessageBoxUITask(string p1) : UITask(p1)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MessageBoxUILayer",
			m_layerResPath = ConstDefine.m_messageBoxResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MessageBoxUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MessageBoxUIController"),
			m_ctrlName = "MessageBoxUIController"
		}
	};

	private MessageBoxUIController m_ctrl;

	private MessageBoxParam m_param;

	private int m_id;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public int id => m_id;

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		GetParamFormIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		GetParamFormIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	private void GetParamFormIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_param = p1.GetClassParam<MessageBoxParam>("Param");
			p1.SetParam("Param", null);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = m_uiCtrlArray[0] as MessageBoxUIController;
		if (m_ctrl != null)
		{
			MessageBoxUIController ctrl = m_ctrl;
			ctrl.actionOnEnd = (Action)Delegate.Combine(ctrl.actionOnEnd, new Action(OnMsgBoxCtrlEnd));
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		if (m_param.messageBoxType == MessageBoxType.Normal)
		{
			UIUtility.SetLayerProperty(MainLayer, 150);
		}
		else if (m_param.messageBoxType == MessageBoxType.System)
		{
			UIUtility.SetLayerProperty(MainLayer, 255);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_ctrl != null)
		{
			MessageBoxUIController ctrl = m_ctrl;
			ctrl.actionOnEnd = (Action)Delegate.Remove(ctrl.actionOnEnd, new Action(OnMsgBoxCtrlEnd));
		}
	}

	private void OnMsgBoxCtrlEnd()
	{
		m_ctrl.Close(Pause);
	}

	protected override void UpdateView()
	{
		if (m_param != null)
		{
			m_ctrl.Show(m_param);
			m_id = m_param.id;
			m_param = null;
		}
	}
}
