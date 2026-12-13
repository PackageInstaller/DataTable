using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.UI;

public sealed class ImmediateGradeListUITask(string _1) : UITask(typeof(ImmediateGradeListUITask).Name)
{
	private ImmediateGradeListUIController m_mainCtrl;

	private List<StaticActor> m_actors = new List<StaticActor>();

	private BagItem m_item;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "ImmediateGradeListUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BagPrefab_ABS/BagOneStepUpUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "ImmediateGradeListUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ImmediateGradeListUIController"),
			m_ctrlName = "ImmediateGradeListUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static ImmediateGradeListUITask StartTask(BagItem _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(ImmediateGradeListUITask).Name);
		uIIntentCustom.SetParam("BagItem", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is ImmediateGradeListUITask result))
		{
			Debug.LogError("start ImmediateGradeListUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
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
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_actors.Clear();
		foreach (IStaticActor item in m_playerContext.GamePlayer._0024QmD().ToList())
		{
			if (m_playerContext.GamePlayer._0024aMD(item._0024MIC(), m_item.m_itemId, out var ) ||  == 3024)
			{
				m_actors.Add(item as StaticActor);
			}
		}
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		m_assets.Clear();
		CollectHeroRes();
		return m_assets;
	}

	private void CollectHeroRes()
	{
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
		m_mainCtrl = m_uiCtrlArray[0] as ImmediateGradeListUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", ImmediateGradeListUIController_OnBack);
			m_mainCtrl.SetButtonClickListener("m_useButton", OnUpgradeCb);
		}
		Singleton<EventManager>.Instance._0024qNb(EventID.Bag_ItemChange, OnItemChangeCb);
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl = null;
		}
		Singleton<EventManager>.Instance._0024SNb(EventID.Bag_ItemChange, OnItemChangeCb);
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIState(), _1: true, delegate
			{
			});
		}
		m_mainCtrl.ShowInfo(m_actors, m_item);
	}

	protected override void PostUpdateView()
	{
	}

	private void ImmediateGradeListUIController_OnBack(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIState(_1: false), _1: true, delegate
		{
			m_mainCtrl.CleanCache();
			Pause();
		});
	}

	private void OnUpgradeCb(UIControllerBase _1)
	{
		if (!(m_mainCtrl.m_curCtrl == null))
		{
			ImmediateDetailUITask.StartTask(m_mainCtrl.m_curCtrl.ShowInfo.m_info, m_item, m_currIntent);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_item = uIIntentCustom.GetClassParam<BagItem>("BagItem");
		}
	}

	private void OnItemChangeCb()
	{
		if (State == TaskState.Running)
		{
			if (m_item == null || m_item.m_count == 0)
			{
				Stop();
				return;
			}
			m_mainCtrl.ResetCurCtrl();
			StartUpdatePipeLine();
		}
	}
}
