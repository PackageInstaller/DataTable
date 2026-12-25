using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterSkinUnLockUITask : UITask
{
	private CharacterSkinUnLockUIController m_skinUnLockCtrl;

	private ConfigDataCharacterSkinInfo m_skinConf;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterSkinUnLockInfoLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/HeroSkinUnlockSuccessUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterSkinUnLockInfoLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterSkinUnLockUIController"),
			m_ctrlName = "CharacterSkinUnLockUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterSkinUnLockUITask StartTask(ConfigDataCharacterSkinInfo p1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(null, typeof(CharacterSkinUnLockUITask).Name);
		uIIntentReturnable.SetParam("ConfigDataCharacterSkinInfo", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is CharacterSkinUnLockUITask result))
		{
			Debug.LogError("start CharacterSkinUnLockUITask error! ");
			return null;
		}
		return result;
	}

	public CharacterSkinUnLockUITask(string p1)
		: base(typeof(CharacterSkinUnLockUITask).Name)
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
		m_skinUnLockCtrl = m_uiCtrlArray[0] as CharacterSkinUnLockUIController;
		if (m_skinUnLockCtrl != null)
		{
			m_skinUnLockCtrl.SetButtonClickListener("m_unlockClickButton", OnCloseCb);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_skinUnLockCtrl.CreateShowPanelState());
		}
		m_skinUnLockCtrl.ShowSuccessPanel(m_skinConf);
	}

	protected override void PostUpdateView()
	{
	}

	private void OnCloseCb(UIControllerBase p1)
	{
		PlayUIProcess(m_skinUnLockCtrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_skinConf = uIIntentCustom.GetClassParam<ConfigDataCharacterSkinInfo>("ConfigDataCharacterSkinInfo");
		}
		m_playerContext.GamePlayer._0024ZaD(GameFunctionType.GameFunctionType_CharacterGrowSetUp);
	}
}
