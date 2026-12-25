using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class WorldMapEventListUITask(string p1) : UITask(typeof(WorldMapEventListUITask).Name)
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "WorldMapEventListUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/EventListUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WorldMapEventListUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WorldMapEventListUIController"),
			m_ctrlName = "WorldMapEventListUIController"
		}
	};

	private WorldMapEventListUIController m_mainCtrl;

	public PointNode m_curPointNode;

	public PointNode m_prePointNode;

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WorldMapEventListUITask StartTask(IPointNode p1, IPointNode p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(WorldMapEventListUITask).Name);
		uIIntentCustom.SetParam("IPointNode", p1);
		uIIntentCustom.SetParam("PreNodeInfos", p2);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is WorldMapEventListUITask result))
		{
			Debug.LogError("start WorldMapEventListUITask error! ");
			return null;
		}
		return result;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InintFromIntent(p1 as UIIntentCustom);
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
		InintFromIntent(p1 as UIIntentCustom);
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as WorldMapEventListUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnBack += MainCtrlOnEventOnBack;
			m_mainCtrl.EventOnEnter += MainCtrlOnEventOnEnter;
			m_mainCtrl.EventOnBless += OnEventBless;
			m_mainCtrl.EventOnSweepCb += OnEventSweep;
		}
	}

	private void MainCtrlOnEventOnEnter(IPointEvent p1)
	{
		WorldWayPointEventInfo worldWayPointEventInfo = p1._0024doE();
		WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024eXD(worldWayPointEventInfo.Config.GetWayPointId());
		if (worldWayPointEventInfo.EventId != 0)
		{
			WayPointEventInfo wayPointEventInfo = new WayPointEventInfo(worldWayPointEventInfo.EventId, null);
			if (wayPointEventInfo.m_battleSceneId != 0 && UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, wayPointEventInfo.m_battleSceneId))
			{
				return;
			}
		}
		int p2 = 0;
		int eventId = worldWayPointEventInfo.EventId;
		if (!m_playerContext.GamePlayer._0024LXD(wayPointInfo.m_id, eventId, 0, out p2))
		{
			WorldMapUtil.HandlePlayerMoveError(p2, eventId);
			return;
		}
		Singleton<HappeningManager>.Instance.StartWaypointEvent(worldWayPointEventInfo.EventId, wayPointInfo, (m_prePointNode != null) ? m_prePointNode._0024ioE() : null, p4: true, MoveToPre);
		Pause();
	}

	private void OnEventBless(GameObject p1, ConfigDataWayPointEventInfo p2)
	{
		if (p2.WinBuffId == 0)
		{
			Debug.LogError("in OnEventBless,buff id is zero!");
		}
		else
		{
			CharacterBuffDescUITask.StartTask(p1, p2.WinBuffId);
		}
	}

	private void MoveToPre()
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.WorldMap_OnMoveToPreWayPoint, p2: true);
	}

	private void MainCtrlOnEventOnBack()
	{
		MoveToPre();
		Pause();
	}

	private void OnEventSweep(IPointEvent p1)
	{
		StartWayPointEventRaidNetTask(p1._0024coE(), p1._0024doE().EventId, OnSweepCb);
	}

	private void OnSweepCb()
	{
		UpdateView();
		Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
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

	public void StartWayPointEventRaidNetTask(int p1, int p2, Action p3 = null, ItemGetApproachData p4 = null)
	{
		int p5 = 0;
		if (!m_playerContext.GamePlayer._0024nXD(p1, p2, 0, out p5))
		{
			WorldMapUtil.HanleEnterLevelError(p5);
			return;
		}
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		WayPointEventSweepNetTask wayPointEventSweepNetTask = new WayPointEventSweepNetTask(p1, p2);
		wayPointEventSweepNetTask.EventOnStop += (Task task) =>
		{
			WayPointEventSweepNetTask wayPointEventSweepNetTask2 = task as WayPointEventSweepNetTask;
			if (wayPointEventSweepNetTask2.Result == 0)
			{
				if (State == TaskState.Running)
				{
					collection.CollectFromTaskAfterReceive(task);
					SweepResultUITask.StartTaskWayPoint(p1, p2, collection, p4, (bool flag) =>
					{
						if (p3 != null)
						{
							p3();
						}
					});
				}
			}
			else
			{
				WorldMapUtil.HanleEnterLevelError(wayPointEventSweepNetTask2.Result);
			}
		};
		wayPointEventSweepNetTask.Start();
	}

	private void InintFromIntent(UIIntentCustom p1)
	{
		m_curPointNode = p1.GetClassParam<PointNode>("IPointNode");
		m_prePointNode = p1.GetClassParam<PointNode>("PreNodeInfos");
	}
}
