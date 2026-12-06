using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class BattleDataPool
{
	private Dictionary<Type, Queue<IBattleDataClear>> _battleDataDic = new Dictionary<Type, Queue<IBattleDataClear>>();

	private Dictionary<Type, Queue<IParam>> _eventParamDic = new Dictionary<Type, Queue<IParam>>();

	public static BattleDataPool Inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.BattleDataPool;
		}
	}

	public T GetBattleData<T>() where T : IBattleDataClear
	{
		Type typeFromHandle = typeof(T);
		if (!_battleDataDic.ContainsKey(typeFromHandle))
		{
			_battleDataDic.Add(typeFromHandle, new Queue<IBattleDataClear>());
			object obj = Activator.CreateInstance(typeFromHandle);
			return (T)obj;
		}
		if (_battleDataDic.get_Item(typeFromHandle).Count == 0)
		{
			object obj2 = Activator.CreateInstance(typeFromHandle);
			return (T)obj2;
		}
		return (T)_battleDataDic.get_Item(typeFromHandle).Dequeue();
	}

	public T GetBattleData<T>(string typeName) where T : IBattleDataClear
	{
		Type type = Type.GetType(typeName);
		if (!_battleDataDic.ContainsKey(type))
		{
			_battleDataDic.Add(type, new Queue<IBattleDataClear>());
			object obj = Activator.CreateInstance(type);
			return (T)obj;
		}
		if (_battleDataDic.get_Item(type).Count == 0)
		{
			object obj2 = Activator.CreateInstance(type);
			return (T)obj2;
		}
		return (T)_battleDataDic.get_Item(type).Dequeue();
	}

	public void ClearBattleData(IBattleDataClear data)
	{
		data.Clear();
		Type type = data.GetType();
		if (!_battleDataDic.ContainsKey(type))
		{
			_battleDataDic.Add(type, new Queue<IBattleDataClear>());
		}
		_battleDataDic.get_Item(type).Enqueue(data);
	}

	public T GetEventParamData<T>() where T : IParam
	{
		Type typeFromHandle = typeof(T);
		if (!_eventParamDic.ContainsKey(typeFromHandle))
		{
			_eventParamDic.Add(typeFromHandle, new Queue<IParam>());
			IParam param = Activator.CreateInstance(typeFromHandle) as IParam;
			return param as T;
		}
		if (_eventParamDic.get_Item(typeFromHandle).Count == 0)
		{
			IParam param2 = Activator.CreateInstance(typeFromHandle) as IParam;
			return param2 as T;
		}
		return _eventParamDic.get_Item(typeFromHandle).Dequeue() as T;
	}

	public void ClearEventParamData(IParam data)
	{
		data.Clear();
		Type type = data.GetType();
		if (!_eventParamDic.ContainsKey(type))
		{
			_eventParamDic.Add(type, new Queue<IParam>());
		}
		_eventParamDic.get_Item(type).Enqueue(data);
	}

	public void OnDestroy()
	{
		foreach (KeyValuePair<Type, Queue<IBattleDataClear>> item in _battleDataDic)
		{
			item.Value.Clear();
		}
		foreach (KeyValuePair<Type, Queue<IParam>> item2 in _eventParamDic)
		{
			item2.Value.Clear();
		}
		_battleDataDic.Clear();
		_eventParamDic.Clear();
	}
}
