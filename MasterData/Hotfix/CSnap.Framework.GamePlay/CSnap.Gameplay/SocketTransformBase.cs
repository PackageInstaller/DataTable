using System;
using CSnap.Core;
using Entitas;
using UnityEngine;

namespace CSnap.Gameplay;

public class SocketTransformBase : EntityActorLogicSocket
{
	public bool FreezeYAxis;

	public Transform entityRoot;

	private bool isInit;

	public ComponentEvent _OnAddComponentData;

	public ComponentEvent _OnModifyComponentData;

	public event Action<Vector3> ForceSetTransformPositionAction;

	public SocketTransformBase()
	{
		_OnAddComponentData = OnAddComponentData;
		_OnModifyComponentData = OnModifyComponentData;
	}

	protected override void OnInit()
	{
		if (!isInit)
		{
			InitEntityRoot();
			isInit = true;
		}
		RegisterComponentAddEvent<Game, TransformPositionComponent>(_OnAddComponentData);
		RegisterComponentAddEvent<Game, TransformRotationComponent>(_OnAddComponentData);
		RegisterComponentModifyEvent<Game, TransformPositionComponent>(_OnModifyComponentData);
		RegisterComponentModifyEvent<Game, TransformRotationComponent>(_OnModifyComponentData);
	}

	protected virtual void InitEntityRoot()
	{
	}

	protected override void OnShutDown()
	{
		isInit = false;
		UnRegisterComponentAddEvent<Game, TransformPositionComponent>(_OnAddComponentData);
		UnRegisterComponentAddEvent<Game, TransformRotationComponent>(_OnAddComponentData);
		UnRegisterComponentAddEvent<Game, TransformPositionComponent>(_OnModifyComponentData);
		UnRegisterComponentAddEvent<Game, TransformRotationComponent>(_OnModifyComponentData);
	}

	protected virtual void OnAddComponentData(Entity entity, BaseComponent data)
	{
		if (data is TransformPositionComponent transformPositionComponent)
		{
			ForceSetPosition(transformPositionComponent.LogicPosition.ToVector3());
		}
		else if (data is TransformRotationComponent transformRotationComponent)
		{
			ForceSetRotation(transformRotationComponent.LogicRotation.ToQuaternion());
		}
	}

	protected virtual void OnModifyComponentData(Entity entity, BaseComponent data)
	{
		if (data is TransformPositionComponent transformPositionComponent)
		{
			ForceSetPosition(transformPositionComponent.LogicPosition.ToVector3());
		}
		else if (data is TransformRotationComponent transformRotationComponent)
		{
			ForceSetRotation(transformRotationComponent.LogicRotation.ToQuaternion());
		}
	}

	public virtual void ForceSetPosition(Vector3 position)
	{
		SetPosition(position);
		ForceSetTransformPositionAction?.Invoke(position);
	}

	protected void ForceSetRotation(Quaternion rotation)
	{
		SetRotation(rotation);
	}

	public Vector3 GetPosition()
	{
		if (isInit)
		{
			return entityRoot.position;
		}
		return Vector3.zero;
	}

	public Vector3 GetRotation()
	{
		if (isInit)
		{
			return entityRoot.rotation.eulerAngles;
		}
		return Vector3.zero;
	}

	public void SetPosition(Vector3 position)
	{
		if (isInit)
		{
			entityRoot.position = position;
		}
	}

	public virtual void SetRotation(Quaternion rotation)
	{
		if (isInit)
		{
			if (FreezeYAxis)
			{
				Vector3 eulerAngles = rotation.eulerAngles;
				eulerAngles.x = 0f;
				eulerAngles.z = 0f;
				entityRoot.rotation = Quaternion.Euler(eulerAngles);
			}
			else
			{
				entityRoot.rotation = rotation;
			}
		}
	}
}
