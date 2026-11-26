using System;
using Lens.Framework;
using Lens.Framework.Utility;
using UnityEngine;

namespace Lens.Gameplay.Managers;

[Serializable]
public class Setter<TVal, TLayer> : ISetter, IClass, IValuable<TVal>, ILayerable<TLayer>
{
	[SerializeField]
	protected SetterData<TVal, TLayer> currentData;

	public EConflictStrategy strategy = EConflictStrategy.Coexist;

	private TVal m_defaultVal;

	protected IConflictResolver<TVal, TLayer> m_resolver;

	public Func<SetterData<TVal, TLayer>, SetterData<TVal, TLayer>, bool> compareFunc = ConflictResolverUtil.CompareValue;

	public TVal value => currentData.value;

	public TLayer layer => currentData.layer;

	public int priority => currentData.priority;

	public bool hasValue => currentData.isValid;

	public virtual bool isValid => hasValue;

	public uint dataVersion { get; private set; }

	public TVal defaultVal
	{
		get
		{
			return m_defaultVal;
		}
		set
		{
			if (!CompareUtility.SafeEquals(m_defaultVal, value))
			{
				m_defaultVal = value;
				if (!currentData.isValid)
				{
					currentData.value = value;
				}
				MarkDataChanged();
			}
		}
	}

	public bool isTrigger { get; set; } = true;

	public virtual IConflictResolver<TVal, TLayer> resolver
	{
		get
		{
			return m_resolver;
		}
		set
		{
			if (m_resolver != value)
			{
				if (m_resolver != null)
				{
					ClassManager.Free(m_resolver);
				}
				m_resolver = value;
				MarkDataChanged();
			}
		}
	}

	public int conflictCount => m_resolver?.count ?? 0;

	public ConflictEnumerable<TVal, TLayer> conflicts
	{
		get
		{
			if (m_resolver == null)
			{
				return default;
			}
			return m_resolver.conflicts;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public event Action<SetterData<TVal, TLayer>, SetterData<TVal, TLayer>> onValueChanged;

	public event Action<TVal, TVal> onValChanged;

	public ESetterStatus TryApply(TVal val, TLayer layer, int priority = 0)
	{
		if (!HasSameValue(layer, val, out var status))
		{
			SetterData<TVal, TLayer> coming = new SetterData<TVal, TLayer>(val, layer, priority);
			return TryApply(val, coming);
		}
		return status;
	}

	public bool TryApply(TVal val, TLayer layer, out ESetterStatus status, int priority = 0)
	{
		bool flag = !HasSameValue(layer, val, out status);
		if (flag)
		{
			TryFastApply(val, layer, out status, priority);
		}
		return flag;
	}

	public void TryFastApply(TVal val, TLayer layer, out ESetterStatus status, int priority = 0)
	{
		SetterData<TVal, TLayer> coming = new SetterData<TVal, TLayer>(val, layer, priority);
		status = TryApply(val, coming);
	}

	private ESetterStatus TryApply(TVal val, SetterData<TVal, TLayer> coming)
	{
		EConflictResult eConflictResult = (currentData.isValid ? ConflictResolverUtil.Resolve(currentData, coming, strategy, compareFunc) : EConflictResult.None);
		if (eConflictResult == EConflictResult.RejectComing)
		{
			return ESetterStatus.UnUse;
		}
		return ResolveConflict(eConflictResult, coming).status;
	}

	private SetterData<TVal, TLayer> ResolveConflict(EConflictResult conflictResult, SetterData<TVal, TLayer> coming)
	{
		switch (conflictResult)
		{
		case EConflictResult.CacheExisting:
		{
			IConflictResolver<TVal, TLayer> conflictResolver2 = EnsureResolver();
			conflictResolver2.Remove(layer);
			if (currentData.isValid)
			{
				currentData.status = ESetterStatus.Pending;
				conflictResolver2.Push(currentData);
			}
			SetCurrentData(coming);
			return coming;
		}
		case EConflictResult.CacheComing:
			coming.status = ESetterStatus.Pending;
			EnsureResolver().Push(coming);
			MarkDataChanged();
			return currentData;
		case EConflictResult.OverriderExisting:
			currentData.status = ESetterStatus.UnUse;
			m_resolver?.Remove(layer);
			SetCurrentData(coming);
			return coming;
		case EConflictResult.OverriderAndRecalculate:
		{
			if (conflictCount == 0)
			{
				currentData.status = ESetterStatus.UnUse;
				SetCurrentData(coming);
				return coming;
			}
			coming.status = ESetterStatus.Pending;
			IConflictResolver<TVal, TLayer> conflictResolver = EnsureResolver();
			conflictResolver.Push(coming);
			SetterData<TVal, TLayer> result = conflictResolver.Pop();
			SetCurrentData(result);
			return result;
		}
		case EConflictResult.None:
			SetCurrentData(coming);
			return coming;
		default:
			return currentData;
		}
	}

	protected void SetCurrentData(SetterData<TVal, TLayer> changeData)
	{
		SetterData<TVal, TLayer> pre = currentData;
		currentData = changeData;
		if (currentData.isValid)
		{
			currentData.status = ESetterStatus.Using;
		}
		else
		{
			currentData.value = defaultVal;
		}
		MarkDataChanged();
		if (isTrigger)
		{
			OnValueChanged(currentData, pre);
		}
	}

	public bool Query(TLayer layer, out SetterData<TVal, TLayer> val)
	{
		bool flag = currentData.isValid;
		if (flag)
		{
			if (CompareUtility.SafeEquals(currentData.layer, layer))
			{
				val = currentData;
			}
			else if (m_resolver != null)
			{
				flag = m_resolver.TryGet(layer, out val);
			}
			else
			{
				val = default;
				flag = false;
			}
		}
		else
		{
			val = default;
		}
		return flag;
	}

	public bool TryGetValue(TLayer layer, out TVal val, TVal defVal = default(TVal))
	{
		bool flag = Query(layer, out var val2);
		val = val2.value;
		if (!flag)
		{
			val = defVal;
		}
		return flag;
	}

	public bool HasSameValue(TLayer layer, TVal val, out ESetterStatus status)
	{
		bool flag = Query(layer, out var val2);
		status = (flag ? val2.status : ESetterStatus.UnUse);
		if (flag)
		{
			return CompareUtility.SafeEquals(val2.value, val);
		}
		return false;
	}

	public ESetterStatus GetStatus(TLayer layer)
	{
		Query(layer, out var val);
		return val.status;
	}

	public bool Cancel(TLayer layer)
	{
		if (!currentData.isValid)
		{
			return false;
		}
		if (CompareUtility.SafeEquals(currentData.layer, layer))
		{
			currentData.status = ESetterStatus.Canceled;
			SetterData<TVal, TLayer> setterData = m_resolver?.Pop() ?? default(SetterData<TVal, TLayer>);
			SetCurrentData(setterData);
			return true;
		}
		int num;
		if (m_resolver != null)
		{
			num = (m_resolver.Remove(layer) ? 1 : 0);
			if (num != 0)
			{
				MarkDataChanged();
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}

	public bool CancelAll()
	{
		if (!currentData.isValid)
		{
			return false;
		}
		currentData.status = ESetterStatus.Canceled;
		if (m_resolver != null)
		{
			ClassManager.Free(m_resolver);
			m_resolver = null;
		}
		SetCurrentData(default);
		return true;
	}

	public virtual void OnValueChanged(SetterData<TVal, TLayer> cur, SetterData<TVal, TLayer> pre)
	{
		onValChanged?.Invoke(cur.value, pre.value);
		onValueChanged?.Invoke(cur, pre);
	}

	public void Invoke()
	{
		if (isTrigger)
		{
			OnValueChanged(currentData, currentData);
		}
	}

	public virtual void OnReset()
	{
		m_defaultVal = default;
		isTrigger = true;
		strategy = EConflictStrategy.Coexist;
		currentData = default;
		resolver = null;
		onValueChanged = null;
		onValChanged = null;
		compareFunc = ConflictResolverUtil.CompareValue;
		dataVersion = 0u;
	}

	protected IConflictResolver<TVal, TLayer> EnsureResolver()
	{
		if (m_resolver == null)
		{
			m_resolver = ConflictResolverUtil.CreateDefaultResolver(compareFunc);
		}
		return m_resolver;
	}

	protected void MarkDataChanged()
	{
		dataVersion++;
	}
}
