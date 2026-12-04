using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class TransformAgent : IReusableClass
{
	public virtual Transform Value { protected get; set; }

	public virtual uint MaxStore => 150u;

	public abstract bool isValueNull { get; }

	public virtual Transform parent => Value?.parent;

	public virtual GameObject gameObject => Value?.gameObject;

	public abstract Vector3 position { get; set; }

	public abstract Vector3 dataPos { get; }

	public abstract Quaternion localRotation { get; set; }

	public abstract Quaternion rotation { get; set; }

	public abstract Vector3 forward { get; set; }

	public abstract Vector3 eulerAngles { get; set; }

	public virtual Transform Find(string n)
	{
		return Value.Find(n);
	}

	public virtual void SetParent(Transform parent, bool worldPositionStays = true)
	{
		Value.SetParent(parent, worldPositionStays);
	}

	public virtual void LookAt(Transform target)
	{
		Value.LookAt(target);
	}

	public virtual void LookAt(Vector3 worldPosition)
	{
		Value.LookAt(worldPosition, Vector3.up);
	}

	public virtual void LookAt(Vector3 worldPosition, Vector3 worldUp)
	{
		Value.LookAt(worldPosition, worldUp);
	}

	public virtual Vector3 TransformDirection(Vector3 direction)
	{
		return Value.TransformDirection(direction);
	}

	public TweenerCore<Quaternion, Quaternion, NoOptions> DORotateQuaternionSpeedBase(Quaternion endValue, float duration)
	{
		if (Value == null)
		{
			LogGame.LogError("该方法不支持transform可能为空的情况，只适用于视野范围内的动画处理，视野外的请使用update。");
			return null;
		}
		return Value.DORotateQuaternionSpeedBase(endValue, duration);
	}

	public TweenerCore<Vector3, Vector3, VectorOptions> DOMove(Vector3 endValue, float duration, bool snapping = false)
	{
		if (Value == null)
		{
			LogGame.LogError("该方法不支持transform可能为空的情况，只适用于视野范围内的动画处理，视野外的请使用update");
			return null;
		}
		return Value.DOMove(endValue, duration, snapping);
	}

	public TweenerCore<Quaternion, Quaternion, NoOptions> DORotateQuaternion(Quaternion endValue, float duration)
	{
		if (Value == null)
		{
			LogGame.LogError("该方法不支持transform可能为空的情况，只适用于视野范围内的动画处理，视野外的请使用update");
			return null;
		}
		return Value.DORotateQuaternion(endValue, duration);
	}

	public int DOKill(bool complete = false)
	{
		if (Value == null)
		{
			return 0;
		}
		return Value.DOKill(complete);
	}

	public static implicit operator Transform(TransformAgent obj)
	{
		return obj?.Value;
	}

	public virtual void OnReset()
	{
		Value = null;
	}
}
