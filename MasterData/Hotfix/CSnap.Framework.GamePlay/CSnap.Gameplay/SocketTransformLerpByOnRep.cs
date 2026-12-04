using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Gameplay;

public class SocketTransformLerpByOnRep : SocketTransformBase
{
	[Tooltip("插值模式，玩家建议用固定角速度")]
	public ERotationLerpMode lerpMode;

	[Tooltip("每秒最大角度")]
	public float ConstRotateSpeed = 360f;

	private uint lastOnRepFrameCount;

	public float rotateSpeed;

	public uint lastRotateFrameCount;

	private const float m_FixedInterval = 1f / 30f;

	private float m_FactorEplaseTime;

	private float m_CurrentEplaseTime;

	private float m_TotalEplaseTime;

	private Vector3 m_LerpStartPoint = Vector3.zero;

	public bool EnableExtrapolation = true;

	private bool ExtraploateFirstFrame = true;

	private bool InterPolationEnd;

	private float Speed;

	private float3 SpeedDir = float3.zero;

	private float ExtrapolationTime;

	private float LastDt;

	private void Start()
	{
	}

	protected override void OnInit()
	{
		base.OnInit();
		Entity.GetComponent<TransformPositionComponent, Game>().OnRep_LogicPosition.AddOnRepListener(OnPositionRepChanged);
		Entity.GetComponent<TransformRotationComponent, Game>().OnRep_LogicRotation.AddOnRepListener(OnRotationRepChanged);
	}

	protected override void InitEntityRoot()
	{
		_ = entityRoot == null;
	}

	protected override void OnShutDown()
	{
		base.OnShutDown();
		lastOnRepFrameCount = 0u;
		InterPolationEnd = false;
		m_FactorEplaseTime = 0f;
		m_CurrentEplaseTime = 0f;
		m_TotalEplaseTime = 0f;
		lastRotateFrameCount = 0u;
		rotateSpeed = 0f;
		Entity.GetComponent<TransformPositionComponent, Game>().OnRep_LogicPosition.RemoveOnRepListener(OnPositionRepChanged);
		Entity.GetComponent<TransformRotationComponent, Game>().OnRep_LogicRotation.RemoveOnRepListener(OnRotationRepChanged);
	}

	protected override void OnModifyComponentData(Entity entity, BaseComponent data)
	{
		bool flag = IsPlaybackAutonomous(World, entity);
		if (data is TransformPositionComponent transformPositionComponent)
		{
			if ((!transformPositionComponent.EnableInterpolate || World.AlignThisFrame) | flag)
			{
				ForceSetPosition(transformPositionComponent.LogicPosition.ToVector3());
			}
		}
		else if (data is TransformRotationComponent transformRotationComponent && ((!transformRotationComponent.EnableInterpolate || World.AlignThisFrame) | flag))
		{
			ForceSetRotation(transformRotationComponent.LogicRotation.ToQuaternion());
		}
	}

	private bool IsPlaybackAutonomous(World world, Entity entity)
	{
		if (world.IsReplayRecord)
		{
			return entity.IsAutonomousEntity(world);
		}
		return false;
	}

	public override void ForceSetPosition(Vector3 position)
	{
		base.ForceSetPosition(position);
		m_CurrentEplaseTime = 0f;
		m_TotalEplaseTime = 0f;
		m_LerpStartPoint = position;
		InterPolationEnd = true;
		lastOnRepFrameCount = World.GetSingletonComponent<ReplicatedSessionComponent>().DF;
	}

	protected void OnPositionRepChanged(float3 oldvalue, float3 newvalue)
	{
		uint num = 0u;
		if (lastOnRepFrameCount != 0)
		{
			num = World.GetSingletonComponent<ReplicatedSessionComponent>().DF - lastOnRepFrameCount;
			_ = 5;
		}
		TransformPositionComponent component = Entity.GetComponent<TransformPositionComponent, Game>();
		if (!component.EnableInterpolate || num == 0)
		{
			InterPolationEnd = true;
			ForceSetPosition(component.LogicPosition.ToVector3());
			Speed = 0f;
		}
		else
		{
			float num2 = Mathf.Max(0f, m_TotalEplaseTime - m_CurrentEplaseTime);
			float num3 = Vector3.Distance(newvalue.ToVector3(), oldvalue.ToVector3());
			Speed = num3 / (float)num;
			SpeedDir = newvalue - oldvalue;
			ExtrapolationTime = 0f;
			_ = World.GetSingletonComponent<ReplicatedSessionComponent>().Ping;
			float x = World.ConstantCommandFrameInterval * (float)num + num2;
			m_TotalEplaseTime = math.min(x, 3f);
			InterPolationEnd = false;
			m_CurrentEplaseTime = 0f;
			m_LerpStartPoint = GetPosition();
		}
		lastOnRepFrameCount = World.GetSingletonComponent<ReplicatedSessionComponent>().DF;
	}

	protected void OnRotationRepChanged(float3 oldvalue, float3 newvalue)
	{
		if (lerpMode == ERotationLerpMode.ConstRotateSpeed)
		{
			rotateSpeed = ConstRotateSpeed;
			return;
		}
		TransformRotationComponent component = Entity.GetComponent<TransformRotationComponent, Game>();
		uint num = 0u;
		if (lastRotateFrameCount != 0)
		{
			num = World.CommandFrame - lastRotateFrameCount;
		}
		if (!component.EnableInterpolate || lastRotateFrameCount == 0)
		{
			ForceSetRotation(component.LogicRotation.ToQuaternion());
		}
		else
		{
			float num2 = Quaternion.Angle(Quaternion.Euler(GetRotation()), Quaternion.Euler(newvalue.ToVector3()));
			uint ping = World.GetSingletonComponent<ReplicatedSessionComponent>().Ping;
			float num3 = World.ConstantCommandFrameInterval * (float)num - (float)ping * 0.001f;
			if (num3 <= 0f)
			{
				ForceSetRotation(component.LogicRotation.ToQuaternion());
			}
			else
			{
				rotateSpeed = num2 / num3;
			}
		}
		lastRotateFrameCount = World.CommandFrame;
	}

	protected override void OnMonoUpdate(float dt)
	{
		if (Entity.IsAutonomousEntity(World))
		{
			return;
		}
		CarriedByComponent component = Entity.GetComponent<CarriedByComponent, Game>();
		if (component != null && component.CarrierEntityID != 0)
		{
			VelocityComponent component2 = Entity.GetComponent<VelocityComponent, Game>();
			if (component2 != null && component2.IsGrounded)
			{
				return;
			}
		}
		TransformPositionComponent component3 = Entity.GetComponent<TransformPositionComponent, Game>();
		if (component3 == null)
		{
			return;
		}
		dt = SmoothDeltaTime(dt);
		Vector3 b = component3.LogicPosition.ToVector3();
		if (InterPolationEnd)
		{
			if (EnableExtrapolation && !ExtraploateFirstFrame)
			{
				Extrapolation(dt);
			}
			else
			{
				ExtraploateFirstFrame = false;
				ForceSetPosition(component3.LogicPosition.ToVector3());
			}
			lastOnRepFrameCount = World.GetSingletonComponent<ReplicatedSessionComponent>().DF;
		}
		else
		{
			m_CurrentEplaseTime += dt;
			float num = m_TotalEplaseTime + 0.0001f;
			if (m_CurrentEplaseTime > m_TotalEplaseTime)
			{
				m_CurrentEplaseTime = m_TotalEplaseTime;
			}
			float num2 = m_CurrentEplaseTime / num;
			Vector3 position = Vector3.Lerp(m_LerpStartPoint, b, num2);
			SetPosition(position);
			if (num2 > 0.85f)
			{
				ExtraploateFirstFrame = true;
				InterPolationEnd = true;
			}
		}
		Quaternion to = Entity.GetComponent<TransformRotationComponent, Game>().LogicRotation.ToQuaternion();
		Quaternion quaternion2 = Quaternion.Euler(GetRotation());
		if (FreezeYAxis)
		{
			SetRotation(Quaternion.RotateTowards(quaternion2, Quaternion.Euler(0f, to.eulerAngles.y, 0f), rotateSpeed * dt));
		}
		else
		{
			SetRotation(Quaternion.RotateTowards(quaternion2, to, rotateSpeed * dt));
		}
	}

	protected void Extrapolation(float dt)
	{
		if (ExtrapolationTime < 0.1f && Speed > 0f)
		{
			ExtrapolationTime += dt;
			float3 v = SpeedDir * Speed * dt;
			Vector3 position = GetPosition();
			position += v.ToVector3();
			SetPosition(position);
		}
	}

	protected float SmoothDeltaTime(float dt)
	{
		if (LastDt == 0f)
		{
			LastDt = dt;
		}
		float result = math.lerp(LastDt, dt, 0.5f);
		LastDt = dt;
		return result;
	}
}
