using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterEvaluateUITask(string _1) : UITask(typeof(CharacterEvaluateUITask).Name)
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

	public static CharacterEvaluateUITask StartTask(UIIntent _1, List<int> _1, Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CharacterEvaluateUITask).Name);
		uIIntentReturnable.SetParam("CharIds", _1);
		uIIntentReturnable.SetParam("cultivationAction", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is CharacterEvaluateUITask result))
		{
			Debug.LogError("start CharacterEvaluateUITask error! ");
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
			IStaticActor staticActor = m_playerContext.GamePlayer._0024ahD(item);
			if (staticActor != null)
			{
				ConfigDataCharacterShowInfo characterShowInfo = staticActor._0024mGd().GetCharacterShowInfo(staticActor._0024ReC());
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
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	public void UIController_OnClickActor(int _1)
	{
		Pause();
		bool flag = !BattleStaticVar.isTeamUpMode;
		CharacterEvaluateTipUITask.StartTask(m_currIntent, _1, flag ? m_cultivationClickAction : null);
	}

	private void OnCharCultivationClick(int _1)
	{
		BattleStaticVar.CultivationCharId = _1;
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
				PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: true));
			}
			List<int> classParam = uIIntentCustom.GetClassParam<List<int>>("CharIds");
			m_mainCtrl.UpdateView(classParam);
		}
	}
}
