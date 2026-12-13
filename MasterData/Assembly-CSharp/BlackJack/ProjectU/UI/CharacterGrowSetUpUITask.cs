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

	public static CharacterGrowSetUpUITask StartTask(StaticActor _1, UIIntent _1, Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CharacterGrowSetUpUITask).Name);
		uIIntentReturnable.SetParam("StaticActor", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is CharacterGrowSetUpUITask characterGrowSetUpUITask))
		{
			Debug.LogError("start CharacterGrowSetUpUITask error! ");
			return null;
		}
		characterGrowSetUpUITask.EventOnClose = _1;
		return characterGrowSetUpUITask;
	}

	public CharacterGrowSetUpUITask(string _1)
		: base(typeof(CharacterGrowSetUpUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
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
		InitDataFromUIIntent(_1);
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

	private void OnCloseCb(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateShowPanelState(_1: false), _1: true, delegate
		{
			Pause();
			if (EventOnClose != null)
			{
				EventOnClose();
			}
		});
	}

	private void OnCloseAllBtnCb(UIControllerBase _1)
	{
		CharacterUtil.ChangeCharRedPointAllBtnClose(!CharacterUtil.IsCharRedPointAllBtnClose());
		CharacterUtil.UpdateRedPointOfAllChars();
		m_mainCtrl.UpdateView(m_staticActor);
	}

	private void OnIgnoreBtnCb(UIControllerBase _1)
	{
		int num = m_staticActor._0024QeC();
		bool flag = CharacterUtil.IsCharRedPointCloseByAllBtn(num);
		CharacterUtil.ChangeCharacterRedPointAllBtnIgnoreId(num, flag);
		CharacterUtil.UpdateShowRedPoint(m_staticActor);
		m_mainCtrl.UpdateView(m_staticActor);
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_staticActor = uIIntentCustom.GetClassParam<StaticActor>("StaticActor");
		}
		m_playerContext.GamePlayer._0024NUd(GameFunctionType.GameFunctionType_CharacterGrowSetUp);
	}
}
