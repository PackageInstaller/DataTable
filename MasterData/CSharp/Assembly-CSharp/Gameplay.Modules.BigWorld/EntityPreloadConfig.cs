using System;
using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Modules.BigWorld;

public class EntityPreloadConfig : ScriptableObject
{
	[Serializable]
	public class PreloadPriority
	{
		public string TypeName;

		public int Priority;
	}

	public int LowMaxPreloadCount = 3;

	public int MedMaxPreloadCount = 6;

	public int HighMaxPreloadCount = 10;

	public List<PreloadPriority> PreloadPriorities = new List<PreloadPriority>();

	public bool EnablePreload;

	public bool EntitySplit;

	public int GetPriority(Type type)
	{
		int result = 0;
		foreach (PreloadPriority preloadPriority in PreloadPriorities)
		{
			if (preloadPriority.TypeName == type.Name)
			{
				return preloadPriority.Priority;
			}
			if (preloadPriority.TypeName == "PreloadComponent")
			{
				result = preloadPriority.Priority;
			}
		}
		return result;
	}
}
