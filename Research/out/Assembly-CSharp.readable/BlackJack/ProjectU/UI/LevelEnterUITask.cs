using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class LevelEnterUITask(string p1) : UITask(typeof(LevelEnterUITask).Name)
{
	private LevelEnterUIController m_mainCtrl;

	private EnterLevelInfo m_levelInfo;

	public Action<EnterLevelInfo> EnterBattleCb;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "LevelEnterUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/GodWeaponPrefab_ABS/GodWeaponPanelPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "LevelEnterUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.LevelEnterUIController"),
			m_ctrlName = "LevelEnterUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static LevelEnterUITask StartTask(EnterLevelInfo p1, Action<EnterLevelInfo> p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("LevelEnterUITask");
		uIIntentCustom.SetParam("EnterLevelInfo", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is LevelEnterUITask levelEnterUITask))
		{
			Debug.LogError("start LevelEnterUITask error! ");
			return null;
		}
		levelEnterUITask.EnterBattleCb = p2;
		return levelEnterUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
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
		return base.OnResume(p1, p2);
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as LevelEnterUIController;
			if (m_mainCtrl != null)
			{
				m_mainCtrl.SetButtonClickListener("m_attackButton", OnBattleButtonClick);
				m_mainCtrl.SetButtonClickListener("m_quitButton", OnQuitButtonClick);
			}
			UIUtility.SetLayerProperty(MainLayer, 50);
		}
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			m_levelInfo = uIIntentCustom.GetClassParam<EnterLevelInfo>("EnterLevelInfo");
			if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
			{
				PlayUIProcess(m_mainCtrl.CreateShowUIProcess());
			}
			m_mainCtrl.InitLevelInfo(m_levelInfo);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void OnBattleButtonClick(UIControllerBase p1)
	{
		if (EnterBattleCb != null)
		{
			EnterBattleCb(m_levelInfo);
		}
		EnterBattleCb = null;
		Stop();
	}

	private void OnQuitButtonClick(UIControllerBase p1)
	{
		Stop();
	}
}
