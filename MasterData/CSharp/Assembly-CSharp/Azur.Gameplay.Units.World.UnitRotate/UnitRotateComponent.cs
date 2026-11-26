using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World.UnitRotate;

public class UnitRotateComponent : AzurUnitComponent, IUnitComponentWorldUpdate, IUnitBaseUpdate<IUnitComponentWorldUpdate>, IWorldUnitUpdateOwner
{
	private SceneComponent m_SceneComp;

	private float m_OvertimeTimer;

	private const float OVERTIME_TIME = 5f;

	private Quaternion m_TargetRotation;

	private float m_AngularSpeed;

	private int m_NextRotateID;

	private int m_CurrentRotateID;

	private Quaternion m_CachedTargetRotation;

	public WorldUnit Target => m_Target as WorldUnit;

	bool IUnitComponentWorldUpdate.FollowOwnerUpdateLod => true;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
		UpdateRotate(deltaTime);
	}

	public int StartRotate(Quaternion targetRotation, float angularSpeed)
	{
		StopRotate();
		StartBlockInstanceSwitch();
		if (m_SceneComp == null)
		{
			m_SceneComp = Target.GetComponent<SceneComponent>();
		}
		if (m_SceneComp == null)
		{
			MJLog.LogError("UnitRotateComponent.StartRotate: SceneComponent is null", ELogModule.VAT);
			return 0;
		}
		switch (m_SceneComp.SceneViewType)
		{
		case ESceneViewType.WorldEntity:
			StartRotationForEntity(targetRotation, angularSpeed);
			break;
		case ESceneViewType.WorldInstance:
			StartRotationForWorldInstance(targetRotation, angularSpeed);
			break;
		}
		m_CachedTargetRotation = targetRotation;
		m_NextRotateID++;
		m_CurrentRotateID = m_NextRotateID;
		return m_CurrentRotateID;
	}

	public void StopRotate()
	{
		StopBlockInstanceSwitch();
		if (m_CurrentRotateID > 0)
		{
			m_CurrentRotateID = 0;
		}
	}

	public void StopRotateByID(int rotateId)
	{
		if (rotateId == m_CurrentRotateID)
		{
			StopRotate();
		}
	}

	public bool CheckRotateEnd(int rotateID)
	{
		if (rotateID <= 0)
		{
			return true;
		}
		return m_CurrentRotateID != rotateID;
	}

	private void StartRotationForEntity(Quaternion targetRotation, float angularSpeed)
	{
		if (!m_SceneComp.GetInstance<NpcEntity>(out var instance))
		{
			StopRotate();
			return;
		}
		Vector3 value = targetRotation * Vector3.forward;
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("TargetDirection", value);
		instance.Transmit(ETransmitType.Turn, commonArgs);
		commonArgs.Free();
		m_OvertimeTimer = 0f;
	}

	private void UpdateForEntity(float dt)
	{
		if (!m_SceneComp.GetInstance<NpcEntity>(out var instance))
		{
			StopRotate();
			return;
		}
		if (instance.state.currentFsmStateType != EFsmStateType.Turn && IsDirectionApproximately(m_CachedTargetRotation, instance.transform.rotation))
		{
			StopRotate();
			return;
		}
		m_OvertimeTimer += dt;
		if (m_OvertimeTimer > 5f)
		{
			StopRotate();
		}
	}

	private bool IsDirectionApproximately(Quaternion targetRotate, Quaternion currentRotation)
	{
		return Mathf.Abs(Quaternion.Dot(targetRotate, currentRotation)) > 0.995f;
	}

	private void StartRotationForWorldInstance(Quaternion targetRotation, float angularSpeed)
	{
		m_AngularSpeed = angularSpeed;
		m_TargetRotation = targetRotation;
	}

	private void UpdateForWorldInstance(float dt)
	{
		Quaternion currentRot = Target.GetCurrentRot();
		float num = Quaternion.Angle(currentRot, m_TargetRotation);
		if (num < 0.1f)
		{
			StopRotate();
			return;
		}
		float t = Mathf.Min(m_AngularSpeed * dt / num, 1f);
		Quaternion currentRot2 = Quaternion.Slerp(currentRot, m_TargetRotation, t);
		Target.SetCurrentRot(currentRot2);
	}

	private void UpdateRotate(float deltaTime)
	{
		if (m_CurrentRotateID > 0)
		{
			switch (m_SceneComp.SceneViewType)
			{
			case ESceneViewType.WorldEntity:
				UpdateForEntity(deltaTime);
				break;
			case ESceneViewType.WorldInstance:
				UpdateForWorldInstance(deltaTime);
				break;
			}
		}
	}

	private void StartBlockInstanceSwitch()
	{
		if (m_Target is WorldNpc worldNpc)
		{
			worldNpc.AddBlockSource(EVATNPCSwitchBlockSource.Rotating);
		}
	}

	private void StopBlockInstanceSwitch()
	{
		if (m_Target is WorldNpc worldNpc)
		{
			worldNpc.RemoveBlockSource(EVATNPCSwitchBlockSource.Rotating);
		}
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IUnitComponentWorldUpdate>.GetUpdateBucketConfig()
	{
		return UnitUpdateBucketConfig.CreateEveryFrame(shouldCheckDirty: false, accumulateDeltaTimeWhenLodSkipped: true);
	}

	void IUnitBaseUpdate<IUnitComponentWorldUpdate>.Update(in UpdateContext context)
	{
		OnWorldUpdate(context.deltaTime);
	}
}
