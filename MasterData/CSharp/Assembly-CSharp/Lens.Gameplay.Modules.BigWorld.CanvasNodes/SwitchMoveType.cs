using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("切换移动方式", 0)]
[Category("Entity/LSA/Move")]
public class SwitchMoveType : ActionTask
{
	public enum SwitchToMoveType
	{
		None = 0,
		Ground = 2,
		Air = 4
	}

	[Name("切换到地/空", 0)]
	public SwitchToMoveType switchToMoveType;

	[Name("着陆点相对单位", 0)]
	[ShowIf("switchToMoveType", 2, false)]
	public BBParameter<EntityWrap> target;

	[Name("着陆点偏移值", 0)]
	[ShowIf("switchToMoveType", 2, false)]
	public BBParameter<Vector3> landPosOffset;

	[Name("朝向转向角速度(度每秒)", 0)]
	[ShowIf("switchToMoveType", 2, false)]
	public BBParameter<float> angularVelocity = 0f;

	[Name("移动方向插值变化率", 0)]
	[ShowIf("switchToMoveType", 2, false)]
	public BBParameter<float> dirChangeSlerpTime = 0f;

	[ShowIf("switchToMoveType", 2, false)]
	public float precision = 0.1f;

	[Name("是否画出寻路路径", 0)]
	[ShowIf("switchToMoveType", 2, false)]
	public bool isDrawPath;

	private int _curMoveType;

	private Vector3 _landPos = Vector3.zero;

	private DoMoveHandler m_moveHandler;

	protected override void OnExecute()
	{
		_curMoveType = ((base.entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType != ControlProperty.EMoveType.None) ? (1 << (int)base.entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType) : 0);
		if (base.entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType != ControlProperty.EMoveType.None && _curMoveType == (int)switchToMoveType)
		{
			EndAction(success: false);
		}
		switch (switchToMoveType)
		{
		case SwitchToMoveType.Ground:
		{
			if (!base.entity.GetEntity<AliveEntity>().data.controlProperty.CanGround)
			{
				EndAction(success: false);
				break;
			}
			Entity entity = target.value.entity.GetEntity<AliveEntity>();
			Vector3 placePoint = entity.transform.position + entity.transform.rotation * landPosOffset.value;
			FindPointCheckParam param = FindPointUtility.CreateFindPointParam(entity.transform.position, placePoint, base.entity.GetEntity<AliveEntity>().characterMovement.collider as CapsuleCollider, base.entity.GetEntity<AliveEntity>().data.characterControlProperty.MinSwimmingDepth(), EColliderDefinitionType.Pierce);
			param.SetCheckGroundInfo(15f);
			FindPointManager.FindPointResult findPointResult = FindPointManager.StartFindPoint(param);
			if (findPointResult.status == FindPointManager.FindPointStatus.Succeed)
			{
				_landPos = findPointResult.point;
				m_moveHandler = base.entity.GetEntity<AliveEntity>().DoMoveToPoint(_landPos, isHeatMapAvoid: true, null);
				m_moveHandler.WithAutoFinish(autoFinish: true);
				m_moveHandler.WithAngularVelocity(angularVelocity.value);
				m_moveHandler.WithDirChangeSlerpTime(dirChangeSlerpTime.value);
				m_moveHandler.onKillCB.Add(() =>
				{
					m_moveHandler = null;
				});
				if (m_moveHandler.GetSteeringBehavior<PathMoveBehavior>() is PathMoveBehavior pathMoveBehavior)
				{
					pathMoveBehavior.NearWaypointThresh = precision;
					pathMoveBehavior.Offest = 0f;
					pathMoveBehavior.OffsetAngle = 0f;
					pathMoveBehavior.IsFindPath = true;
					pathMoveBehavior.FindPathInternalTime = 500f;
					pathMoveBehavior.IsDrawPath = isDrawPath;
					pathMoveBehavior.IsFindPath = true;
				}
			}
			else
			{
				EndAction(success: false);
			}
			break;
		}
		case SwitchToMoveType.Air:
		{
			if (!base.entity.GetEntity<AliveEntity>().data.controlProperty.CanAir)
			{
				EndAction(success: false);
				break;
			}
			AliveEntity aliveEntity = base.entity.GetEntity<AliveEntity>();
			FsmGlobalData globalData = aliveEntity.state.globalData;
			aliveEntity.state.SetTrigger(globalData.TakeOff);
			aliveEntity.state.SetBool(globalData.CanAir, v: true);
			if (aliveEntity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground)
			{
				aliveEntity.state.SetInteger(globalData.CurrentMoveType, 1);
				aliveEntity.data.animator.SetInteger(AnimParamHash.CurrentMoveType, 1);
			}
			else if (aliveEntity.data.controlProperty.currentMoveType == ControlProperty.EMoveType.WaterSurface)
			{
				aliveEntity.state.SetInteger(globalData.CurrentMoveType, 3);
				aliveEntity.data.animator.SetInteger(AnimParamHash.CurrentMoveType, 3);
			}
			break;
		}
		}
	}

	protected override void OnUpdate()
	{
		if (switchToMoveType == SwitchToMoveType.Air)
		{
			if (entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType == ControlProperty.EMoveType.Air)
			{
				EndAction();
			}
		}
		else if (switchToMoveType == SwitchToMoveType.Ground)
		{
			if (m_moveHandler == null || !m_moveHandler.IsValid)
			{
				EndAction();
			}
			else if (entity.GetEntity<AliveEntity>().data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground)
			{
				EndAction();
			}
		}
	}

	protected override void OnStop()
	{
		m_moveHandler?.Kill();
	}
}
