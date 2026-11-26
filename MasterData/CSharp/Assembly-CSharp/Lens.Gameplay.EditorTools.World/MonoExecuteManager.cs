using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Lens.Framework.Extension;
using Lens.Framework.Utility;
using UnityEngine;

namespace Lens.Gameplay.EditorTools.World;

public class MonoExecuteManager
{
	private const string SaveKey = "MonoExecuteManager.DisableTypes";

	private HashSet<Type> m_DisableTypes = new HashSet<Type>();

	private List<Type> m_Types;

	public static MonoExecuteManager Instance { get; private set; }

	public HashSet<Type> disableTypes => m_DisableTypes;

	public static void CreateInstance()
	{
		if (Instance == null)
		{
			Instance = new MonoExecuteManager();
			try
			{
				Instance.Load();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
	}

	public static bool IsDisableExecute(MonoBehaviour mono)
	{
		if (Application.isPlaying || mono == null)
		{
			return false;
		}
		CreateInstance();
		if (Instance.m_DisableTypes.Count > 0)
		{
			return Instance.m_DisableTypes.Contains(mono.GetType());
		}
		return false;
	}

	public void AddDisableType(Type type)
	{
		m_DisableTypes.Add(type);
	}

	public void AddDisableTypes(IEnumerable<Type> types)
	{
		foreach (Type type in types)
		{
			m_DisableTypes.Add(type);
		}
	}

	public void RemoveDisableType(Type type)
	{
		m_DisableTypes.Remove(type);
	}

	public bool ContainsDisableType(Type type)
	{
		return m_DisableTypes.Contains(type);
	}

	public void ClearDisableTypes()
	{
		m_DisableTypes.Clear();
	}

	public void Save()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Type disableType in Instance.m_DisableTypes)
		{
			stringBuilder.Append(disableType.AssemblyQualifiedName);
			stringBuilder.Append('\n');
		}
		string value = stringBuilder.ToString();
		PlayerPrefsUtility.SetString("MonoExecuteManager.DisableTypes", value, forceNoEncrypt: true);
	}

	private void Load()
	{
		string text = PlayerPrefsUtility.GetString("MonoExecuteManager.DisableTypes", null, forceNoEncrypt: true);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		HashSet<Type> hashSet = m_DisableTypes;
		string[] array = text.Split('\n');
		foreach (string text2 in array)
		{
			if (string.IsNullOrEmpty(text2))
			{
				continue;
			}
			Type type = GetType(text2);
			if (type != null)
			{
				if (CheckType(type))
				{
					hashSet.Add(type);
				}
			}
			else
			{
				Debug.LogError("Can't find type " + text2 + "!");
			}
		}
	}

	private static bool CheckType(Type type)
	{
		return type.GetCustomAttribute<ControlExecuteInEditorAttribute>(inherit: true) != null;
	}

	private static Type GetType(string typeName)
	{
		return Type.GetType(typeName);
	}

	public List<Type> LoadTargetTypes()
	{
		if (m_Types != null)
		{
			return m_Types;
		}
		m_Types = new List<Type>();
		List<Type> types = m_Types;
		Type typeFromHandle = typeof(MonoBehaviour);
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			Type[] types2 = assemblies[i].GetTypes();
			foreach (Type type in types2)
			{
				if (type.IsAbstract || !typeFromHandle.IsAssignableFrom(type))
				{
					continue;
				}
				bool flag = false;
				bool flag2 = false;
				object[] customAttributes = type.GetCustomAttributes(inherit: true);
				foreach (object obj in customAttributes)
				{
					if (obj is ExecuteAlways || obj is ExecuteInEditMode)
					{
						flag = true;
					}
					else if (obj is ControlExecuteInEditorAttribute)
					{
						flag2 = true;
					}
				}
				if (flag & flag2)
				{
					types.Add(type);
				}
			}
		}
		return types;
	}
}
