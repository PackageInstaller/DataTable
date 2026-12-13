using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class GreenSnakeEventListUITask(string _1) : UITask(typeof(GreenSnakeEventListUITask).Name)
{
	private ILBOperationalActivityBase m_activityInfo;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GreenSnakeEventUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/EventListUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GreenSnakeEventUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GreenSnakeEventListUIController"),
			m_ctrlName = "GreenSnakeEventListUIController"
		}
	};

	private GreenSnakeEventListUIController m_mainCtrl;

	public ConfigDataUnrealSeaBattleSectionInfo m_curPointNode;

	public bool IsActivityEnd => false;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GreenSnakeEventListUITask StartTask(ConfigDataUnrealSeaBattleSectionInfo _1, OperationalActivityType _1)
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(_1);
		if (activityInfo == null)
		{
			Debug.LogError("GreenSnakeEventListUITask input activityType has not valied activity");
			return null;
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(GreenSnakeEventListUITask).Name);
		uIIntentCustom.SetParam("ConfigDataUnrealSeaBattleSectionInfo", _1);
		uIIntentCustom.SetParam("ActivityInfo", activityInfo);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, true) is GreenSnakeEventListUITask result))
		{
			Debug.LogError("start GreenSnakeEventListUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InintFromIntent(_1 as UIIntentCustom);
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
		InintFromIntent(_1 as UIIntentCustom);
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GreenSnakeEventListUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnBack += MainCtrlOnEventOnBack;
			m_mainCtrl.EventOnEnter += MainCtrlOnEventOnEnter;
			m_mainCtrl.EventOnBless += OnEventBless;
			m_mainCtrl.EventOnSweepCb += OnEventSweep;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnBack -= MainCtrlOnEventOnBack;
			m_mainCtrl.EventOnEnter -= MainCtrlOnEventOnEnter;
			m_mainCtrl.EventOnBless -= OnEventBless;
			m_mainCtrl.EventOnSweepCb -= OnEventSweep;
		}
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currIntent is UIIntentCustom)
		{
			if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
			{
				PlayUIProcess(m_mainCtrl.CreateUIProcess());
			}
			m_mainCtrl.UpdateView(m_curPointNode);
		}
	}

	protected override void PostUpdateView()
	{
	}

	private void MainCtrlOnEventOnEnter(ConfigDataUnrealSeaLevelInfo _1)
	{
		if (!UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, _1.BattleSceneId))
		{
			if (IsActivityEnd)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			else if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024bDD(_1.EnergySuccess))
			{
				TipWindowUITask.ShowTipWindow(2005, TipWindowUITask.TipType.Normal);
				BuyEnergyUITask.StartUITask();
			}
			else
			{
				Stop();
				new UnRealSeaBattleReqNetTask(m_activityInfo._0024dCe(), _1).Start();
			}
		}
	}

	private void OnEventBless(GameObject _1, ConfigDataUnrealSeaLevelInfo _1)
	{
		if (_1.Buff.Count == 0)
		{
			Debug.LogError("in OnEventBless,buff id is zero!");
		}
		else
		{
			CharacterBuffDescUITask.StartTask(_1, _1.Buff.get_Item(0));
		}
	}

	private void MainCtrlOnEventOnBack()
	{
		Stop();
	}

	private void OnEventSweep(ConfigDataUnrealSeaLevelInfo _1)
	{
		StartSweepNetTask(_1);
	}

	private void OnSweepCb()
	{
		UpdateView();
		Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
	}

	public void StartSweepNetTask(ConfigDataUnrealSeaLevelInfo _1)
	{
		if (OperateActivityUIUtil.IsPastActivity(m_activityInfo._0024dCe()))
		{
			return;
		}
		int _2;
		if (IsActivityEnd)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
		}
		else if (!(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024DuD(m_activityInfo._0024dCe(), _1.ID, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			if (_2 == 2005)
			{
				BuyEnergyUITask.StartUITask();
			}
		}
		else
		{
			UnRealSeaBattleSweepReqNetTask unRealSeaBattleSweepReqNetTask = new UnRealSeaBattleSweepReqNetTask(m_activityInfo._0024dCe(), _1);
			unRealSeaBattleSweepReqNetTask.EventOnUnrealSeaDlgRecRewardAck = OnRecSweepAck;
			unRealSeaBattleSweepReqNetTask.Start();
		}
	}

	public void OnRecSweepAck(int _1, int _1, List<BagItem> _1)
	{
		if (_1 == 0)
		{
			ShowRewardUITask.StartUITask(_1);
			UpdateView();
			Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(_1, TipWindowUITask.TipType.Normal);
		}
	}

	private void InintFromIntent(UIIntentCustom _1)
	{
		m_curPointNode = _1.GetClassParam<ConfigDataUnrealSeaBattleSectionInfo>("ConfigDataUnrealSeaBattleSectionInfo");
		m_activityInfo = _1.GetClassParam<ILBOperationalActivityBase>("ActivityInfo");
	}
}
