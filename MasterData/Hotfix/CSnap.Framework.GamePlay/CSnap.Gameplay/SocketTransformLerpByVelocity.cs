using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using CustomGamePlay.Math;
using Entitas;
using UnityEngine;

namespace CSnap.Gameplay;

public class SocketTransformLerpByVelocity : SocketTransformBase
{
	private bool _forceLerp;

	public bool OpenDebugLog;

	private bool IsFirstPosLogOver;

	private bool IsFirstErrorPosLogOver;

	private bool isFromPool;

	private Queue<LerpDestination> LerpTargetQueue = new Queue<LerpDestination>();

	[SerializeField]
	private LerpDestination currentLerpDestination;

	public TransformPositionComponent_LogicPosition_OnRepNotify.ComponentFiled_LogicPosition_WillModify _OnPositionRepChanged;

	public TransformRotationComponent_LogicRotation_OnRepNotify.ComponentFiled_LogicRotation_WillModify _OnRotationRepChanged;

	public MonsterRotationDataComponent_RotationMode_OnRepNotify.ComponentFiled_RotationMode_WillModify _OnRotationModeRepChanged;

	private float rotateSpeed;

	private uint lastRotateFrameCount;

	public override bool Tickabled => m_Tickabled;

	public SocketTransformLerpByVelocity()
	{
		_OnPositionRepChanged = OnPositionRepChanged;
		_OnRotationRepChanged = OnRotationRepChanged;
		_OnRotationModeRepChanged = OnRotationModeRepChanged;
	}

	protected override void OnInit()
	{
		base.OnInit();
		Entity.GetComponent<TransformPositionComponent, Game>().OnRep_LogicPosition.AddOnRepListener(_OnPositionRepChanged);
		Entity.GetComponent<TransformRotationComponent, Game>().OnRep_LogicRotation.AddOnRepListener(_OnRotationRepChanged);
		MonsterRotationDataComponent component = Entity.GetComponent<MonsterRotationDataComponent, Game>();
		if (component != null)
		{
			component.OnRep_RotationMode.AddOnRepListener(_OnRotationModeRepChanged);
			_forceLerp = component.ForceLerp;
		}
		IsFirstPosLogOver = false;
		IsFirstErrorPosLogOver = false;
	}

	protected override void InitEntityRoot()
	{
		_ = entityRoot == null;
	}

	protected override void OnShutDown()
	{
		base.OnShutDown();
		Entity.GetComponent<TransformPositionComponent, Game>().OnRep_LogicPosition.RemoveOnRepListener(_OnPositionRepChanged);
		Entity.GetComponent<TransformRotationComponent, Game>().OnRep_LogicRotation.RemoveOnRepListener(_OnRotationRepChanged);
		Entity.GetComponent<MonsterRotationDataComponent, Game>()?.OnRep_RotationMode.RemoveOnRepListener(_OnRotationModeRepChanged);
		_forceLerp = false;
		currentLerpDestination.HasReach = true;
		currentLerpDestination.IsVelocityMutation = false;
		currentLerpDestination.IsDirectionsOpposite = false;
		LerpTargetQueue.Clear();
		isFromPool = true;
		rotateSpeed = 0f;
	}

	protected override void OnModifyComponentData(Entity entity, BaseComponent data)
	{
		if (data is TransformPositionComponent transformPositionComponent)
		{
			if (!transformPositionComponent.EnableInterpolate || World.AlignThisFrame)
			{
				ForceSetPosition(CSnap.Core.MathAdapter.ToVector3(transformPositionComponent.LogicPosition));
			}
		}
		else if (data is TransformRotationComponent transformRotationComponent && (!transformRotationComponent.EnableInterpolate || World.AlignThisFrame))
		{
			ForceSetRotation(transformRotationComponent, entity);
		}
	}

	public override void ForceSetPosition(Vector3 position)
	{
		base.ForceSetPosition(position);
		currentLerpDestination.Position = CSnap.Core.MathAdapter.ToFloat3(position);
		currentLerpDestination.HasReach = true;
	}

	private void ForceSetRotation(TransformRotationComponent compTrans, Entity entity = null)
	{
		if (compTrans != null)
		{
			Quaternion rotation = CSnap.Core.MathAdapter.ToQuaternion(compTrans.LogicRotation);
			SetRotation(rotation);
		}
	}

	protected void OnPositionRepChanged(float3 oldvalue, float3 newvalue)
	{
		TransformPositionComponent component = Entity.GetComponent<TransformPositionComponent, Game>();
		VelocityComponent component2 = Entity.GetComponent<VelocityComponent, Game>();
		if (!component.EnableInterpolate)
		{
			ForceSetPosition(CSnap.Core.MathAdapter.ToVector3(component.LogicPosition));
			return;
		}
		if (!EntityActor.IsVisual && !_forceLerp)
		{
			SetPosition(CSnap.Core.MathAdapter.ToVector3(component.LogicPosition));
			LerpTargetQueue.Clear();
			currentLerpDestination.Position = component.LogicPosition;
			currentLerpDestination.Speed = math.max(math.length(component2.ActualVelocity), math.length(component2.DesiredVelocity));
			return;
		}
		bool num = component2?.IsVelocityMutation ?? false;
		LerpDestination lerpDestination = new LerpDestination
		{
			Position = newvalue,
			Speed = GetMoveSpeed(component2, math.length(newvalue - oldvalue)),
			SpeedDir = math.normalizesafe(newvalue - oldvalue),
			HasReach = false
		};
		if (num)
		{
			if (LerpTargetQueue.Count > 0)
			{
				LerpDestination lerpDestination2 = LerpTargetQueue.Peek();
				math.normalizesafe(lerpDestination.Position - lerpDestination2.Position);
				if (lerpDestination.IsDirectionsOpposite = AreDirectionsOpposite(lerpDestination2.Position, lerpDestination.Position))
				{
					_ = OpenDebugLog;
					LerpTargetQueue.Clear();
				}
				_ = OpenDebugLog;
			}
			lerpDestination.IsVelocityMutation = true;
			lerpDestination.Speed *= 1.5f;
		}
		LerpTargetQueue.Enqueue(lerpDestination);
		_ = OpenDebugLog;
		if (component2 != null)
		{
			float num2 = (float)World.GetSingletonComponent<ReplicatedSessionComponent>().Ping * 0.001f;
			Vector3 v = CSnap.Core.MathAdapter.ToVector3(newvalue) + CSnap.Core.MathAdapter.ToVector3(component2.ActualVelocity) * num2;
			lerpDestination.Position = CustomGamePlay.Math.MathAdapter.ToFloat3(v);
		}
		if (currentLerpDestination.HasReach && LerpTargetQueue.Count > 0)
		{
			currentLerpDestination = LerpTargetQueue.Dequeue();
		}
		else if (lerpDestination.Speed > currentLerpDestination.Speed)
		{
			currentLerpDestination.Speed = (currentLerpDestination.Speed + lerpDestination.Speed) / 2f;
		}
	}

	public void ApplyPosition(float3 position, bool clear = true)
	{
		if (clear)
		{
			currentLerpDestination.HasReach = true;
			LerpTargetQueue.Clear();
		}
		SetPosition(CSnap.Core.MathAdapter.ToVector3(position));
	}

	public void AppendPosition(float3 position, float3 velocity, bool clear = true)
	{
		if (clear)
		{
			currentLerpDestination.HasReach = true;
			LerpTargetQueue.Clear();
		}
		LerpTargetQueue.Enqueue(new LerpDestination
		{
			Position = position,
			Speed = math.length(velocity),
			HasReach = false
		});
	}

	private float GetMoveSpeed(VelocityComponent velocityComponent, float distance)
	{
		float result = 1f;
		if (velocityComponent != null)
		{
			result = math.max(math.length(velocityComponent.ActualVelocity), math.length(velocityComponent.DesiredVelocity));
			result = math.max(distance / (World.ConstantCommandFrameInterval * 10f), result);
		}
		return result;
	}

	private bool AreDirectionsOpposite(float3 dir1, float3 dir2, float threshold = 0.88f)
	{
		dir1 = math.normalizesafe(dir1);
		dir2 = math.normalizesafe(dir2);
		return math.dot(dir1, dir2) < 0f - threshold;
	}

	protected void OnRotationRepChanged(float3 oldvalue, float3 newvalue)
	{
		TransformRotationComponent component = Entity.GetComponent<TransformRotationComponent, Game>();
		uint num = 0u;
		if (lastRotateFrameCount != 0)
		{
			num = World.CommandFrame - lastRotateFrameCount;
		}
		if (!component.EnableInterpolate || lastRotateFrameCount == 0)
		{
			ForceSetRotation(CSnap.Core.MathAdapter.ToQuaternion(component.LogicRotation));
		}
		else if (!EntityActor.IsVisual && !_forceLerp)
		{
			ForceSetRotation(CSnap.Core.MathAdapter.ToQuaternion(component.LogicRotation));
		}
		else
		{
			num = (uint)Mathf.Min(10f, num);
			float num2 = Quaternion.Angle(Quaternion.Euler(GetRotation()), Quaternion.Euler(CSnap.Core.MathAdapter.ToVector3(newvalue)));
			uint ping = World.GetSingletonComponent<ReplicatedSessionComponent>().Ping;
			float num3 = World.ConstantCommandFrameInterval * (float)num - (float)ping * 0.001f;
			if (num3 <= 0f)
			{
				ForceSetRotation(CSnap.Core.MathAdapter.ToQuaternion(component.LogicRotation));
			}
			else
			{
				rotateSpeed = num2 / num3;
			}
		}
		lastRotateFrameCount = World.CommandFrame;
	}

	protected void OnRotationModeRepChanged(AIRotationMode oldValue, AIRotationMode newValue)
	{
		if (newValue == AIRotationMode.Aiming)
		{
			MonsterRotationDataComponent component = Entity.GetComponent<MonsterRotationDataComponent, Game>();
			rotateSpeed = math.max(rotateSpeed, component.RotationSpeed);
		}
	}

	protected override void OnMonoUpdate(float dt)
	{
		if (Entity.IsAutonomousEntity(World) || PawnUtil.IsDead(Entity))
		{
			return;
		}
		_ = currentLerpDestination;
		float3 float5 = CustomGamePlay.Math.MathAdapter.ToFloat3(GetPosition());
		if (currentLerpDestination.HasReach && LerpTargetQueue.Count > 0)
		{
			currentLerpDestination = LerpTargetQueue.Dequeue();
		}
		if (currentLerpDestination.IsRefByVelocityMutation || currentLerpDestination.IsVelocityMutation)
		{
			float num = math.clamp((float)World.GetSingletonComponent<ReplicatedSessionComponent>().Ping / 100f, 1f, 2f);
			dt *= num;
		}
		float num2 = dt;
		while (num2 > 0f && !currentLerpDestination.HasReach)
		{
			float num3 = math.distancesq(currentLerpDestination.Position, float5);
			float3 float6 = math.normalizesafe(currentLerpDestination.Position - float5);
			float speed = currentLerpDestination.Speed;
			float3 float7 = float6 * speed * num2;
			float num4 = math.lengthsq(float7);
			if (num3 <= num4 || num4 <= 0f)
			{
				num2 -= num3 / currentLerpDestination.Speed;
				float5 = currentLerpDestination.Position;
				currentLerpDestination.HasReach = true;
				if (LerpTargetQueue.Count > 0)
				{
					currentLerpDestination = LerpTargetQueue.Dequeue();
				}
			}
			else
			{
				num2 = 0f;
				float5 += float7;
			}
		}
		SetPosition(CSnap.Core.MathAdapter.ToVector3(float5));
		Quaternion quaternion2 = CSnap.Core.MathAdapter.ToQuaternion(Entity.GetComponent<TransformRotationComponent, Game>().LogicRotation);
		Quaternion quaternion3 = Quaternion.Euler(GetRotation());
		if (!currentLerpDestination.HasReach && currentLerpDestination.IsDirectionsOpposite)
		{
			ForceSetRotation(quaternion2);
		}
		else if (FreezeYAxis)
		{
			SetRotation(Quaternion.RotateTowards(quaternion3, Quaternion.Euler(0f, quaternion2.eulerAngles.y, 0f), rotateSpeed * dt));
		}
		else
		{
			SetRotation(Quaternion.RotateTowards(quaternion3, quaternion2, rotateSpeed * dt));
		}
	}
}
