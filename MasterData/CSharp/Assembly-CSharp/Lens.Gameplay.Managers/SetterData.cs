using System;
using Lens.Framework.Utility;

namespace Lens.Gameplay.Managers;

[Serializable]
public struct SetterData<TVal, TLayer> : IEquatable<SetterData<TVal, TLayer>>
{
	public TLayer layer;

	public TVal value;

	public int priority;

	public ESetterStatus status;

	public bool isValid => status != ESetterStatus.UnUse;

	internal SetterData(TVal value, TLayer layer, int priority, ESetterStatus status = ESetterStatus.Using)
	{
		this.value = value;
		this.layer = layer;
		this.priority = priority;
		this.status = status;
	}

	public static bool operator >(SetterData<TVal, TLayer> left, SetterData<TVal, TLayer> right)
	{
		return left.priority > right.priority;
	}

	public static bool operator <(SetterData<TVal, TLayer> left, SetterData<TVal, TLayer> right)
	{
		return left.priority < right.priority;
	}

	public bool Equals(SetterData<TVal, TLayer> other)
	{
		if (CompareUtility.SafeEquals(layer, other.layer))
		{
			return CompareUtility.SafeEquals(value, other.value);
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is SetterData<TVal, TLayer> other)
		{
			return Equals(other);
		}
		return false;
	}
}
