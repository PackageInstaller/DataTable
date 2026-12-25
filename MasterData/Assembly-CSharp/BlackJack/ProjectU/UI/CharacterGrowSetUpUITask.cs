using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterGrowSetUpUITask : UITask
{
	public Action EventOnClose;

	private CharacterGrowSetupUIController m_mainCtrl;

	private StaticActor m_staticActor;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterGrowSetupUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/HeroGrowSetupUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterGrowSetupUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterGrowSetupUIController"),
			m_ctrlName = "CharacterGrowSetupUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterGrowSetUpUITask StartTask(StaticActor p1, UIIntent p2, Action p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p2, typeof(CharacterGrowSetUpUITask).Name);
		uIIntentReturnable.SetParam("StaticActor", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is CharacterGrowSetUpUITask characterGrowSetUpUITask))
		{
			Debug.LogError("start CharacterGrowSetUpUITask error! ");
			return null;
		}
		characterGrowSetUpUITask.EventOnClose = p3;
		return characterGrowSetUpUITask;
	}

	public CharacterGrowSetUpUITask(string p1)
		: base(typeof(CharacterGrowSetUpUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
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
		InitDataFromUIIntent(p1);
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
		m_mainCtrl = m_uiCtrlArray[0] as CharacterGrowSetupUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_bGButton", OnCloseCb);
			m_mainCtrl.SetButtonClickListener("m_closeAllBtn", OnCloseAllBtnCb);
			m_mainCtrl.SetButtonClickListener("m_ignoreBtn", OnIgnoreBtnCb);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState());
		}
		m_mainCtrl.UpdateView(m_staticActor);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseCb(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Pause();
			if (EventOnClose != null)
			{
				EventOnClose();
			}
		});
	}

	private void OnCloseAllBtnCb(UIControllerBase p1)
	{
		CharacterUtil.ChangeCharRedPointAllBtnClose(!CharacterUtil.IsCharRedPointAllBtnClose());
		CharacterUtil.UpdateRedPointOfAllChars();
		m_mainCtrl.UpdateView(m_staticActor);
	}

	private void OnIgnoreBtnCb(UIControllerBase p1)
	{
		int p2 = m_staticActor._0024IJC();
		bool p3 = CharacterUtil.IsCharRedPointCloseByAllBtn(p2);
		CharacterUtil.ChangeCharacterRedPointAllBtnIgnoreId(p2, p3);
		CharacterUtil.UpdateShowRedPoint(m_staticActor);
		m_mainCtrl.UpdateView(m_staticActor);
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_staticActor = uIIntentCustom.GetClassParam<StaticActor>("StaticActor");
		}
		m_playerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_CharacterGrowSetUp);
	}
}
