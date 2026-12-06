using System;
using System.Collections.Generic;
using GameLogic.Controller;
using UnityEngine;

namespace GameLogic.GameModules.MessageModule;

public class UIControllerMgr : MonoBehaviour
{
	public GameObject UIControllers;

	private Dictionary<string, ControlBase> _ctrlPool = new Dictionary<string, ControlBase>();

	private void Awake()
	{
		_ctrlPool.Clear();
		ControlBase[] components = UIControllers.GetComponents<ControlBase>();
		for (int i = 0; i < components.Length; i++)
		{
			Type type = components[i].GetType();
			if (!_ctrlPool.ContainsKey(type.Name))
			{
				_ctrlPool.Add(type.Name, components[i]);
			}
		}
	}

	private void OnDestroy()
	{
		_ctrlPool.Clear();
		_ctrlPool = null;
	}

	public T GetController<T>() where T : ControlBase
	{
		ControlBase controlBase = null;
		string key = typeof(T).Name;
		if (_ctrlPool.ContainsKey(key))
		{
			controlBase = _ctrlPool.get_Item(key);
		}
		else
		{
			controlBase = UIControllers.AddComponent<T>();
			_ctrlPool.Add(key, controlBase);
		}
		return (T)controlBase;
	}

	public void ReleaseController<T>() where T : ControlBase
	{
		string key = typeof(T).Name;
		if (_ctrlPool.ContainsKey(key))
		{
			_ctrlPool.get_Item(key).ResetModel();
		}
	}
}
