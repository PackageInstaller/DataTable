using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers;

[Serializable]
public class VirtualObject<T, TKey> : IBindable<T>
{
	public T target { get; protected set; }

	public Dictionary<TKey, ISetter> map { get; protected set; } = new Dictionary<TKey, ISetter>();

	public bool isValid => target != null;

	public virtual void BindTarget(T target)
	{
		this.target = target;
		InjectProperty();
	}

	public void InjectProperty()
	{
		bool isTrigger = isValid;
		foreach (KeyValuePair<TKey, ISetter> item in map)
		{
			ISetter value = item.Value;
			value.isTrigger = isTrigger;
			value.Invoke();
		}
	}

	public ArgSetter<TVal, TLayer, TKey> GetAndCreateSetter<TVal, TLayer>(TKey key, TVal def = default(TVal))
	{
		GetAndCreateSetter(key, out ArgSetter<TVal, TLayer, TKey> s, def);
		return s;
	}

	public bool GetAndCreateSetter<TVal, TLayer>(TKey key, out ArgSetter<TVal, TLayer, TKey> s, TVal def = default(TVal))
	{
		bool flag = !map.TryGetValue(key, out var value);
		if (flag)
		{
			s = SetterStorage.GetArgSetter<TVal, TLayer, TKey>(key, def);
			map.Add(key, s);
			return flag;
		}
		s = value as ArgSetter<TVal, TLayer, TKey>;
		return flag;
	}

	public virtual ESetterStatus Apply<TVal, TLayer>(TKey key, TVal val, TLayer layer, int priority, TVal def = default(TVal))
	{
		GetAndCreateSetter(key, out ArgSetter<TVal, TLayer, TKey> s, def);
		return s.TryApply(val, layer, priority);
	}

	public virtual bool Apply<TVal, TLayer>(TKey key, TVal val, TLayer layer, out ESetterStatus status, int priority, TVal def = default(TVal))
	{
		GetAndCreateSetter(key, out ArgSetter<TVal, TLayer, TKey> s, def);
		return s.TryApply(val, layer, out status, priority);
	}

	public virtual bool Bitmap<TLayer>(TKey key, bool val, TLayer layer, int priority)
	{
		if (!val)
		{
			return Cancel(key, layer);
		}
		ESetterStatus status;
		return Apply(key, val, layer, out status, priority, def: false);
	}

	public TVal GetVal<TVal>(TKey key, ERenderLayer layer, TVal defVal = default(TVal))
	{
		TryGetVal(key, layer, out var val, defVal);
		return val;
	}

	public TVal GetCurVal<TVal>(TKey key, TVal defVal = default(TVal))
	{
		TryGetCurVal(key, out var val, defVal);
		return val;
	}

	public bool TryGetCurVal<TVal>(TKey key, out TVal val, TVal defVal = default(TVal))
	{
		if (map.TryGetValue(key, out var value) && value.hasValue && value is IValuable<TVal> valuable)
		{
			val = valuable.value;
			return true;
		}
		val = defVal;
		return false;
	}

	public bool TryGetVal<TVal, TLayer>(TKey key, TLayer layer, out TVal val, TVal defVal = default(TVal))
	{
		bool flag = TryGetSetter(key, out ArgSetter<TVal, TLayer, TKey> pSetter);
		if (flag)
		{
			flag = pSetter.TryGetValue(layer, out val, defVal);
		}
		else
		{
			val = defVal;
		}
		return flag;
	}

	public bool TryGetSetter<TVal, TLayer>(TKey key, out ArgSetter<TVal, TLayer, TKey> pSetter)
	{
		map.TryGetValue(key, out var value);
		pSetter = value as ArgSetter<TVal, TLayer, TKey>;
		return pSetter != null;
	}

	public bool Cancel<TLayer>(TKey key, TLayer layer)
	{
		map.TryGetValue(key, out var value);
		if (value != null && value is ILayerable<TLayer> layerable)
		{
			return layerable.Cancel(layer);
		}
		return false;
	}

	public void CancelAll<TLayer>(TLayer layer)
	{
		foreach (KeyValuePair<TKey, ISetter> item in map)
		{
			(item.Value as ILayerable<TLayer>).Cancel(layer);
		}
	}

	public void CancelAll()
	{
		foreach (KeyValuePair<TKey, ISetter> item in map)
		{
			item.Value.CancelAll();
		}
	}

	public virtual void Clean()
	{
		foreach (KeyValuePair<TKey, ISetter> item in map)
		{
			SetterStorage.ReleaseSetter(item.Value);
		}
		map.Clear();
	}
}
