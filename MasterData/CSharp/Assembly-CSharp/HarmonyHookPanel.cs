using System;
using System.Collections.Generic;
using System.Reflection;
using Azur.Gameplay.Log;
using UnityEngine;

public class HarmonyHookPanel : MonoBehaviour
{
	[HideInInspector]
	public List<HookEntry> entries;

	private readonly Dictionary<string, Type> _typeCache = new Dictionary<string, Type>();

	private void Awake()
	{
		if (entries == null || entries.Count == 0)
		{
			entries = HarmonyHookConfig.GetDefaultEntries();
		}
	}

	public void SetHookEnabled(int index, bool value)
	{
		HookEntry hookEntry = entries.get_Item(index);
		if (hookEntry.enabled == value)
		{
			return;
		}
		hookEntry.enabled = value;
		hookEntry.lastEnabled = value;
		Type type = FindType(hookEntry.typeName);
		if (type == null)
		{
			MJLog.LogError("[HookPanel] Type not found: {0}", hookEntry.typeName);
			hookEntry.enabled = false;
			hookEntry.lastEnabled = false;
			return;
		}
		Type prefixType = null;
		if (!string.IsNullOrEmpty(hookEntry.prefixTypeName))
		{
			prefixType = FindType(hookEntry.prefixTypeName);
		}
		if (value)
		{
			switch (hookEntry.hookType)
			{
			case HookType.Setter:
				HarmonyHookHelper.HookSetter(type, hookEntry.memberName, prefixType);
				break;
			case HookType.Getter:
				HarmonyHookHelper.HookGetter(type, hookEntry.memberName, prefixType);
				break;
			case HookType.Method:
				HarmonyHookHelper.HookMethod(type, hookEntry.memberName, prefixType);
				break;
			}
		}
		else
		{
			HarmonyHookHelper.Unhook(type, hookEntry.memberName);
		}
	}

	private void OnDestroy()
	{
		HarmonyHookHelper.UnhookAll();
	}

	private Type FindType(string typeName)
	{
		if (_typeCache.TryGetValue(typeName, out var value))
		{
			return value;
		}
		Type type = Type.GetType(typeName);
		if (type != null)
		{
			_typeCache.set_Item(typeName, type);
			return type;
		}
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			type = assemblies[i].GetType(typeName);
			if (type != null)
			{
				_typeCache.set_Item(typeName, type);
				return type;
			}
		}
		_typeCache.set_Item(typeName, (Type)null);
		return null;
	}
}
