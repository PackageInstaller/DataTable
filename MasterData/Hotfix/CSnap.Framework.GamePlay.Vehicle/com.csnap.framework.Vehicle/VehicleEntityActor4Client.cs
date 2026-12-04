using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace com.csnap.framework.Vehicle;

public class VehicleEntityActor4Client : TPSBaseEntityActor, IVehicleController, IVehicleCarrier, IAboard, ICameraHandler, IViewExtend, IGameObjectOperate
{
	public VehicleInfo _vehicleInfo;

	public Transform _vehicleTransform;

	private CombatActorVehicle mCombatActor;

	public BoxCollider _aboardCollider;

	private bool hasRoleAboard;

	private uint roleId;

	public Transform m_WorldCameraSocketTS;

	public Transform m_WorldCameraLookAtSocketTS;

	private GameObject mObj;

	private Transform mTrans;

	private PoolService mPoolService;

	private GameObject mCheckGameObject;

	private bool mPrefabSilence;

	public GameObject WorldCameraSocketTS => m_WorldCameraSocketTS.gameObject;

	public GameObject WorldCameraLookAtSocketTS => m_WorldCameraLookAtSocketTS.gameObject;

	protected override void OnInit(World world, Entity ownerEntity)
	{
		base.OnInit(world, ownerEntity);
		mCombatActor = PawnUtil.GetCombatActor<CombatActorVehicle>(ownerEntity);
		ComponentEventHandler.RegisterComponentModifyEvent(ComponentIndex<Game, CameraControllerComponent>.value, OnCameraControllerComponentUpdate);
		InitCheckGameObject();
		InitAboard();
	}

	public bool TryInitVehicleInfo()
	{
		if ((bool)_vehicleInfo)
		{
			return true;
		}
		_vehicleInfo = GetComponentInChildren<VehicleInfo>();
		_vehicleTransform = _vehicleInfo.transform;
		return false;
	}

	protected override void OnShutdown()
	{
		if (mCombatActor != null)
		{
			ComponentEventHandler.UnRegisterComponentModifyEvent(ComponentIndex<Game, CameraControllerComponent>.value, OnCameraControllerComponentUpdate);
			ReleaseCheckGameObject();
			base.OnShutdown();
			mCombatActor = null;
		}
	}

	public override void MonoUpdate(float deltaTime)
	{
		base.MonoUpdate(deltaTime);
		if (null != _vehicleInfo)
		{
			VehicleUpdate();
		}
	}

	public void VehicleUpdate()
	{
		VehicleMoveUpdate();
		AllWheelModelsUpdate();
	}

	public void VehicleMoveUpdate()
	{
		foreach (AxleInfo axleInfo in _vehicleInfo.axleInfos)
		{
			if (axleInfo.steering)
			{
				AckermannSteering(axleInfo, _vehicleInfo.steeringInput);
			}
			if (axleInfo.motor)
			{
				axleInfo.rightWheel.motorTorque = _vehicleInfo.motorInput;
				axleInfo.leftWheel.motorTorque = _vehicleInfo.motorInput;
			}
		}
	}

	public void AllWheelModelsUpdate()
	{
		foreach (AxleInfo axleInfo in _vehicleInfo.axleInfos)
		{
			WheelModelsUpdate(axleInfo.leftWheelTransform, axleInfo.leftWheel);
			WheelModelsUpdate(axleInfo.rightWheelTransform, axleInfo.rightWheel);
		}
	}

	public void WheelModelsUpdate(Transform wheel, WheelCollider wheelCollider)
	{
		Vector3 pos = wheel.position;
		Quaternion quat = wheel.rotation;
		wheelCollider.GetWorldPose(out pos, out quat);
		wheel.position = pos;
		wheel.rotation = quat;
	}

	public void VehicleInput(float2 input)
	{
		if (!(_vehicleInfo == null))
		{
			_vehicleInfo.steeringInput = input.x;
			_vehicleInfo.motorInput = input.y * _vehicleInfo.maxMotorTorque;
		}
	}

	private void AckermannSteering(AxleInfo axleInfo, float steering)
	{
		if (steering > 0f)
		{
			axleInfo.leftWheel.steerAngle = 57.29578f * Mathf.Atan(_vehicleInfo.tread / (_vehicleInfo.tireRadius + _vehicleInfo.wheelBase / 2f)) * steering;
			axleInfo.rightWheel.steerAngle = 57.29578f * Mathf.Atan(_vehicleInfo.tread / (_vehicleInfo.tireRadius - _vehicleInfo.wheelBase / 2f)) * steering;
		}
		else if (steering < 0f)
		{
			axleInfo.leftWheel.steerAngle = 57.29578f * Mathf.Atan(_vehicleInfo.tread / (_vehicleInfo.tireRadius - _vehicleInfo.wheelBase / 2f)) * steering;
			axleInfo.rightWheel.steerAngle = 57.29578f * Mathf.Atan(_vehicleInfo.tread / (_vehicleInfo.tireRadius + _vehicleInfo.wheelBase / 2f)) * steering;
		}
		else if (MathF.Abs(steering - 0f) < 0.0001f)
		{
			axleInfo.leftWheel.steerAngle = 0f;
			axleInfo.rightWheel.steerAngle = 0f;
		}
	}

	public uint CheckRoelOverlap()
	{
		return 0u;
	}

	public float3 GetCurrentVehiclePosition()
	{
		return _vehicleTransform.transform.position.ToFloat3();
	}

	public float3 GetCurrentVehicleRotation()
	{
		return _vehicleTransform.transform.eulerAngles.ToFloat3();
	}

	public void InitAboard()
	{
		_aboardCollider = GetComponentInChildren<BoxCollider>();
	}

	public uint AboardCheck()
	{
		if (hasRoleAboard)
		{
			return roleId;
		}
		hasRoleAboard = false;
		roleId = 0u;
		return 0u;
	}

	public void OnAboardTriggerStay(Collider collider)
	{
		_ = collider.gameObject.layer;
		LayerMask.NameToLayer("GamePlay/Layer_FirstPerson");
	}

	public void OnCameraControllerComponentUpdate(Entity entity, BaseComponent data)
	{
		ManualUpdateCameraRotation(World, (data as CameraControllerComponent).WorldCameraRotation);
	}

	public void ManualUpdateCameraRotation(World world, float3 rotation)
	{
		if (m_WorldCameraSocketTS != null)
		{
			m_WorldCameraSocketTS.rotation = Quaternion.Euler(rotation.ToVector3());
		}
	}

	private void InitCheckGameObject()
	{
		mPoolService = World.GetService<IService>("NewPoolService") as PoolService;
		InitTransInfo();
		CreateCheckGameObject(mCombatActor.GetInstanceXls().ClientResPath);
	}

	private void InitTransInfo()
	{
		Transform transform = base.transform;
		TransformPositionComponent component = OwnerEntity.GetComponent<TransformPositionComponent>();
		transform.position = component.LogicPosition.ToVector3();
		TransformRotationComponent component2 = OwnerEntity.GetComponent<TransformRotationComponent>();
		transform.rotation = Quaternion.Euler(component2.LogicRotation.ToVector3());
	}

	private void ReleaseCheckGameObject()
	{
		if (!(mCheckGameObject == null))
		{
			ColliderActorBinder componentInChildren = mCheckGameObject.GetComponentInChildren<ColliderActorBinder>();
			if (componentInChildren != null)
			{
				componentInChildren.UnBindColliderToEntityActor();
				mPoolService.GetDefault().Release(mCheckGameObject);
				mCheckGameObject = null;
			}
		}
	}

	public void CreateCheckGameObject(string _resPath)
	{
		ReleaseCheckGameObject();
		if (!string.IsNullOrEmpty(_resPath))
		{
			Debug.Log("创建载具，resPath:" + _resPath);
			mCheckGameObject = mPoolService.GetDefault().Spawn(_resPath, gameObject.transform).GetGameObject();
			if (!(null == mCheckGameObject))
			{
				Transform transform = mCheckGameObject.transform;
				transform.localPosition = Vector3.zero;
				transform.localEulerAngles = Vector3.zero;
				mCheckGameObject.GetComponentInChildren<ColliderActorBinder>()?.BindColliderToEntityActor(this);
			}
		}
	}

	public void SetPrefabSilence(bool _silence)
	{
	}

	public Transform GetTransformSocket(string socketName)
	{
		return null;
	}

	public GameObject GetByName(string name)
	{
		return transform.gameObject;
	}

	public GameObject GetLogicGameObject()
	{
		return GetByName("MainMesh");
	}

	public void PlayAnim(string _anim, float _progress)
	{
	}

	public HashSet<uint> GetEnemyEntitiesInFrustum()
	{
		return null;
	}

	public void SetEnemyEntitiesInFrustum(HashSet<uint> entities)
	{
	}

	public void AddEnemyEntitiesInFrustum(uint entityId)
	{
		throw new NotImplementedException();
	}

	public bool IsMeshLoadComplete()
	{
		return true;
	}
}
