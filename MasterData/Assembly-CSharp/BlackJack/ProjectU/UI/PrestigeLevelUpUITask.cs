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

	public static PrestigeLevelUpUITask StartTask(ConfigDataDistrictInfo _1, PrestigeLevel _1, PrestigeLevel _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(PrestigeLevelUpUITask).Name);
		uIIntentCustom.SetParam("districtInfo", _1);
		uIIntentCustom.SetParam("prePrestigeLevel", _1);
		uIIntentCustom.SetParam("curPrestigeLevel", _1);
		uIIntentCustom.SetParam("actionOnEnd", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is PrestigeLevelUpUITask result))
		{
			Debug.LogError("start PrestigeLevelUpUITask error! ");
			return null;
		}
		return result;
	}

	public PrestigeLevelUpUITask(string _1)
		: base(_1)
	{
		RegisterListener();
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
		m_districtInfo = _1.GetClassParam<ConfigDataDistrictInfo>("districtInfo");
		m_prePrestigeLevel = _1.GetStructParam<PrestigeLevel>("prePrestigeLevel");
		m_curPrestigeLevel = _1.GetStructParam<PrestigeLevel>("curPrestigeLevel");
		m_actionOnEnd = _1.GetClassParam<Action>("actionOnEnd");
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
