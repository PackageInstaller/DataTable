using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class GuildBuildHeroEquipUITask(string p1) : UITask(typeof(GuildBuildHeroEquipUITask).Name)
{
	private LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "UnionBattleHeroEquipPresetUIPrefab",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnionBattlePrefab_ABS/UnionBattleHeroEquipPresetUIPrefab.prefab"
		}
	};

	private UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "UnionBattleHeroEquipPresetUIPrefab",
			m_attachPath = "./",
			m_ctrlName = "GuildBuildHeroEquipUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GuildBuildHeroEquipUIController")
		}
	};

	private GuildBuildHeroEquipUIController m_mainUIController;

	private List<StaticActor> m_actors;

	private int m_selected;

	private static readonly string ParamActorList = "ActorList";

	private static readonly string ParamSelectedIndex = "SelectedIndex";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GuildBuildHeroEquipUITask StartTask(UIIntent p1, List<StaticActor> p2, int p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(GuildBuildHeroEquipUITask).Name);
		uIIntentReturnable.SetParam(ParamActorList, p2);
		uIIntentReturnable.SetParam(ParamSelectedIndex, p3);
		return UIManager.Instance.StartUITask(uIIntentReturnable) as GuildBuildHeroEquipUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnStart(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnNewIntent(p1, p2);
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
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			_ = m_currPipeLineCtx.m_isTaskResume;
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		return m_assets;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		for (int i = 0; i < m_layerArray.Length; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AddUIEventListener();
	}

	protected override void ClearAllContextAndRes()
	{
		RemoveUIEventListener();
		base.ClearAllContextAndRes();
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		AddLogicEventListener();
	}

	protected override void UnregisterPlayerContextEvents()
	{
		RemoveLogicEventListener();
		base.UnregisterPlayerContextEvents();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainUIController.RefreshView(m_actors, m_selected);
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_actors = uIIntentCustom.GetClassParam<List<StaticActor>>(ParamActorList);
			m_selected = uIIntentCustom.GetStructParam<int>(ParamSelectedIndex);
		}
	}

	private void AddUIEventListener()
	{
		m_mainUIController = m_uiCtrlArray[0] as GuildBuildHeroEquipUIController;
		if (m_mainUIController != null)
		{
			m_mainUIController.EventOnSideHeroIconClick = null;
		}
	}

	private void RemoveUIEventListener()
	{
		if (m_mainUIController != null)
		{
			m_mainUIController.EventOnSideHeroIconClick = null;
		}
	}

	private void AddLogicEventListener()
	{
	}

	private void RemoveLogicEventListener()
	{
	}
}
