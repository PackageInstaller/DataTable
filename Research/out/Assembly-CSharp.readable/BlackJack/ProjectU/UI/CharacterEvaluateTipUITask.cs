using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterEvaluateTipUITask(string p1) : UITask(typeof(CharacterEvaluateTipUITask).Name)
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

	public static CharacterEvaluateTipUITask StartTask(UIIntent p1, int p2, Action p3 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CharacterEvaluateTipUITask).Name);
		uIIntentReturnable.SetParam("CharId", p2);
		uIIntentReturnable.SetParam("cultivationAction", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is CharacterEvaluateTipUITask result))
		{
			Debug.LogError("start CharacterEvaluateTipUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalysisParams(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalysisParams(p1);
		return base.OnResume(p1, p2);
	}

	private void AnalysisParams(UIIntent p1)
	{
		UIIntentCustom uIIntentCustom = p1 as UIIntentCustom;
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
				PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: true));
			}
			m_mainCtrl.UpdateView(structParam);
			m_mainCtrl.m_goGrowupBtn.SetActiveSafely(m_cultivationClickAction != null);
		}
	}
}
