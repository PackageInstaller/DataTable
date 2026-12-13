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

	public static DelegateDispatchStartUITask StartTask(UIIntent _1, DistrictType _1, int _1, IList<int> _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(DelegateDispatchStartUITask).Name);
		uIIntentReturnable.SetParam("leaderId", _1);
		uIIntentReturnable.SetParam("memberIds", _1);
		uIIntentReturnable.SetParam("districtType", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is DelegateDispatchStartUITask result))
		{
			Debug.LogError("start DelegateDispatchStartUITask error! ");
			return null;
		}
		return result;
	}

	public DelegateDispatchStartUITask(string _1)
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
		m_districtType = _1.GetStructParam<DistrictType>("districtType");
		m_leaderId = _1.GetStructParam<int>("leaderId");
		m_memberIds = _1.GetClassParam<IList<int>>("memberIds");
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
