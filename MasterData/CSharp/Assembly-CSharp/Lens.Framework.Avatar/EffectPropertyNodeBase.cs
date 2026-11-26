using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Managers;
using Unity.Collections.LowLevel.Unsafe;

namespace Lens.Framework.Avatar;

public abstract class EffectPropertyNodeBase<TValue, TKey, TSign, TPriority, TTarget> : IEffectPropertyNode<TKey, TSign, TPriority, TTarget>, IClass where TSign : Enum
{
	private EnumSetter<TValue, TSign> m_setter;

	private uint m_cachedVersion = uint.MaxValue;

	private TValue m_cachedFinal;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract TKey propertyKey { get; }

	protected static Type ValueType => typeof(TValue);

	public virtual void OnReset()
	{
		if (m_setter != null)
		{
			SetterStorage.ReleaseSetter(m_setter);
			m_setter = null;
		}
		m_cachedVersion = uint.MaxValue;
		m_cachedFinal = default;
	}

	protected EnumSetter<TValue, TSign> GetSetter()
	{
		EnsureSetter();
		return m_setter;
	}

	private void EnsureSetter()
	{
		if (m_setter == null)
		{
			m_setter = SetterStorage.GetEnumSetter<TValue, TSign>();
			m_setter.defaultVal = GetDefault();
		}
	}

	public T GetFinal<T>()
	{
		EnumSetter<TValue, TSign> setter = GetSetter();
		if (m_cachedVersion != setter.dataVersion)
		{
			m_cachedFinal = (setter.hasValue ? ResolveFinal(setter) : GetDefault());
			m_cachedVersion = setter.dataVersion;
		}
		return ConvertTo<T>(m_cachedFinal);
	}

	public T Get<T>(TSign sign, TPriority priority)
	{
		EnumSetter<TValue, TSign> setter = GetSetter();
		if (setter.hasValue && setter.isValid && EqualityComparer<TSign>.Default.Equals(setter.layer, sign))
		{
			return ConvertTo<T>(setter.value);
		}
		if (setter.resolver != null && setter.resolver.TryGet(sign, out var data))
		{
			return ConvertTo<T>(data.value);
		}
		return ConvertTo<T>(GetDefault());
	}

	public void Set<T>(T val, TSign sign, TPriority priority)
	{
		EnumSetter<TValue, TSign> setter = GetSetter();
		TValue val2 = ConvertTo(val);
		setter.TryApply(val2, sign, GetPriorityValue(priority));
	}

	public void Reset(TSign sign, TPriority priority)
	{
		GetSetter().Cancel(sign);
	}

	public void ResetAll()
	{
		GetSetter().CancelAll();
	}

	public void ApplyTo(TTarget target)
	{
		if (CanApplyTo(target))
		{
			ApplyToTarget(target, GetFinal<TValue>());
		}
	}

	public void UndoTo(TTarget target)
	{
		if (CanApplyTo(target))
		{
			ApplyToTarget(target, GetDefault(useOriginDefault: true));
		}
	}

	protected virtual bool CanApplyTo(TTarget target)
	{
		return true;
	}

	private T ConvertTo<T>(TValue final)
	{
		if (typeof(TValue).IsValueType)
		{
			if (typeof(TValue) == typeof(T))
			{
				return UnsafeUtility.As<TValue, T>(ref final);
			}
			MJLog.LogError("获取了错误的数据类型 {0}，期望 {1}，实际 {2}", GetType(), typeof(T), typeof(TValue));
			return default;
		}
		if (!typeof(T).IsValueType && final is T)
		{
			return (T)((((object)final) is T) ? ((object)final) : null);
		}
		MJLog.LogError("获取了错误的数据类型 {0}，期望 {1}，声明类型 {2}，实际类型 {3}", GetType(), typeof(T), typeof(TValue), (final == null) ? "null" : final.GetType().ToString());
		return default;
	}

	private TValue ConvertTo<T>(T data)
	{
		if (typeof(TValue).IsValueType)
		{
			if (typeof(TValue) == typeof(T))
			{
				return UnsafeUtility.As<T, TValue>(ref data);
			}
			return GetDefault();
		}
		if (!typeof(T).IsValueType && data is TValue)
		{
			return (TValue)((((object)data) is TValue) ? ((object)data) : null);
		}
		return GetDefault();
	}

	protected abstract int GetPriorityValue(TPriority priority);

	protected abstract TValue ResolveFinal(EnumSetter<TValue, TSign> setter);

	protected abstract TValue GetDefault(bool useOriginDefault = false);

	protected abstract void ApplyToTarget(TTarget target, TValue value);
}
