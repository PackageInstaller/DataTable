using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class THomeLandReusableEntity : THomeLandEntity, IReusableClass
{
	public abstract uint MaxStore { get; }

	public abstract int Height { get; }

	public abstract int Floor { get; }

	public abstract void OnPoolReset();

	public abstract Vector3 GetCenterPos();

	public virtual void OnReset()
	{
		DispatchDisposeEvent();
		DisposeComponents();
		OnPoolReset();
	}

	public virtual void Free()
	{
		ClassPool.PutAutoType(this);
	}

	protected override void OnDispose()
	{
	}
}
