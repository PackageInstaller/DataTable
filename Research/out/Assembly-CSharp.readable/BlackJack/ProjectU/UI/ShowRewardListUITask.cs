using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public sealed class ShowRewardListUITask(string p1) : UITask(typeof(ShowRewardListUITask).Name)
{
	private ShowRewardListUIController m_mainCtrl;

	private List<ShowRewardListInfo> m_showItems = new List<ShowRewardListInfo>();

	private Action m_actionOnFinished;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ShowListRewardLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefab_ABS/RewardDewcUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ShowListRewardLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ShowRewardListUIController"),
			m_ctrlName = "ShowRewardUIListController"
		}
	};

	public static string Param_Items = "BagItems";

	public static string Param_OnFinished = "ActionOnFinished";

	public static string Param_CanItemClick = "CanItemClick";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ShowRewardListUITask StartUITask(List<ShowRewardListInfo> p1, Action p2 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ShowRewardListUITask).Name);
		uIIntentCustom.SetParam(Param_Items, p1);
		uIIntentCustom.SetParam(Param_OnFinished, p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is ShowRewardListUITask result))
		{
			Debug.LogError("start ShowRewardListUITask error! ");
			return null;
		}
		return result;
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
		if (m_showItems != null)
		{
			foreach (ShowRewardListInfo showItem in m_showItems)
			{
				UIUtility.CollectItemsSprite(showItem.m_showItems, m_assets);
			}
		}
		return m_assets;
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

	protected override void OnTick()
	{
		base.OnTick();
	}

	private void AutomationInitUIControllers()
	{
		m_mainCtrl = m_uiCtrlArray[0] as ShowRewardListUIController;
		UIUtility.SetLayerProperty(MainLayer, 150);
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_blackBGButton", ShowRewardUIListController_OnPause);
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isTaskResume || m_currPipeLineCtx.m_isInitPipeLine)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
		}
		m_mainCtrl.UpdateReward(m_showItems);
	}

	protected override void PostUpdateView()
	{
	}

	private void ShowRewardUIListController_OnPause(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (m_actionOnFinished != null)
			{
				m_actionOnFinished();
			}
			m_actionOnFinished = null;
			Stop();
		});
	}

	private void InitDataFromIntent(UIIntentCustom p1)
	{
		if (p1 != null)
		{
			m_showItems = p1.GetClassParam<List<ShowRewardListInfo>>(Param_Items);
			m_actionOnFinished = p1.GetClassParam<Action>(Param_OnFinished);
		}
	}
}
