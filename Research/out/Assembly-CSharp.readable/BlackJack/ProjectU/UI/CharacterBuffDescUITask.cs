using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class CharacterBuffDescUITask(string p1) : UITask(typeof(CharacterBuffDescUITask).Name)
{
	public enum CharacterAssistTip
	{
		Character,
		Condition
	}

	private CharacterBuffDescUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CharacterBuffDescUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/BlessingUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CharacterBuffDescUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CharacterBuffDescUIController"),
			m_ctrlName = "CharacterBuffDescUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CharacterBuffDescUITask StartTask(GameObject p1, int p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CharacterBuffDescUITask).Name);
		uIIntentCustom.SetParam("BuffId", p2);
		uIIntentCustom.SetParam("GameObject", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is CharacterBuffDescUITask result))
		{
			Debug.LogError("start CharacterBuffDescUITask error! ");
			return null;
		}
		return result;
	}

	public static CharacterBuffDescUITask StartTask(GameObject p1, string p2, string p3)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(CharacterBuffDescUITask).Name);
		uIIntentCustom.SetParam("Title", p2);
		uIIntentCustom.SetParam("Desc", p3);
		uIIntentCustom.SetParam("GameObject", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is CharacterBuffDescUITask result))
		{
			Debug.LogError("start CharacterBuffDescUITask error! ");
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
		if (MainLayer.State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(MainLayer);
		}
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as CharacterBuffDescUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnBackButtonClick += CharacterBuffDescUIController_OnBack;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnBackButtonClick -= CharacterBuffDescUIController_OnBack;
			m_mainCtrl = null;
		}
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom uIIntentCustom)
		{
			string classParam = uIIntentCustom.GetClassParam<string>("Title");
			string classParam2 = uIIntentCustom.GetClassParam<string>("Desc");
			GameObject classParam3 = uIIntentCustom.GetClassParam<GameObject>("GameObject");
			if (classParam != null)
			{
				m_mainCtrl.ShowInfo(classParam3, classParam, classParam2);
				return;
			}
			int structParam = uIIntentCustom.GetStructParam<int>("BuffId");
			m_mainCtrl.ShowInfo(classParam3, structParam);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void CharacterBuffDescUIController_OnBack()
	{
		PlayUIProcess(m_mainCtrl.CreateTip1State(p1: false), p2: true, (UIProcess p1, bool p2) =>
		{
			Pause();
		});
	}
}
