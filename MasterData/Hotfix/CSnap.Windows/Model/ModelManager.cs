#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;

namespace Model;

public class ModelManager
{
	private Dictionary<Type, ModelBase> _dic_Model = new Dictionary<Type, ModelBase>();

	public void Init(Type[] types, bool doReset = true)
	{
		foreach (Type type in types)
		{
			ModelBase value = Activator.CreateInstance(type) as ModelBase;
			_dic_Model.Add(type, value);
		}
		if (!doReset)
		{
			return;
		}
		foreach (KeyValuePair<Type, ModelBase> item in _dic_Model)
		{
			item.Value.OnInitialized();
		}
	}

	public void Reset()
	{
		foreach (KeyValuePair<Type, ModelBase> item in _dic_Model)
		{
			item.Value.Reset();
		}
	}

	public void Clear()
	{
		foreach (KeyValuePair<Type, ModelBase> item in _dic_Model)
		{
			item.Value.Destroy();
		}
		_dic_Model.Clear();
	}

	public T GetModel<T>() where T : ModelBase
	{
		Type typeFromHandle = typeof(T);
		if (_dic_Model.TryGetValue(typeFromHandle, out var value))
		{
			return value as T;
		}
		CSnapLogInstance.Error("Get Model error {0}", typeFromHandle.ToString());
		return null;
	}
}
