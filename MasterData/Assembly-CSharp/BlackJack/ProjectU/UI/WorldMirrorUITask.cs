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

public sealed class WorldMirrorUITask(string _1) : UITask(typeof(WorldMirrorUITask).Name)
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

	public static WorldMirrorUITask StartTask(UIIntent _1, IPointNode _1, Action _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(WorldMirrorUITask).Name);
		uIIntentReturnable.SetParam("IPointNode", _1);
		uIIntentReturnable.SetParam("actionOnEnd", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is WorldMirrorUITask result))
		{
			Debug.LogError("start WorldMirrorUITask error! ");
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

	public void OnLeaveBtnCb(UIControllerBase _1)
	{
		PauseTask();
		Singleton<EventManager>.Instance._0024VNb(EventID.WorldMap_OnMoveToPreWayPoint, _1: true);
	}

	private void MainCtrlOnEventOnEnter(IPointEvent _1)
	{
		WorldWayPointEventInfo eventInfo = _1._0024LME();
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
			DialogUITask.StartDialogUITask(configDataWayPointEventInfo.DialogBeforeId, DialogCallType.Normal, delegate
			{
				StartWayPointNetTask(eventInfo);
			});
		}
		else
		{
			StartWayPointNetTask(eventInfo);
		}
	}

	private void StartWayPointNetTask(WorldWayPointEventInfo _1)
	{
		ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1.EventId);
		int targentWayPoint = configDataWayPointEventInfo.FuncTypeParam;
		Debug.LogWarning("StartWayPointNetTaskm:   ", _1.EventId, "   wayPointId us  ", targentWayPoint);
		Singleton<HappeningManager>.Instance.StartWayPointEventStartNetTask(m_pointNode._0024QME().m_id, _1.EventId, 0, delegate
		{
			if (WorldMapTask.Instance() != null)
			{
				WorldMapTask.Instance().LoadAndUpdateEventAndWayPoint();
			}
			PauseTask();
			TransferWayPoint(targentWayPoint, _1.EventId);
			CommonUtility.FireWorldMapEnterEnd();
		});
	}

	private void TransferWayPoint(int _1, int _1)
	{
		int funcTypeParam = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(_1).FuncTypeParam;
		WayPointInfo wayPointInfo = m_playerContext.GamePlayer._0024cWD(funcTypeParam);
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
		Singleton<EventManager>.Instance._0024VNb(EventID.WorldMap_OnMoveToPreWayPoint, _1: true);
	}

	private void InintFromIntent(UIIntentCustom _1)
	{
		m_pointNode = _1.GetClassParam<IPointNode>("IPointNode");
		m_actionOnEnd = _1.GetClassParam<Action>("actionOnEnd");
	}
}
