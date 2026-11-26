using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class VehicleSystem : BaseManualUpdateSystem, ITransmit
{
	private List<KinematicBase> m_KinematicBaseList = new List<KinematicBase>();

	private List<Transform> m_Transforms = new List<Transform>();

	public override string className { get; set; } = "VehicleSystem";

	public override bool isUpdateFrameAble { get; }

	public override bool staticUpdateCondition => false;

	public override bool staticBeforeUpdateCondition => true;

	public override bool staticLateUpdateCondition => false;

	public override void OnReset()
	{
		m_KinematicBaseList.Clear();
		m_Transforms.Clear();
		base.OnReset();
	}

	public override async UniTask Initialize(EntityHandle handle)
	{
		handle.GetEntity<AliveEntity>()?.model.Gets(ref m_Transforms);
		for (int i = 0; i < m_Transforms.Count; i++)
		{
			if (m_Transforms.get_Item(i) != null && m_Transforms.get_Item(i).TryGetComponent<KinematicBase>(out var component))
			{
				m_KinematicBaseList.Add(component);
			}
		}
	}

	public override void OnBeforeUpdate()
	{
		for (int i = 0; i < m_KinematicBaseList.Count; i++)
		{
			m_KinematicBaseList.get_Item(i).BeforeUpdate();
		}
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
	}

	public override void OnLateUpdate()
	{
	}

	public override bool CheckDirty()
	{
		return false;
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.SetVehicleData && args is VehicleEventData { vehicleEventType: var vehicleEventType } vehicleEventData)
		{
			switch (vehicleEventType)
			{
			case VehicleEventData.EVehicleEventType.EInit:
				InitKinematic(vehicleEventData.speed, vehicleEventData.startPos, vehicleEventData.endPos);
				SetPos();
				break;
			case VehicleEventData.EVehicleEventType.EPlay:
				InitKinematic(vehicleEventData);
				Play(vehicleEventData.endCb);
				break;
			}
		}
	}

	private void InitKinematic(float speed, Vector3 startPos, Vector3 endPos)
	{
		for (int i = 0; i < m_KinematicBaseList.Count; i++)
		{
			m_KinematicBaseList.get_Item(i).Init(speed, startPos, endPos, KinematicBase.MoveMode.One);
		}
	}

	private void InitKinematic(VehicleEventData data)
	{
		for (int i = 0; i < m_KinematicBaseList.Count; i++)
		{
			m_KinematicBaseList.get_Item(i).Init(data, KinematicBase.MoveMode.One);
		}
	}

	public void Play(Action endCb)
	{
		for (int i = 0; i < m_KinematicBaseList.Count; i++)
		{
			m_KinematicBaseList.get_Item(i).Play(endCb);
		}
	}

	public void SetPos()
	{
		for (int i = 0; i < m_KinematicBaseList.Count; i++)
		{
			m_KinematicBaseList.get_Item(i).SetPos();
		}
	}
}
