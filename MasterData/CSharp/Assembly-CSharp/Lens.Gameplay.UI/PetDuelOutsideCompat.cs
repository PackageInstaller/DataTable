using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public static class PetDuelOutsideCompat
{
	public static bool HasBinder(this BindDataComponent bind, string key)
	{
		if (bind != null)
		{
			return bind.Get<UnityEngine.Object>(key) != null;
		}
		return false;
	}

	public static void RegisterShortCut(string pageName, EInputKeyType inputType, Action callback)
	{
		LuaShitManager.GetTable("L_ShortCutManager").DoAction("registerShortCut", pageName, inputType, callback);
	}

	public static void RemoveShortCut(string pageName)
	{
		LuaShitManager.GetTable("L_ShortCutManager").DoAction("removeShortCut", pageName);
	}
}
