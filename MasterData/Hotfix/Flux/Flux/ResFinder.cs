using UnityEngine;

namespace Flux;

public static class ResFinder
{
	public static T GetResObject<T>(string path, bool isInstantiate = false) where T : Object
	{
		if (isInstantiate)
		{
			return Object.Instantiate(Resources.Load<T>(path));
		}
		return Resources.Load<T>(path);
	}
}
