using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class CharacterOverViewUITask(string _1) : UITask(_1)
{
	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterOverViewUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/HeroExbitionUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterOverViewUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterOverViewUIController"),
			m_ctrlName = "CharacterOverViewUIController"
		}
	};

	private CharacterOverViewUIController m_mainCtrl;

	private CharacterShowInfo m_characterShowInfo;

	private bool m_isFromList;

	private static float m_animTime;

	private static Vector2 m_bgSizeDelta;

	private static Vector2 m_bgScale;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterOverViewUITask StartUITask(CharacterShowInfo _1, bool _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CharacterOverViewUITask).Name);
		uIIntentCustom.SetParam("CharacterShowInfo", _1);
		uIIntentCustom.SetParam("isFromList", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as CharacterOverViewUITask;
	}

	public static void SetHeroOverViewUITaskParams(Vector2 _1, Vector2 _1, float _1 = 0f)
	{
		m_bgSizeDelta = _1;
		m_bgScale = _1;
		m_animTime = _1;
	}

	private void InitDataFromUIIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_characterShowInfo = uIIntentCustom.GetClassParam<CharacterShowInfo>("CharacterShowInfo");
			m_isFromList = uIIntentCustom.GetStructParam<bool>("isFromList");
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return base.IsNeedLoadDynamicRes();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_mainCtrl == null)
		{
			if (m_uiCtrlArray.Length != 0)
			{
				m_mainCtrl = m_uiCtrlArray[0] as CharacterOverViewUIController;
			}
			if (m_mainCtrl != null)
			{
				m_mainCtrl.EventOnUIHideButtonClick += HeroOverViewUIController_OnUIHideButtonClick;
			}
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnUIHideButtonClick -= HeroOverViewUIController_OnUIHideButtonClick;
			m_mainCtrl = null;
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitDataFromUIIntent(_1);
		return base.OnResume(_1, _1);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateShowPanelState(m_isFromList));
		}
		m_mainCtrl.SetUIParams(m_bgSizeDelta, m_bgScale, m_animTime);
		m_mainCtrl.UpdateViewInHeroOverView(m_characterShowInfo);
	}

	private void HeroOverViewUIController_OnUIHideButtonClick()
	{
		m_mainCtrl.m_dialogUICtrl.StopPerformace();
		m_mainCtrl.CleanCache();
		if (m_mainCtrl.IsVertical)
		{
			Pause();
			return;
		}
		PlayUIProcess(m_mainCtrl.CreateClosePanelState(m_isFromList), _1: true, delegate
		{
			Pause();
		});
	}
}
