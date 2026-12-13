using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterAssistInfoUITask(string _1) : UITask(typeof(CharacterAssistInfoUITask).Name)
{
	private CharacterAssistInfoUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterAssistInfoUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/ZhenFaPanelUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterAssistInfoUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterAssistInfoUIController"),
			m_ctrlName = "CharacterAssistInfoUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterAssistInfoUITask StartTask(UIIntent _1, int _1 = 0, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CharacterAssistInfoUITask).Name);
		uIIntentReturnable.SetParam("CharId", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) is CharacterAssistInfoUITask result))
		{
			Debug.LogError("start CharacterAssistInfoUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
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
		m_mainCtrl = m_uiCtrlArray[0] as CharacterAssistInfoUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose += OnClose;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose -= OnClose;
			m_mainCtrl = null;
		}
	}

	private void OnClose()
	{
		m_mainCtrl.CleanCache();
		Pause();
	}

	protected override void UpdateView()
	{
		if (!(m_currIntent is UIIntentCustom uIIntentCustom))
		{
			return;
		}
		int charId = uIIntentCustom.GetStructParam<int>("CharId");
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(), _1: true, delegate
			{
				m_mainCtrl.ResetToTop(charId);
			});
		}
		m_mainCtrl.UpdateView(charId);
	}

	protected override void PostUpdateView()
	{
	}
}
