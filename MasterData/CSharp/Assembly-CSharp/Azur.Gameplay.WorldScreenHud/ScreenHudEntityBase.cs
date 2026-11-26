using System;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldScreenHud;

public abstract class ScreenHudEntityBase : IClass
{
	internal Action<ScreenHudEntityBase, bool> visibleChangeAction;

	public int uId { get; private set; }

	public EScreenHudType hudType { get; private set; }

	public Transform trackTarget { get; protected set; }

	public Vector4 trackOffset { get; protected set; }

	public bool isValid
	{
		get
		{
			if (uId <= 0)
			{
				return false;
			}
			if (AzurWorld.screenHudMgr == null)
			{
				return false;
			}
			return AzurWorld.screenHudMgr.IsHudValid(uId);
		}
	}

	public abstract bool isVisible { get; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract Vector3 GetTrackPosition();

	public void Init(int uId, EScreenHudType hudType, EntityHandle entity, Action<ScreenHudEntityBase, bool> action)
	{
		this.uId = uId;
		this.hudType = hudType;
		visibleChangeAction = action;
		OnInit(entity);
	}

	protected virtual void OnInit(EntityHandle entity)
	{
	}

	public void Refresh()
	{
		bool flag = isVisible;
		OnRefresh();
		if (flag != isVisible)
		{
			visibleChangeAction(this, flag);
		}
	}

	protected abstract void OnRefresh();

	public virtual void OnUpdate(float deltaTime)
	{
	}

	public void OnReset()
	{
		OnHudEntityReset();
		hudType = EScreenHudType.None;
		visibleChangeAction = null;
	}

	protected abstract void OnHudEntityReset();
}
