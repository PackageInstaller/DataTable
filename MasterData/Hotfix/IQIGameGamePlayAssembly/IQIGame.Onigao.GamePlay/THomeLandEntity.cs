using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class THomeLandEntity : TEntity
{
	public abstract int id { get; }

	public abstract int mcid { get; }

	public abstract HomeLandTransformAgent transform { get; }

	public abstract string name { get; }

	public abstract Vector3 unityPosOfData { get; }

	public abstract HomeLandEntityDirection Direction { get; }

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
}
