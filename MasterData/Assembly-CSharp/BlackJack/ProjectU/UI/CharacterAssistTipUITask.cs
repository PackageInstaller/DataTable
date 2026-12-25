using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterAssistTipUITask(string p1) : UITask(typeof(CharacterAssistTipUITask).Name)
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

	public static CharacterAssistTipUITask StartTask(GameObject p1, int p2, ConfigDataBattleAssistActiveCondInfo p3)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CharacterAssistTipUITask).Name);
		uIIntentCustom.SetParam("charId", p2);
		uIIntentCustom.SetParam("ConfigDataBattleAssistActiveCondInfo", p3);
		uIIntentCustom.SetParam("GameObject", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is CharacterAssistTipUITask result))
		{
			Debug.LogError("start CharacterAssistInfoUITask error! ");
			return null;
		}
		return result;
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
