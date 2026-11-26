using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

[Serializable]
public class WorldItemVirtualStateSimpleAction
{
	public WorldItemSimpleActionBase action;

	public string actionName;

	private IEnumerable<string> GetActionNameDropdown()
	{
		if (!action)
		{
			yield break;
		}
		IEnumerable<string> allActionName = action.GetAllActionName();
		if (allActionName == null)
		{
			yield break;
		}
		foreach (string item in allActionName)
		{
			if (!string.IsNullOrEmpty(item))
			{
				yield return item;
			}
		}
	}
}
