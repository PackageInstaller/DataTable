using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Lens.Framework.Managers;

public static class GamepadConfigHelper
{
	public const string DefaultBackShortcutGroupName = "default_back";

	public static void RefreshGamepadConfig<T>(Dictionary<T, GamepadConfigGroupInfo> configs, T activeConfig, string pageName)
	{
		if (configs == null || !configs.TryGetValue(activeConfig, out var value))
		{
			Debug.LogError($"GamepadAreaHelper: config not found for {activeConfig} in page {pageName}");
			return;
		}
		string changeGroupName = (string.IsNullOrEmpty(value.shortCutGroupName) ? "default_back" : value.shortCutGroupName);
		UIPageAreaStateMachine.instance.ReplaceArea(pageName, value.areaName);
		BottomGamepadCutsEventArgs e = ClassManager.Get<BottomGamepadCutsEventArgs>();
		e.moduleOrPageName = pageName;
		e.changeGroupName = changeGroupName;
		ExternalManager.DispatchEvent(EExternalEventType.BottomGamepadCutsGroupChange, e);
		ClassManager.Free(e);
	}
}
