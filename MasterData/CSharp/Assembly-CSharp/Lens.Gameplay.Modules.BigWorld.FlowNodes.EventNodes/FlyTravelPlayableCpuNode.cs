using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes.EventNodes;

[Name("观光飞行玩法", 0)]
[Category("WorldNodes/Functions/PuzzleOperation")]
[Description("观光飞行玩法")]
public class FlyTravelPlayableCpuNode : FlowNode
{
	private FlowOutput m_Out;

	[Name("坐骑Id", 0)]
	private BBParameter<int> m_MountId;

	private bool hasRun;

	private int moveId;

	private List<PolyLinePoint> m_WayPointData = new List<PolyLinePoint>();

	private EntityHandle controllingEntity => EntityManager.ControllingEntity;

	private PlayableUnit playableUnit
	{
		get
		{
			PlayableObject playableObject;
			return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject);
		}
	}

	protected override void RegisterPorts()
	{
		AddFlowInput("飞行开始", OnInput);
		m_Out = AddFlowOutput("飞行结束");
	}

	private void OnInput(Flow f)
	{
		LogFlightState("Enter");
		hasRun = true;
		ClosePageMain();
		AutoFlyStart();
	}

	private void AutoFlyStart()
	{
		LogFlightState("AutoFlyStart");
		controllingEntity.entity.GetAddSystem<WorldItemMoveSystem>();
		ParseWayPointData();
		Macro.IsAirTravel = true;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.RefreshForbidFlyArea);
		if (controllingEntity.entity is AliveEntity aliveEntity)
		{
			aliveEntity.state.globalData.limitInputPlanar = false;
			aliveEntity.characterMovement.constrainToGround = false;
			aliveEntity.characterMovement.PauseGroundConstraint();
			if (aliveEntity.data.controlProperty.useGravity)
			{
				aliveEntity.data.controlProperty.SetCanUseGravity(canUseGravity: false);
			}
		}
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue(ItemMoveConst.IS_MAIN, value: true);
		commonArgs.SetValue(ItemMoveConst.NAVIGATOR_TYPE, ItemMoveConst.EMoveNavigatorType.PolyLine);
		commonArgs.SetValue(ItemMoveConst.NAVIGATOR_DATA, (NavigateInitData)new PolyLineNavigatorInitData
		{
			WayPointList = m_WayPointData
		});
		commonArgs.SetValue(ItemMoveConst.ENGINE_TYPE, ItemMoveConst.EItemMoveEngineType.Simulate);
		commonArgs.SetValue<MoveEngineInitData>(ItemMoveConst.ENGINE_DATA, null);
		commonArgs.SetValue<Action<bool>>(ItemMoveConst.MOVE_DONE_CB, OnMoveDone);
		controllingEntity.entity.Transmit(ETransmitType.WorldItemStartMove, commonArgs);
		moveId = commonArgs.GetValue<int>(ItemMoveConst.MOVE_ID);
		commonArgs.Free();
		LogFlightState("MoveStarted");
	}

	private void OnMoveDone(bool suc)
	{
		StopMove();
		OpenPageMain();
		m_Out.Call(default);
	}

	private void ParseWayPointData()
	{
		if (playableUnit == null)
		{
			return;
		}
		m_WayPointData.Clear();
		List<PlayableObject> list = playableUnit.FindPlayableObjects("WayPoint");
		int num = 0;
		foreach (PlayableObject item2 in list)
		{
			if (item2.entity == null)
			{
				num++;
				continue;
			}
			PolyLinePoint item = new PolyLinePoint
			{
				LocalPosition = item2.entity.transform.position,
				PointType = EPolyLinePoint.Air
			};
			m_WayPointData.Add(item);
		}
	}

	private void StopMove()
	{
		LogFlightState("StopMoveBegin");
		Macro.IsAirTravel = false;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.RefreshForbidFlyArea);
		if (controllingEntity?.entity is AliveEntity aliveEntity)
		{
			aliveEntity.state.globalData.limitInputPlanar = true;
			aliveEntity.characterMovement.constrainToGround = true;
			if (!aliveEntity.data.controlProperty.useGravity)
			{
				aliveEntity.data.controlProperty.SetCanUseGravity(canUseGravity: true);
			}
		}
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue(ItemMoveConst.MOVE_ID, moveId);
		controllingEntity?.entity?.Transmit(ETransmitType.WorldItemStopMove, commonArgs);
		commonArgs.Free();
		LogFlightState("StopMoveEnd");
	}

	private void ClosePageMain()
	{
		LogFlightState("HideMainPageBegin");
		UIManager.ShowOrHide(UIPageName.pageMainCity, showOrHide: false);
		InputManager.SetInputmap(EInputMapType.FlyTravel, enableUI: true);
		LogFlightState("FlyTravelInputRequested");
	}

	private void OpenPageMain()
	{
		LogFlightState("RestoreMainPageBegin");
		if (InputManager.currentInputMapType == EInputMapType.FlyTravel)
		{
			InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		}
		UIManager.ShowOrHide(UIPageName.pageMainCity, showOrHide: true);
		LogFlightState("RestoreMainPageEnd");
	}

	public override void OnGraphStoped()
	{
		if (hasRun)
		{
			LogFlightState("GraphStopped");
			StopMove();
			OpenPageMain();
		}
	}

	private void LogFlightState(string stage)
	{
		_ = controllingEntity?.entity;
	}
}
