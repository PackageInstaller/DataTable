using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class DelegateDispatchStartUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "DelegateDispatchStartUILayer",
			m_layerResPath = ConstDefine.m_delegateDispatchStartResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "DelegateDispatchStartUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.DelegateDispatchStartUIController"),
			m_ctrlName = "DelegateDispatchStartUIController"
		}
	};

	private DelegateDispatchStartUIController m_mainCtrl;

	private DistrictType m_districtType;

	private int m_leaderId;

	private IList<int> m_memberIds;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static DelegateDispatchStartUITask StartTask(UIIntent p1, DistrictType p2, int p3, IList<int> p4)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(DelegateDispatchStartUITask).Name);
		uIIntentReturnable.SetParam("leaderId", p3);
		uIIntentReturnable.SetParam("memberIds", p4);
		uIIntentReturnable.SetParam("districtType", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is DelegateDispatchStartUITask result))
		{
			Debug.LogError("start DelegateDispatchStartUITask error! ");
			return null;
		}
		return result;
	}

	public DelegateDispatchStartUITask(string p1)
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
		m_districtType = p1.GetStructParam<DistrictType>("districtType");
		m_leaderId = p1.GetStructParam<int>("leaderId");
		m_memberIds = p1.GetClassParam<IList<int>>("memberIds");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as DelegateDispatchStartUIController;
		if (m_mainCtrl != null)
		{
			DelegateDispatchStartUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnEnd = (Action)Delegate.Combine(mainCtrl.actionOnEnd, new Action(OnShowEnd));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			DelegateDispatchStartUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnEnd = (Action)Delegate.Remove(mainCtrl.actionOnEnd, new Action(OnShowEnd));
		}
	}

	private void OnShowEnd()
	{
		m_mainCtrl.ClearActorWraps();
		ResourceManager.Instance.UnloadUnusedAssets();
		Pause();
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView(m_districtType, m_leaderId, m_memberIds);
	}
}
