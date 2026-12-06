using System;
using System.Collections.Generic;

namespace GameLogic.GameModules.MessageModule;

public class DataModelManager : IDisposable
{
	private Dictionary<Type, IDataModel> _modelPool;

	public void Dispose()
	{
		foreach (IDataModel value in _modelPool.Values)
		{
			value.Dispose();
		}
		_modelPool.Clear();
	}

	private DataModelManager()
	{
		_modelPool = new Dictionary<Type, IDataModel>();
	}

	public T GetModel<T>() where T : IDataModel
	{
		IDataModel dataModel = null;
		if (!_modelPool.ContainsKey(typeof(T)))
		{
			dataModel = Activator.CreateInstance<T>();
			dataModel.Reset();
			_modelPool.Add(typeof(T), dataModel);
		}
		else
		{
			dataModel = _modelPool.get_Item(typeof(T));
		}
		return (T)dataModel;
	}

	public T ReferModel<T>() where T : IDataModel
	{
		IDataModel value = null;
		_modelPool.TryGetValue(typeof(T), out value);
		return (T)value;
	}

	public T GenModelData<T>(params object[] data) where T : TaskData
	{
		return (T)Activator.CreateInstance(typeof(T), data);
	}

	public void RemoveModel<T>() where T : IDataModel
	{
		Type typeFromHandle = typeof(T);
		if (_modelPool.ContainsKey(typeFromHandle))
		{
			_modelPool.get_Item(typeFromHandle).Dispose();
			_modelPool.Remove(typeFromHandle);
		}
	}
}
