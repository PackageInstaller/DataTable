using CSnap.Core;
using CSnap.Math;
using Entitas;
using UnityEngine;

namespace CSnap.Gameplay;

public class SocketTransformLerpByNetExecute : SocketTransformBase
{
	public bool DebugLog;

	private float m_FactorEplaseTime;

	private byte m_AddEplaseCount = 1;

	private float m_CurrentEplaseTime;

	private float m_TotalEplaseTime;

	private Vector3 m_LerpStartPoint = Vector3.zero;

	protected override void OnModifyComponentData(Entity entity, BaseComponent data)
	{
		if (data is TransformPositionComponent transformPositionComponent)
		{
			if (!transformPositionComponent.EnableInterpolate || World.AlignThisFrame)
			{
				ForceSetPosition(transformPositionComponent.LogicPosition.ToVector3());
			}
		}
		else if (data is TransformRotationComponent transformRotationComponent && (!transformRotationComponent.EnableInterpolate || World.AlignThisFrame))
		{
			ForceSetRotation(transformRotationComponent.LogicRotation.ToQuaternion());
		}
	}

	public override void ForceSetPosition(Vector3 position)
	{
		base.ForceSetPosition(position);
		m_CurrentEplaseTime = 0f;
		m_TotalEplaseTime = 0f;
		m_LerpStartPoint = position;
	}

	protected override void OnNetExecute()
	{
		if (Entity.IsAutonomousEntity(World))
		{
			return;
		}
		TransformPositionComponent component = Entity.GetComponent<TransformPositionComponent, Game>();
		if (component == null)
		{
			return;
		}
		TransformRotationComponent component2 = Entity.GetComponent<TransformRotationComponent, Game>();
		if (!component.EnableInterpolate)
		{
			ForceSetPosition(component.LogicPosition.ToVector3());
			ForceSetRotation(component2.LogicRotation.ToQuaternion());
			return;
		}
		int num = FilterFunction();
		if (m_AddEplaseCount < num)
		{
			m_AddEplaseCount++;
			float num2 = Mathf.Max(0f, m_TotalEplaseTime - m_CurrentEplaseTime);
			if (Entity.ID == 17104907)
			{
				Debug.Log($"[Lerp]===== NexExecute m_TotalEplaseTime is {m_TotalEplaseTime},m_CurrentEplaseTime is {m_CurrentEplaseTime} netapply ,未用完剩余时间 is {num2},加完后分母是 {num2 + World.ConstantCommandFrameInterval}");
			}
			float num3 = World.ConstantCommandFrameInterval * (float)World.GetSingletonComponent<ReplicationConfigBaseComponent>().ReplicateInterval * 15f;
			m_TotalEplaseTime = Mathf.Min(num2 + num3, num3 * (float)num);
			if (Entity.ID == 17104907)
			{
				Debug.Log($"[Lerp]===== NexExecute 裁剪后 m_TotalEplaseTime is {m_TotalEplaseTime},filter eplase time is {m_FactorEplaseTime},最后收包个数{World.DataStore.AttachedWorldStats.CurrentFrameConsumedPkgCount} ,Filter value is {num}");
			}
			m_CurrentEplaseTime = 0f;
			m_LerpStartPoint = GetPosition();
		}
	}

	private byte FilterFunction()
	{
		if (World.DataStore.AttachedWorldStats.CurrentFrameConsumedPkgCount > 2)
		{
			m_FactorEplaseTime = Mathf.Min(1f, m_FactorEplaseTime + World.ConstantCommandFrameInterval * (float)World.DataStore.AttachedWorldStats.CurrentFrameConsumedPkgCount * 3f);
		}
		else
		{
			m_FactorEplaseTime = Mathf.Max(0f, m_FactorEplaseTime - World.ConstantCommandFrameInterval * 0.2f);
		}
		if (m_FactorEplaseTime < 0.2f)
		{
			return 2;
		}
		return (byte)Mathf.RoundToInt(m_FactorEplaseTime * 10f);
	}

	protected override void OnMonoUpdate(float dt)
	{
		if (Entity.IsAutonomousEntity(World))
		{
			return;
		}
		TransformPositionComponent component = Entity.GetComponent<TransformPositionComponent, Game>();
		if (component == null)
		{
			return;
		}
		Vector3 vector = component.LogicPosition.ToVector3();
		Vector3 position = GetPosition();
		if (math.distancesq(component.LogicPosition, position.ToFloat3()) < 0.001f)
		{
			ForceSetPosition(component.LogicPosition.ToVector3());
		}
		else
		{
			m_AddEplaseCount = 1;
			m_CurrentEplaseTime += dt;
			float num = m_CurrentEplaseTime / m_TotalEplaseTime;
			if (Entity.ID == 17104907)
			{
				Debug.Log($"[Lerp]----- Monoupdate {m_LerpStartPoint} ---> {vector} ,lerpfactor {num} ,delta time {dt} , 分子是 {m_CurrentEplaseTime}, 分母是 {m_TotalEplaseTime}");
			}
			SetPosition(Vector3.Lerp(m_LerpStartPoint, vector, num));
		}
		Quaternion b = Entity.GetComponent<TransformRotationComponent, Game>().LogicRotation.ToQuaternion();
		if (FreezeYAxis)
		{
			float y = GetRotation().y;
			if (math.abs(y - b.eulerAngles.y) < 1f)
			{
				SetRotation(Quaternion.Euler(0f, b.eulerAngles.y, 0f));
			}
			else
			{
				SetRotation(Quaternion.Euler(0f, Mathf.LerpAngle(y, b.eulerAngles.y, 30f * dt), 0f));
			}
		}
		else
		{
			Vector3 rotation = GetRotation();
			SetRotation(Quaternion.Slerp(Quaternion.Euler(rotation), b, dt * 15f));
		}
	}
}
