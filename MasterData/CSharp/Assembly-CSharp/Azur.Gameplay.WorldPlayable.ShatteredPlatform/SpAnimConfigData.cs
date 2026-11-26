using System;
using System.Collections.Generic;
using System.Reflection;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.WorldPlayable.ShatteredPlatform;

[Serializable]
public class SpAnimConfigData
{
	public string stateName;

	public string autoSwitchStateName;

	[NonSerialized]
	public ShatteredPlatformDirector parentDirector;

	private IEnumerable<string> GetAvailableStateNames()
	{
		if (!parentDirector || !parentDirector.controller)
		{
			yield break;
		}
		WorldItemVirtualStatesController controller = parentDirector.controller;
		FieldInfo field = controller.GetType().GetField("m_States", BindingFlags.Instance | BindingFlags.NonPublic);
		if (field == null || !(field.GetValue(controller) is List<WorldItemVirtualState> list))
		{
			yield break;
		}
		foreach (WorldItemVirtualState item in list)
		{
			if (item != null && !string.IsNullOrEmpty(item.stateName))
			{
				yield return item.stateName;
			}
		}
	}
}
