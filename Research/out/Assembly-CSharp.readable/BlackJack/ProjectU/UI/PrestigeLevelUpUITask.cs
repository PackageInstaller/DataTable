using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class PrestigeLevelUpUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "PrestigeLevelUpUILayer",
			m_layerResPath = ConstDefine.m_prestigeLevelUpResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "PrestigeLevelUpUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.PrestigeLevelUpUIController"),
			m_ctrlName = "PrestigeLevelUpUIController"
		}
	};

	private PrestigeLevelUpUIController m_mainCtrl;

	private ConfigDataDistrictInfo m_districtInfo;

	private PrestigeLevel m_prePrestigeLevel;

	private PrestigeLevel m_curPrestigeLevel;

	private Action m_actionOnEnd;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static PrestigeLevelUpUITask StartTask(ConfigDataDistrictInfo p1, PrestigeLevel p2, PrestigeLevel p3, Action p4)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(PrestigeLevelUpUITask).Name);
		uIIntentCustom.SetParam("districtInfo", p1);
		uIIntentCustom.SetParam("prePrestigeLevel", p2);
		uIIntentCustom.SetParam("curPrestigeLevel", p3);
		uIIntentCustom.SetParam("actionOnEnd", p4);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is PrestigeLevelUpUITask result))
		{
			Debug.LogError("start PrestigeLevelUpUITask error! ");
			return null;
		}
		return result;
	}

	public PrestigeLevelUpUITask(string p1)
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
		m_districtInfo = p1.GetClassParam<ConfigDataDistrictInfo>("districtInfo");
		m_prePrestigeLevel = p1.GetStructParam<PrestigeLevel>("prePrestigeLevel");
		m_curPrestigeLevel = p1.GetStructParam<PrestigeLevel>("curPrestigeLevel");
		m_actionOnEnd = p1.GetClassParam<Action>("actionOnEnd");
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as PrestigeLevelUpUIController;
		if (m_mainCtrl != null)
		{
			PrestigeLevelUpUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnCloseEnd = (Action)Delegate.Combine(mainCtrl.actionOnCloseEnd, new Action(OnCloseEnd));
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			PrestigeLevelUpUIController mainCtrl = m_mainCtrl;
			mainCtrl.actionOnCloseEnd = (Action)Delegate.Remove(mainCtrl.actionOnCloseEnd, new Action(OnCloseEnd));
		}
		UnregisterListener();
	}

	private void RegisterListener()
	{
	}

	private void UnregisterListener()
	{
	}

	private void OnCloseEnd()
	{
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
		Pause();
	}

	protected override void UpdateView()
	{
		m_mainCtrl.UpdateView(m_districtInfo, m_prePrestigeLevel, m_curPrestigeLevel);
	}
}
