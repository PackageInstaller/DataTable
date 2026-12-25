using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;

namespace BlackJack.ProjectU.UI;

public sealed class WorldMirrorUITask(string p1) : UITask(typeof(WorldMirrorUITask).Name)
{
	private WorldMirrorUIController m_mainCtrl;

	private IPointNode m_pointNode;

	private Action m_actionOnEnd;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "WorldMirrorUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/WorldPrefab_ABS/MirrorFormationPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "WorldMirrorUI",
			m_attachPath = "/",
			m_ctrlName = "WorldMirrorUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.WorldMirrorUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static WorldMirrorUITask StartTask(UIIntent p1, IPointNode p2, Action p3)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(WorldMirrorUITask).Name);
		uIIntentReturnable.SetParam("IPointNode", p2);
		uIIntentReturnable.SetParam("actionOnEnd", p3);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) is WorldMirrorUITask result))
		{
			Debug.LogError("start WorldMirrorUITask error! ");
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
		m_mainCtrl = m_uiCtrlArray[0] as WorldMirrorUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_leaveButton", OnLeaveBtnCb);
			m_mainCtrl.EventOnEnter += MainCtrlOnEventOnEnter;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnEnter -= MainCtrlOnEventOnEnter;
		}
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdateView(m_pointNode);
	}

	protected override void PostUpdateView()
	{
	}

	private void PauseTask()
	{
		m_mainCtrl.CleanCache();
		Pause();
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
		ReturnPrevUITask();
	}

	public void OnLeaveBtnCb(UIControllerBase p1)
	{
		PauseTask();
		Singleton<EventManager>.Instance._0024BOb(EventID.WorldMap_OnMoveToPreWayPoint, p2: true);
	}

	private void MainCtrlOnEventOnEnter(IPointEvent p1)
	{
		WorldWayPointEventInfo eventInfo = p1._0024doE();
		if (eventInfo.EventId != 0)
		{
			WayPointEventInfo wayPointEventInfo = new WayPointEventInfo(eventInfo.EventId, null);
			if (wayPointEventInfo.m_battleSceneId != 0 && UIUtility.CheckFunctionGMTClose(LockedGameFunction.LockedGameFunction_SectionLock, wayPointEventInfo.m_battleSceneId))
			{
				return;
			}
		}
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(eventInfo.EventId);
		if (configDataWayPointEventInfo.DialogBeforeId != 0)
		{
			DialogUITask.StartDialogUITask(configDataWayPointEventInfo.DialogBeforeId, DialogCallType.Normal, (int num) =>
			{
				StartWayPointNetTask(eventInfo);
			});
		}
		else
		{
			StartWayPointNetTask(eventInfo);
		}
	}

	private void StartWayPointNetTask(WorldWayPointEventInfo p1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p1.EventId);
		int targentWayPoint = configDataWayPointEventInfo.FuncTypeParam;
		Debug.LogWarning("StartWayPointNetTaskm:   ", p1.EventId, "   wayPointId us  ", targentWayPoint);
		Singleton<HappeningManager>.Instance.StartWayPointEventStartNetTask(m_pointNode._0024ioE().m_id, p1.EventId, 0, (WayPointEventStartNetTask wayPointEventStartNetTask) =>
		{
			if (WorldMapTask.Instance() != null)
			{
				WorldMapTask.Instance().LoadAndUpdateEventAndWayPoint();
			}
			PauseTask();
			TransferWayPoint(targentWayPoint, p1.EventId);
			CommonUtility.FireWorldMapEnterEnd();
		});
	}

	private void TransferWayPoint(int p1, int p2)
	{
		int funcTypeParam = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p2).FuncTypeParam;
		WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024eXD(funcTypeParam);
		if (wayPointInfo != null)
		{
			WorldMapTask.Instance().OnWayPointClick(wayPointInfo);
		}
		else
		{
			Debug.LogError("targetWaypointInfo is null !!!");
		}
	}

	private void MoveToPre()
	{
		Singleton<EventManager>.Instance._0024BOb(EventID.WorldMap_OnMoveToPreWayPoint, p2: true);
	}

	private void InintFromIntent(UIIntentCustom p1)
	{
		m_pointNode = p1.GetClassParam<IPointNode>("IPointNode");
		m_actionOnEnd = p1.GetClassParam<Action>("actionOnEnd");
	}
}
