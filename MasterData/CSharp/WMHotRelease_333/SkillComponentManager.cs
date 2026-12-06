using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SkillComponentManager
{
	private Dictionary<Type, int> _idDic = new Dictionary<Type, int>();

	private Dictionary<Type, Queue<SkillComponent>> _componentDic = new Dictionary<Type, Queue<SkillComponent>>();

	private Dictionary<Type, Dictionary<int, SkillComponent>> _componentInUseDic = new Dictionary<Type, Dictionary<int, SkillComponent>>();

	public static SkillComponentManager Inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.SkillComponentManager;
		}
	}

	public T GetComponent<T>() where T : SkillComponent
	{
		Type typeFromHandle = typeof(T);
		if (!_componentDic.ContainsKey(typeFromHandle))
		{
			_componentDic.Add(typeFromHandle, new Queue<SkillComponent>());
		}
		SkillComponent skillComponent = ((_componentDic.get_Item(typeFromHandle).Count != 0) ? _componentDic.get_Item(typeFromHandle).Dequeue() : (Activator.CreateInstance(typeFromHandle) as SkillComponent));
		int id = GetId<T>();
		skillComponent.SetId(id);
		if (!_componentInUseDic.ContainsKey(typeFromHandle))
		{
			_componentInUseDic.Add(typeFromHandle, new Dictionary<int, SkillComponent>());
		}
		_componentInUseDic.get_Item(typeFromHandle).Add(id, skillComponent);
		return (T)skillComponent;
	}

	public T GetComponentInUseById<T>(int id) where T : SkillComponent
	{
		Type typeFromHandle = typeof(T);
		if (!_componentDic.ContainsKey(typeFromHandle))
		{
			return (T)null;
		}
		_componentInUseDic.get_Item(typeFromHandle).TryGetValue(id, out var value);
		return value as T;
	}

	public void ClearComponent(SkillComponent component)
	{
		if (WMUtilPlatform.IsEditor)
		{
			if (component.GetType() == typeof(SkillCounter))
			{
				Debug.LogError("因为悔棋功能，暂时不支持SkillCounter的复用 (PassiveSkillCtrl除外，可忽略)");
			}
			if (component.GetType() == typeof(SkillFlag))
			{
				Debug.LogError("因为悔棋功能，暂时不支持SkillFlag的复用 (PassiveSkillCtrl除外，可忽略)");
			}
			if (component.GetType() == typeof(BuffHalo))
			{
				Debug.LogError("因为悔棋功能，暂时不支持BuffHalo的复用");
			}
		}
		_componentInUseDic.get_Item(component.GetType()).Remove(component.Id);
		component.Clear();
		Type type = component.GetType();
		if (!_componentDic.ContainsKey(type))
		{
			_componentDic.Add(type, new Queue<SkillComponent>());
		}
		_componentDic.get_Item(type).Enqueue(component);
	}

	public void OnDestroy()
	{
		foreach (KeyValuePair<Type, Queue<SkillComponent>> item in _componentDic)
		{
			item.Value.Clear();
		}
		_componentDic.Clear();
	}

	private int GetId<T>() where T : SkillComponent
	{
		Type typeFromHandle = typeof(T);
		if (!_idDic.ContainsKey(typeFromHandle))
		{
			_idDic.Add(typeFromHandle, 0);
		}
		_idDic.get_Item(typeFromHandle)++;
		return _idDic.get_Item(typeFromHandle);
	}
}
