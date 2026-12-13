using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterEvaluateTipUITask(string _1) : UITask(typeof(CharacterEvaluateTipUITask).Name)
{
	private CharacterEvaluateTipUIController m_mainCtrl;

	private Action m_cultivationClickAction;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterEvaluateTipUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/HeroRateDetailUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterEvaluateTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterEvaluateTipUIController"),
			m_ctrlName = "CharacterEvaluateTipUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterEvaluateTipUITask StartTask(UIIntent _1, int _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CharacterEvaluateTipUITask).Name);
		uIIntentReturnable.SetParam("CharId", _1);
		uIIntentReturnable.SetParam("cultivationAction", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is CharacterEvaluateTipUITask result))
		{
			Debug.LogError("start CharacterEvaluateTipUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalysisParams(_1);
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
		AnalysisParams(_1);
		return base.OnResume(_1, _1);
	}

	private void AnalysisParams(UIIntent _1)
	{
		UIIntentCustom uIIntentCustom = _1 as UIIntentCustom;
		m_cultivationClickAction = uIIntentCustom.GetClassParam<Action>("cultivationAction");
		uIIntentCustom.RemoveParam("cultivationAction");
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
		m_mainCtrl = m_uiCtrlArray[0] as CharacterEvaluateTipUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose += CharacterEvaluateTipUIController_OnClose;
			m_mainCtrl.EventOnGoGrowup += OnCharCultivationClick;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose -= CharacterEvaluateTipUIController_OnClose;
			m_mainCtrl.EventOnGoGrowup -= OnCharCultivationClick;
		}
	}

	private void CharacterEvaluateTipUIController_OnClose()
	{
		Pause();
		ReturnPrevUITask();
	}

	private void OnCharCultivationClick()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			BattleStaticVar.CultivationCharId = uIIntentCustom.GetStructParam<int>("CharId");
			if (m_cultivationClickAction != null)
			{
				m_cultivationClickAction();
			}
		}
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			int structParam = uIIntentCustom.GetStructParam<int>("CharId");
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: true));
			}
			m_mainCtrl.UpdateView(structParam);
			m_mainCtrl.m_goGrowupBtn.SetActiveSafely(m_cultivationClickAction != null);
		}
	}
}
