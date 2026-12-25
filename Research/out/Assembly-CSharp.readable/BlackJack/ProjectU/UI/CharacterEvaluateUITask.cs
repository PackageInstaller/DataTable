using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterEvaluateUITask(string p1) : UITask(typeof(CharacterEvaluateUITask).Name)
{
	private CharacterEvaluateUIController m_mainCtrl;

	private Action m_cultivationClickAction;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterEvaluateUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/HeroRateUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterEvaluateUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterEvaluateUIController"),
			m_ctrlName = "CharacterEvaluateUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterEvaluateUITask StartTask(UIIntent p1, List<int> p2, Action p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CharacterEvaluateUITask).Name);
		uIIntentReturnable.SetParam("CharIds", p2);
		uIIntentReturnable.SetParam("cultivationAction", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is CharacterEvaluateUITask result))
		{
			Debug.LogError("start CharacterEvaluateUITask error! ");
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
		if (!(m_currIntent is UIIntentCustom))
		{
			return false;
		}
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (int item in (m_currIntent as UIIntentCustom).GetClassParam<List<int>>("CharIds"))
		{
			IStaticActor staticActor = m_playerContext.GamePlayer._0024snD(item);
			if (staticActor != null)
			{
				ConfigDataCharacterShowInfo characterShowInfo = staticActor._0024Qmd().GetCharacterShowInfo(staticActor._0024JJC());
				list.Add(characterShowInfo.EyesImage);
			}
		}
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
		m_mainCtrl = m_uiCtrlArray[0] as CharacterEvaluateUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose += UIController_OnClose;
			m_mainCtrl.EventOnClickActor += UIController_OnClickActor;
			m_mainCtrl.EventOnActorGrowup += OnCharCultivationClick;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnClose -= UIController_OnClose;
			m_mainCtrl.EventOnClickActor -= UIController_OnClickActor;
			m_mainCtrl.EventOnActorGrowup -= OnCharCultivationClick;
		}
	}

	public void UIController_OnClose()
	{
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Stop();
		});
	}

	public void UIController_OnClickActor(int p1)
	{
		Pause();
		bool flag = !BattleStaticVar.isTeamUpMode;
		CharacterEvaluateTipUITask.StartTask(m_currIntent, p1, flag ? m_cultivationClickAction : null);
	}

	private void OnCharCultivationClick(int p1)
	{
		BattleStaticVar.CultivationCharId = p1;
		if (m_cultivationClickAction != null)
		{
			m_cultivationClickAction();
		}
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: true));
			}
			List<int> classParam = uIIntentCustom.GetClassParam<List<int>>("CharIds");
			m_mainCtrl.UpdateView(classParam);
		}
	}
}
