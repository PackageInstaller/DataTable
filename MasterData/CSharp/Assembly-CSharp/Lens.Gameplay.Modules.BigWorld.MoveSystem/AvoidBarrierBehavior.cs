using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class AvoidBarrierBehavior : SteeringBehavior
{
	public float sensorLength = 5f;

	public Vector3 frontSensorPos = new Vector3(0f, 1f, 0.5f);

	public float frontSideSensorPos = 1.2f;

	public float frontSensorAngle = 20f;

	private float targetSteerAngle;

	private bool avoiding;

	public float maxSteerAngle = 70f;

	private bool isStuck;

	private float countdown = 4f;

	private float countdownEngine = 1f;

	private CapsuleCollider collider;

	private string[] checkLayer = new string[1] { "Default" };

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		collider = entity.entity.transform.gameObject.GetComponentInChildren<CapsuleCollider>();
		if ((bool)collider)
		{
			frontSensorPos.y = collider.center.y * entity.entity.transform.localScale.y;
			frontSideSensorPos = collider.radius * entity.entity.transform.localScale.x;
		}
		Priority = 101;
	}

	public override void Decorate(DoMoveState state)
	{
		Sensors();
		Vector3 targetDirection = state.TargetDirection;
		Vector3 vector = Quaternion.Euler(0f, targetSteerAngle, 0f) * targetDirection;
		vector.y = 0f;
		state.TargetDirection = vector;
		state.TargetVelocity = vector * state.TargetVelocity.magnitude;
	}

	private void Sensors()
	{
		Vector3 worldPosition = m_entity.GetEntity<AliveEntity>().transform.worldPosition;
		Vector3 vector = m_entity.GetEntity<AliveEntity>().transform.worldPosition + m_entity.GetEntity<AliveEntity>().transform.up * frontSensorPos.y + m_entity.GetEntity<AliveEntity>().transform.forward * frontSensorPos.z;
		worldPosition += m_entity.GetEntity<AliveEntity>().transform.forward * frontSensorPos.z;
		worldPosition += m_entity.GetEntity<AliveEntity>().transform.up * frontSensorPos.y;
		float num = 0f;
		avoiding = false;
		VisualizeDebugManager.DrawLine(vector, vector + m_entity.GetEntity<AliveEntity>().transform.right * frontSideSensorPos, Color.yellow);
		if (Physics.Raycast(vector, m_entity.GetEntity<AliveEntity>().transform.right, out var hitInfo, frontSideSensorPos, LayerMask.GetMask(checkLayer)))
		{
			avoiding = true;
			num = -1f;
		}
		VisualizeDebugManager.DrawLine(vector, vector + -m_entity.GetEntity<AliveEntity>().transform.right * frontSideSensorPos, Color.red);
		if (Physics.Raycast(vector, -m_entity.GetEntity<AliveEntity>().transform.right, out hitInfo, frontSideSensorPos, LayerMask.GetMask(checkLayer)))
		{
			avoiding = true;
			num = 1f;
		}
		worldPosition += m_entity.GetEntity<AliveEntity>().transform.right * frontSideSensorPos;
		VisualizeDebugManager.DrawLine(worldPosition, worldPosition + m_entity.GetEntity<AliveEntity>().transform.forward * sensorLength, Color.magenta);
		VisualizeDebugManager.DrawLine(worldPosition, worldPosition + Quaternion.AngleAxis(frontSensorAngle, m_entity.GetEntity<AliveEntity>().transform.up) * m_entity.GetEntity<AliveEntity>().transform.forward * sensorLength, Color.magenta);
		if (Physics.Raycast(worldPosition, m_entity.GetEntity<AliveEntity>().transform.forward, out hitInfo, sensorLength, LayerMask.GetMask(checkLayer)))
		{
			avoiding = true;
			num--;
		}
		else if (Physics.Raycast(worldPosition, Quaternion.AngleAxis(frontSensorAngle, m_entity.GetEntity<AliveEntity>().transform.up) * m_entity.GetEntity<AliveEntity>().transform.forward, out hitInfo, sensorLength, LayerMask.GetMask(checkLayer)))
		{
			avoiding = true;
			num -= 0.5f;
		}
		worldPosition -= m_entity.GetEntity<AliveEntity>().transform.right * frontSideSensorPos * 2f;
		VisualizeDebugManager.DrawLine(worldPosition, worldPosition + m_entity.GetEntity<AliveEntity>().transform.forward * sensorLength, Color.yellow);
		VisualizeDebugManager.DrawLine(worldPosition, worldPosition + Quaternion.AngleAxis(0f - frontSensorAngle, m_entity.GetEntity<AliveEntity>().transform.up) * m_entity.GetEntity<AliveEntity>().transform.forward * sensorLength, Color.yellow);
		if (Physics.Raycast(worldPosition, m_entity.GetEntity<AliveEntity>().transform.forward, out hitInfo, sensorLength, LayerMask.GetMask(checkLayer)))
		{
			avoiding = true;
			num++;
		}
		else if (Physics.Raycast(worldPosition, Quaternion.AngleAxis(0f - frontSensorAngle, m_entity.GetEntity<AliveEntity>().transform.up) * m_entity.GetEntity<AliveEntity>().transform.forward, out hitInfo, sensorLength, LayerMask.GetMask(checkLayer)))
		{
			avoiding = true;
			num += 0.5f;
		}
		worldPosition += m_entity.GetEntity<AliveEntity>().transform.right * frontSideSensorPos;
		VisualizeDebugManager.DrawLine(worldPosition, worldPosition - UniversalRenderPipeline.rootNode.position + m_entity.GetEntity<AliveEntity>().transform.forward * sensorLength, Color.green);
		if (num == 0f && Physics.Raycast(worldPosition, m_entity.GetEntity<AliveEntity>().transform.forward, out hitInfo, sensorLength, LayerMask.GetMask(checkLayer)))
		{
			avoiding = true;
			num = ((!(hitInfo.normal.x < 0f)) ? (-0.5f) : 0.5f);
		}
		if (avoiding)
		{
			targetSteerAngle = maxSteerAngle * num;
			Stuck();
			if (isStuck)
			{
				num = 0f;
				countdownEngine -= m_entity.GetEntity<AliveEntity>().deltaTimeFrame;
				if (countdownEngine < 0f)
				{
					countdownEngine = 0f;
				}
				if (countdownEngine == 0f)
				{
					countdownEngine = 1f;
				}
			}
		}
		if (!avoiding)
		{
			isStuck = false;
		}
	}

	private void Stuck()
	{
		countdown -= m_entity.GetEntity<AliveEntity>().deltaTimeFrame;
		if (countdown < 0f)
		{
			countdown = 0f;
		}
		if (countdown == 0f)
		{
			isStuck = true;
			countdown = 10f;
		}
	}

	public override void OnReset()
	{
		collider = null;
		base.OnReset();
	}
}
