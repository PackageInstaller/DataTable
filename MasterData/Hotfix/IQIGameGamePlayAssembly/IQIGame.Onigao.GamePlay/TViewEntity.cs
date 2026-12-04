using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class TViewEntity : TEntity
{
	public abstract int id { get; }

	public abstract int mcid { get; }

	public abstract int mapUIEntityCid { get; }

	public abstract TransformAgent transform { get; }

	public abstract string name { get; }

	public abstract int viewRange { get; }

	public abstract int viewAngle { get; }

	public abstract int bodyBlockRadius { get; }

	public abstract float defaultMeterSpeed { get; }

	public abstract Vector3 unityPosOfData { get; }

	public abstract Quaternion unityRotationOfData { get; }

	public abstract CfgPhysicalEntity cfgEntity { get; }

	public abstract TNavigationController navigationCtrl { get; }

	public abstract IReadOnlyList<int> offeredQuests { get; }

	public abstract bool hasBuildinInteract { get; }

	public abstract bool isMoving { get; }

	public abstract bool isPlayerAvatarEntity { get; }

	public abstract bool isAvailable { get; }

	public virtual bool isObstacleActive { get; }

	public virtual bool isCheckPoint { get; }

	public virtual bool isCheckPointActive { get; }

	public virtual byte interactType { get; }

	public virtual int defaultAnimActionCid { get; }

	public virtual int roomId { get; }

	public virtual bool isActionPaused { get; }

	public virtual bool isTemporarilyHidden => false;

	public bool isTransformNull
	{
		get
		{
			if (transform != null)
			{
				return transform.isValueNull;
			}
			return true;
		}
	}

	public abstract AnimatorAgent GetAnimator();

	public abstract void UpdatePosToData(Vector3 position);

	public virtual void BroadcastComponentEvent(TComponentEvent eventType)
	{
		BroadcastComponentEvent(eventType, 0);
	}

	public virtual void BroadcastComponentEvent<T>(TComponentEvent eventType, T arg)
	{
		foreach (KeyValuePair<ETComponentType, TComponent> item in componentMap)
		{
			if (item.Value is TViewComponent tViewComponent)
			{
				tViewComponent.OnComponentEvent(eventType, arg);
			}
		}
	}

	public virtual string GetEntityLoadPath()
	{
		return null;
	}

	public virtual EntityPoolGroupType GetGroupType()
	{
		return EntityPoolGroupType.None;
	}

	public MapUIEntityData CreateMapUIEntityData(bool checkOfferingQuest = true)
	{
		MapUIEntityData mapUIEntityData = ClassPool<MapUIEntityData>.Get();
		mapUIEntityData.Convert(this, checkOfferingQuest);
		return mapUIEntityData;
	}

	public virtual void SetTemporarilyHidden(bool hidden)
	{
		throw new NotSupportedException(GetType().Name + " 尚未支持行为脚本临时隐藏。");
	}

	public virtual bool TryTeleport(Vector3 position)
	{
		throw new NotSupportedException(GetType().Name + " 尚未支持行为脚本瞬移。");
	}

	public virtual int ResolveDefaultAnimActionCid()
	{
		int num = defaultAnimActionCid;
		if (num <= 0)
		{
			return num;
		}
		return TableCenter.entityAnimAction.Get(num).GetActualSaveId();
	}
}
