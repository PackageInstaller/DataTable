using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Graph.BevTree;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.Units.World.UnitRotate;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.AITree;

[Category("World/Common")]
[Name("原地转向看向目标_Entity", 0)]
[Description("通过角速度原地旋转entity看向一个目标点，默认读取unit表moveDirAngularVelocity")]
public class WorldStayAndTurnAction : EntityUpdateBaseAction
{
	[Name("旋转角速度", 0)]
	public BBParameter<float> angularVelocity = 0f;

	[Name("目标点", 0)]
	[ShowIf("dynamicEntityFollowInt", 0, false)]
	public BBParameter<Vector3> towardPoint;

	[Name("目标entity id", 0)]
	[ShowIf("dynamicEntityFollowInt", 0, false)]
	public BBParameter<int> entityId;

	[Name("动态跟踪目标Entity位置", 0)]
	[Tooltip("开启后每次转向更新时实时读取跟踪目标Entity的位置作为目标点，不再使用目标点参数（用于消除目标移动导致的转向滞后）。仅对转动Entity对象起效，对转动Unit对象无效")]
	public bool dynamicEntityFollow;

	[Name("跟踪的目标Entity", 0)]
	[Tooltip("动态跟踪目标Entity位置时使用的目标。仅对转动Entity对象起效，对转动Unit对象无效")]
	[ShowIf("dynamicEntityFollowInt", 1, false)]
	public BBParameter<EntityWrap> followEntity;

	[Name("等待速度为0", 0)]
	[Tooltip("是否等速度为0才开始旋转")]
	public bool waitSpeedZero = true;

	[Name("最大等待速度为0时长", 0)]
	[Tooltip("等待速度为0的最大时长(秒)，超时后强制将速度设为0并开始旋转")]
	[ShowIf("waitSpeedZeroInt", 1, false)]
	public float maxWaitSpeedZeroTime = 5f;

	private float m_AngularVelocity;

	private int m_UpdateInvokeIndex = -1;

	private float m_UpdateDeltaTime;

	private bool m_WaitingSpeedZero;

	private Vector3? m_LastFollowPoint;

	private int m_RotateID;

	protected override EStartStatus OnStart()
	{
		if (unitId != 0)
		{
			return OnUnitStart();
		}
		if (entity == null)
		{
			return EStartStatus.Failure;
		}
		if (dynamicEntityFollow)
		{
			Vector3? followEntityPosition = GetFollowEntityPosition();
			if (!followEntityPosition.HasValue)
			{
				return EStartStatus.Failure;
			}
			m_LastFollowPoint = followEntityPosition;
		}
		else
		{
			if (entityId != null && entityId.value != 0)
			{
				EntityHandle entityHandle = EntityManager.GetEntity(entityId.value);
				if (entityHandle != null && entityHandle.entity != null)
				{
					towardPoint = entityHandle.entity.transform.position;
				}
			}
			if (towardPoint == null || towardPoint.value == Vector3.zero)
			{
				return EStartStatus.Success;
			}
		}
		if (angularVelocity.value == 0f)
		{
			m_AngularVelocity = entity.GetEntity<AliveEntity>().data.unitConfig.rotationAngularVelocity;
		}
		else
		{
			m_AngularVelocity = angularVelocity.value;
		}
		m_WaitingSpeedZero = waitSpeedZero;
		if (!m_WaitingSpeedZero)
		{
			RegisterUpdate();
		}
		return EStartStatus.Running;
	}

	protected override void OnEnd(bool interrupted)
	{
		if (unitId != 0)
		{
			OnUnitEnd(interrupted);
			return;
		}
		UnregisterUpdate();
		base.OnEnd(interrupted);
	}

	protected override bool OnPlay()
	{
		if (unitId != 0)
		{
			return OnUnitPlay();
		}
		if (entity == null)
		{
			OnEndPlay();
			return true;
		}
		if (m_WaitingSpeedZero)
		{
			AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
			if (aliveEntity == null || aliveEntity.data.moveProperty.CurMoveSpeed < 0.01f)
			{
				m_WaitingSpeedZero = false;
				RegisterUpdate();
			}
			else if (elapsedTime >= maxWaitSpeedZeroTime)
			{
				aliveEntity.data.moveProperty.SetCurMoveSpeed(0);
				m_WaitingSpeedZero = false;
				RegisterUpdate();
			}
		}
		return true;
	}

	private Vector3 GetRotateVector()
	{
		if (entity == null)
		{
			return Vector3.zero;
		}
		Vector3 vector;
		if (dynamicEntityFollow)
		{
			Vector3? followEntityPosition = GetFollowEntityPosition();
			if (followEntityPosition.HasValue)
			{
				m_LastFollowPoint = followEntityPosition;
			}
			if (m_LastFollowPoint.HasValue)
			{
				vector = m_LastFollowPoint.Value;
			}
			else
			{
				vector = ((towardPoint != null) ? towardPoint.value : Vector3.zero);
			}
		}
		else
		{
			vector = towardPoint.value;
		}
		return new Vector3(vector.x, entity.GetEntity<AliveEntity>().transform.position.y, vector.z) - entity.GetEntity<AliveEntity>().transform.position;
	}

	private Vector3? GetFollowEntityPosition()
	{
		if (followEntity == null)
		{
			return null;
		}
		EntityHandle entityHandle = followEntity.value.entity;
		if (entityHandle == null || entityHandle.entity == null)
		{
			return null;
		}
		return entityHandle.entity.transform.position;
	}

	private Quaternion GetRotateAngle(Vector3 targetVector)
	{
		return Quaternion.LookRotation(targetVector);
	}

	private bool EntityRotate(Quaternion rotation, float deltaTime)
	{
		Quaternion rotation2 = entity.GetEntity<AliveEntity>().transform.rotation;
		float num = Quaternion.Angle(rotation2, rotation);
		if (num < 0.1f)
		{
			return true;
		}
		float t = Mathf.Min(m_AngularVelocity * deltaTime / num, 1f);
		Quaternion rotation3 = Quaternion.Slerp(rotation2, rotation, t);
		entity.GetEntity<AliveEntity>().SetRotation(rotation3);
		return false;
	}

	private void RegisterUpdate()
	{
		TimerMgr.instance.Stop(m_UpdateInvokeIndex);
		m_UpdateInvokeIndex = TimerMgr.instance.Repeat(UpdateEntityRotate, m_UpdateDeltaTime);
	}

	private void UnregisterUpdate()
	{
		TimerMgr.instance.Stop(m_UpdateInvokeIndex);
		m_UpdateInvokeIndex = -1;
	}

	private void UpdateEntityRotate(float deltaTime)
	{
		Vector3 rotateVector = GetRotateVector();
		if (rotateVector.sqrMagnitude < 1E-06f)
		{
			OnEndPlay();
			return;
		}
		Quaternion rotateAngle = GetRotateAngle(rotateVector);
		if (EntityRotate(rotateAngle, deltaTime))
		{
			OnEndPlay();
		}
	}

	protected EStartStatus OnUnitStart()
	{
		WorldUnit worldUnit = null;
		worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit == null)
		{
			return EStartStatus.Failure;
		}
		if (towardPoint == null || towardPoint.value == Vector3.zero)
		{
			return EStartStatus.Success;
		}
		if (angularVelocity == null || angularVelocity.value == 0f)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldUnit.SpawnerId);
			if (data.BasicType == EWorldBasicType.NPC)
			{
				m_AngularVelocity = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.resourceId).rotationAngularVelocity;
			}
		}
		else
		{
			m_AngularVelocity = angularVelocity.value;
		}
		if (GetUnitRotateVector().sqrMagnitude < 1E-06f)
		{
			return EStartStatus.Success;
		}
		RegisterUnitUpdate();
		return EStartStatus.Running;
	}

	protected void OnUnitEnd(bool interrupted)
	{
		UnregisterUnitUpdate();
		base.OnEnd(interrupted);
	}

	protected bool OnUnitPlay()
	{
		WorldUnit worldUnit = null;
		worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit == null)
		{
			return false;
		}
		if (worldUnit.GetComponent<UnitRotateComponent>().CheckRotateEnd(m_RotateID))
		{
			EndAction();
		}
		return true;
	}

	private Vector3 GetUnitRotateVector()
	{
		WorldUnit worldUnit = null;
		worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit == null)
		{
			return Vector3.zero;
		}
		return new Vector3(towardPoint.value.x, worldUnit.GetCurrentPos().y, towardPoint.value.z) - worldUnit.GetCurrentPos();
	}

	private Quaternion GetUnitRotateAngle(Vector3 targetVector)
	{
		return Quaternion.LookRotation(targetVector);
	}

	private void RegisterUnitUpdate()
	{
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit != null)
		{
			UnitRotateComponent component = worldUnit.GetComponent<UnitRotateComponent>();
			if (component != null)
			{
				Vector3 unitRotateVector = GetUnitRotateVector();
				Quaternion unitRotateAngle = GetUnitRotateAngle(unitRotateVector);
				m_RotateID = component.StartRotate(unitRotateAngle, m_AngularVelocity);
			}
		}
	}

	private void UnregisterUnitUpdate()
	{
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
		if (worldUnit != null)
		{
			UnitRotateComponent component = worldUnit.GetComponent<UnitRotateComponent>();
			if (component != null)
			{
				component.StopRotateByID(m_RotateID);
				m_RotateID = 0;
			}
		}
	}
}
