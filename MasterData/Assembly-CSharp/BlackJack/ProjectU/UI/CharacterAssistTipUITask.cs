using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterAssistTipUITask(string _1) : UITask(typeof(CharacterAssistTipUITask).Name)
{
	public enum CharacterAssistTip
	{
		Character,
		Condition
	}

	private CharacterAssistTipUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterAssistTipUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/HeroPrefab_ABS/ZhenFaTipsPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterAssistTipUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterAssistTipUIController"),
			m_ctrlName = "CharacterAssistInfoUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterAssistTipUITask StartTask(GameObject _1, int _1, ConfigDataBattleAssistActiveCondInfo _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CharacterAssistTipUITask).Name);
		uIIntentCustom.SetParam("charId", _1);
		uIIntentCustom.SetParam("ConfigDataBattleAssistActiveCondInfo", _1);
		uIIntentCustom.SetParam("GameObject", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is CharacterAssistTipUITask result))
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
		UIUtility.SetLayerProperty(MainLayer, 100);
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as CharacterAssistTipUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnBackButtonClick += SingleDetailUIControlle_OnBack;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnBackButtonClick -= SingleDetailUIControlle_OnBack;
			m_mainCtrl = null;
		}
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			int structParam = uIIntentCustom.GetStructParam<int>("charId");
			GameObject classParam = uIIntentCustom.GetClassParam<GameObject>("GameObject");
			ConfigDataBattleAssistActiveCondInfo classParam2 = uIIntentCustom.GetClassParam<ConfigDataBattleAssistActiveCondInfo>("ConfigDataBattleAssistActiveCondInfo");
			m_mainCtrl.ShowInfo(classParam, structParam, classParam2);
			if (structParam != 0 || (classParam2 != null && classParam2.ActiveCondType == BattleAssistActiveCondType.BattleAssistActiveCondType_SpecifiedCharacter))
			{
				PlayUIProcess(m_mainCtrl.CreateTip1State());
			}
			else
			{
				PlayUIProcess(m_mainCtrl.CreateTip2State());
			}
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void SingleDetailUIControlle_OnBack()
	{
		Pause();
	}
}
