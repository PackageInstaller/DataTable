using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class HeroSelectUITask(string p1) : UITask(typeof(HeroSelectUITask).Name)
{
	public List<int> CharIds = new List<int>();

	private HeroSelectUIControl m_mainCtrl;

	public Action<List<int>> OnReturn;

	public readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "HeroSelectUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/PlayerInfoPrefab_ABS/PlayerSelectUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	public readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "HeroSelectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.HeroSelectUIControl"),
			m_ctrlName = "HeroSelectUIControl"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static HeroSelectUITask StartUITask(UIIntent p1, List<int> p2, Action<List<int>> p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(HeroSelectUITask).Name);
		uIIntentReturnable.SetParam("Chars", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is HeroSelectUITask heroSelectUITask))
		{
			Debug.LogError("start HeroSelectUITask error! ");
			return null;
		}
		heroSelectUITask.OnReturn = p3;
		return heroSelectUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromIntent(p1 as UIIntentCustom);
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
		InitDataFromIntent(p1 as UIIntentCustom);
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
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		CollectNameImage();
		return m_assets;
	}

	private void CollectNameImage()
	{
		foreach (IStaticActor item in (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024SnD())
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataCharacterInfo(item._0024IJC());
			if (configDataCharacterInfo != null)
			{
				m_assets.Add(configDataCharacterInfo.GetCharacterHeadIconPath(configDataCharacterInfo.CharacterShowId));
			}
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_layerArray.Length > 1 && m_layerArray[1].State != SceneLayerBase.LayerState.InStack)
		{
			SceneManager.Instance.PushLayer(m_layerArray[1]);
		}
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as HeroSelectUIControl;
		if (m_mainCtrl != null)
		{
			HeroSelectUIControl mainCtrl = m_mainCtrl;
			mainCtrl.EventOnReturn = (Action)Delegate.Combine(mainCtrl.EventOnReturn, new Action(HeroSelectUIController_OnReturn));
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", HeroSelectUIController_OnClsoe);
		}
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateShowUIProcess(p1: true));
		}
		m_mainCtrl.Show(CharIds);
	}

	protected override void PostUpdateView()
	{
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			HeroSelectUIControl mainCtrl = m_mainCtrl;
			mainCtrl.EventOnReturn = (Action)Delegate.Remove(mainCtrl.EventOnReturn, new Action(HeroSelectUIController_OnReturn));
		}
	}

	private void HeroSelectUIController_OnReturn()
	{
		if (OnReturn != null)
		{
			OnReturn(CharIds);
		}
		Stop();
		ReturnPrevUITask();
	}

	private void HeroSelectUIController_OnClsoe(UIControllerBase p1)
	{
		Stop();
		ReturnPrevUITask();
	}

	private void InitDataFromIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			CharIds.Clear();
			CharIds.AddRange(p1.GetClassParam<List<int>>("Chars"));
		}
	}
}
