using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public static class HUDContainerExtensions
{
	public static bool Register(this IHUDContainer _container)
	{
		HUDDispatcher instance = HUDDispatcher.Instance;
		if (instance == null)
		{
			Debug.LogError(string.Format("[{0}] Register failed {1} | Dispatcher not available", "HUDDispatcher", _container));
			return false;
		}
		return instance.Register(_container);
	}

	public static bool Unregister(this IHUDContainer _container)
	{
		HUDDispatcher instance = HUDDispatcher.Instance;
		if (instance == null)
		{
			Debug.LogError(string.Format("[{0}] Unregister failed {1} | Dispatcher not available", "HUDDispatcher", _container));
			return false;
		}
		return instance.Unregister(_container);
	}

	public static Transform ResolveBone(this IHUDContainer _container, string _boneName)
	{
		if (!string.IsNullOrEmpty(_boneName))
		{
			return _container.GetBone(_boneName) ?? _container.transform;
		}
		return _container.transform;
	}
}
